using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Games.ScrapToSkyline.EditorTests
{
    public sealed class TextureBudgetTests
    {
        [Test]
        public void GameTexturesStayWithinMobileBudget()
        {
            var paths = AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets/Games/ScrapToSkyline/Content" }).Select(AssetDatabase.GUIDToAssetPath).ToArray();
            Assert.That(paths.Length, Is.GreaterThan(20));
            foreach (var path in paths)
            {
                var importer = AssetImporter.GetAtPath(path) as TextureImporter;
                if (importer == null) continue;
                var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
                Assert.That(Mathf.Max(tex.width, tex.height), Is.LessThanOrEqualTo(1024), path + " exceeds 1024 px.");
                var android = importer.GetPlatformTextureSettings("Android");
                if (android.overridden)
                {
                    Assert.That(android.maxTextureSize, Is.LessThanOrEqualTo(1024), path + " Android max size.");
                    Assert.That(android.format.ToString(), Does.StartWith("ASTC"), path + " must use ASTC on Android.");
                }
            }
        }
    }
}
