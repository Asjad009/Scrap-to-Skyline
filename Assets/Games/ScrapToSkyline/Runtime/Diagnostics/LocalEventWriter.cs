using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;

namespace Games.ScrapToSkyline.Diagnostics
{
    public sealed class LocalEventWriter
    {
        public const int DefaultMaxFileBytes = 1024 * 1024;
        public const int DefaultMaxFiles = 5;
        public const int SchemaVersion = 1;
        private const string EventsFolderName = "events";
        private readonly string _directory;
        private readonly int _maxFileBytes;
        private readonly int _maxFiles;

        public LocalEventWriter(
            string directory = null,
            int maxFileBytes = DefaultMaxFileBytes,
            int maxFiles = DefaultMaxFiles)
        {
            if (maxFileBytes < 128)
                throw new ArgumentOutOfRangeException(nameof(maxFileBytes));
            if (maxFiles < 1)
                throw new ArgumentOutOfRangeException(nameof(maxFiles));

            _directory = string.IsNullOrEmpty(directory)
                ? Path.Combine(Application.persistentDataPath, EventsFolderName)
                : directory;
            _maxFileBytes = maxFileBytes;
            _maxFiles = maxFiles;
        }

        public string DirectoryPath => _directory;

        public bool TryWrite(
            string eventType,
            string timestampUtc,
            string runId = null,
            string jobId = null,
            IDictionary<string, object> properties = null,
            string eventId = null)
        {
            try
            {
                string json = BuildRecord(eventType, timestampUtc, runId, jobId, properties, eventId);
                byte[] encoded = Encoding.UTF8.GetBytes(json + "\n");
                if (encoded.Length > _maxFileBytes)
                    return false;

                System.IO.Directory.CreateDirectory(_directory);
                string current = CurrentFile();
                if (File.Exists(current) && new FileInfo(current).Length + encoded.Length > _maxFileBytes)
                    current = Rotate();

                using (var stream = new FileStream(current, FileMode.Append, FileAccess.Write, FileShare.Read))
                    stream.Write(encoded, 0, encoded.Length);
                return true;
            }
            catch (Exception exception) when (
                exception is IOException ||
                exception is UnauthorizedAccessException ||
                exception is ArgumentException ||
                exception is NotSupportedException)
            {
                return false;
            }
        }

        public static string UtcNow()
        {
            return DateTimeOffset.UtcNow.ToString("yyyy-MM-dd'T'HH:mm:ss.fff'Z'", CultureInfo.InvariantCulture);
        }

        private string BuildRecord(
            string eventType,
            string timestampUtc,
            string runId,
            string jobId,
            IDictionary<string, object> properties,
            string eventId)
        {
            ValidateRequired(eventType, nameof(eventType));
            ValidateTimestamp(timestampUtc);
            ValidateOptional(runId, nameof(runId));
            ValidateOptional(jobId, nameof(jobId));
            ValidateOptional(eventId, nameof(eventId));

            var builder = new StringBuilder();
            builder.Append("{\"schemaVersion\":").Append(SchemaVersion);
            builder.Append(",\"eventId\":");
            AppendJsonString(builder, string.IsNullOrEmpty(eventId) ? Guid.NewGuid().ToString() : eventId);
            builder.Append(",\"eventType\":");
            AppendJsonString(builder, eventType);
            builder.Append(",\"timestampUtc\":");
            AppendJsonString(builder, timestampUtc);
            AppendOptionalString(builder, "runId", runId);
            AppendOptionalString(builder, "jobId", jobId);
            if (properties != null && properties.Count > 0)
            {
                builder.Append(",\"properties\":");
                AppendJsonObject(builder, properties);
            }
            builder.Append('}');
            return builder.ToString();
        }

        private static void ValidateRequired(string value, string name)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException(name + " is required", name);
        }

        private static void ValidateOptional(string value, string name)
        {
            if (value != null && string.IsNullOrWhiteSpace(value))
                throw new ArgumentException(name + " must not be empty", name);
        }

        private static void ValidateTimestamp(string value)
        {
            ValidateRequired(value, nameof(value));
            DateTimeOffset parsed;
            if (!DateTimeOffset.TryParse(
                    value,
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.RoundtripKind,
                    out parsed) ||
                value.IndexOf('T') < 0 ||
                (value.IndexOf('Z') < 0 && value.IndexOf('+') < 0 && value.LastIndexOf('-') <= value.IndexOf('T')))
            {
                throw new ArgumentException("timestampUtc must include a timezone", nameof(value));
            }
        }

        private string CurrentFile()
        {
            string[] files = Files();
            return files.Length == 0
                ? Path.Combine(_directory, "events-000001.jsonl")
                : files[files.Length - 1];
        }

        private string Rotate()
        {
            string[] files = Files();
            if (files.Length >= _maxFiles)
            {
                File.Delete(files[0]);
                files = Files();
            }

            int next = 1;
            if (files.Length > 0)
            {
                string name = Path.GetFileNameWithoutExtension(files[files.Length - 1]);
                int separator = name.LastIndexOf('-');
                if (separator >= 0)
                    int.TryParse(name.Substring(separator + 1), out next);
                next++;
            }
            return Path.Combine(_directory, string.Format(CultureInfo.InvariantCulture, "events-{0:000000}.jsonl", next));
        }

        private string[] Files()
        {
            if (!System.IO.Directory.Exists(_directory))
                return new string[0];
            string[] files = System.IO.Directory.GetFiles(_directory, "events-*.jsonl");
            Array.Sort(files, StringComparer.Ordinal);
            return files;
        }

        private static void AppendOptionalString(StringBuilder builder, string name, string value)
        {
            if (value == null)
                return;
            builder.Append(",\"").Append(name).Append("\":");
            AppendJsonString(builder, value);
        }

        private static void AppendJsonObject(StringBuilder builder, IDictionary<string, object> values)
        {
            builder.Append('{');
            bool first = true;
            foreach (KeyValuePair<string, object> pair in values)
            {
                if (string.IsNullOrWhiteSpace(pair.Key))
                    throw new ArgumentException("Property names must not be empty", nameof(values));
                if (!first)
                    builder.Append(',');
                first = false;
                AppendJsonString(builder, pair.Key);
                builder.Append(':');
                AppendJsonValue(builder, pair.Value);
            }
            builder.Append('}');
        }

        private static void AppendJsonValue(StringBuilder builder, object value)
        {
            if (value == null)
            {
                builder.Append("null");
                return;
            }
            if (value is string text)
            {
                AppendJsonString(builder, text);
                return;
            }
            if (value is bool boolean)
            {
                builder.Append(boolean ? "true" : "false");
                return;
            }
            if (value is IDictionary<string, object> dictionary)
            {
                AppendJsonObject(builder, dictionary);
                return;
            }
            if (value is IEnumerable sequence && !(value is string))
            {
                builder.Append('[');
                bool first = true;
                foreach (object item in sequence)
                {
                    if (!first)
                        builder.Append(',');
                    first = false;
                    AppendJsonValue(builder, item);
                }
                builder.Append(']');
                return;
            }
            if (value is byte || value is sbyte || value is short || value is ushort ||
                value is int || value is uint || value is long || value is ulong ||
                value is float || value is double || value is decimal)
            {
                builder.Append(Convert.ToString(value, CultureInfo.InvariantCulture));
                return;
            }
            throw new ArgumentException("Unsupported JSON property value: " + value.GetType().FullName);
        }

        private static void AppendJsonString(StringBuilder builder, string value)
        {
            builder.Append('"');
            foreach (char character in value)
            {
                switch (character)
                {
                    case '"': builder.Append("\\\""); break;
                    case '\\': builder.Append("\\\\"); break;
                    case '\b': builder.Append("\\b"); break;
                    case '\f': builder.Append("\\f"); break;
                    case '\n': builder.Append("\\n"); break;
                    case '\r': builder.Append("\\r"); break;
                    case '\t': builder.Append("\\t"); break;
                    default:
                        if (character < 32)
                            builder.Append("\\u").Append(((int)character).ToString("x4", CultureInfo.InvariantCulture));
                        else
                            builder.Append(character);
                        break;
                }
            }
            builder.Append('"');
        }
    }
}
