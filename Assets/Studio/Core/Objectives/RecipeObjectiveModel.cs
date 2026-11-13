using System;
using System.Collections.Generic;

namespace Studio.Core.Objectives
{
    /// <summary>
    /// Theme-neutral recipe objective model implementing IObjectiveEvaluator.
    /// Tracks integer recipe requirements by material ID, accepts deposits up to needed bounds,
    /// and reports completion state once all required materials are satisfied.
    /// </summary>
    public sealed class RecipeObjectiveModel : IObjectiveEvaluator
    {
        private readonly string _objectiveId;
        private readonly Dictionary<int, int> _required = new Dictionary<int, int>();
        private readonly Dictionary<int, int> _delivered = new Dictionary<int, int>();

        public string ObjectiveId => _objectiveId;

        public bool IsComplete
        {
            get
            {
                if (_required.Count == 0)
                    return false;

                foreach (var kvp in _required)
                {
                    if (GetDelivered(kvp.Key) < kvp.Value)
                        return false;
                }
                return true;
            }
        }

        public RecipeObjectiveModel(string objectiveId, IDictionary<int, int> recipe)
        {
            _objectiveId = objectiveId ?? throw new ArgumentNullException(nameof(objectiveId));
            if (recipe != null)
            {
                foreach (var kvp in recipe)
                {
                    if (kvp.Value > 0)
                        _required[kvp.Key] = kvp.Value;
                }
            }
        }

        public int GetRequired(int materialId) =>
            _required.TryGetValue(materialId, out int val) ? val : 0;

        public int GetDelivered(int materialId) =>
            _delivered.TryGetValue(materialId, out int val) ? val : 0;

        public int GetRemaining(int materialId)
        {
            int req = GetRequired(materialId);
            int del = GetDelivered(materialId);
            return Math.Max(0, req - del);
        }

        public int EvaluateDeposit(int materialId, int heldCount)
        {
            if (heldCount <= 0)
                return 0;

            int remaining = GetRemaining(materialId);
            return Math.Min(heldCount, remaining);
        }

        public bool TryDeposit(int materialId, int count)
        {
            if (count <= 0)
                return false;

            int remaining = GetRemaining(materialId);
            if (remaining <= 0 || count > remaining)
                return false;

            int current = GetDelivered(materialId);
            _delivered[materialId] = current + count;
            return true;
        }
    }
}
