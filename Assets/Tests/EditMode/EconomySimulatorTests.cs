using Games.ScrapToSkyline.Gameplay;
using Games.ScrapToSkyline.Idle;
using NUnit.Framework;
using UnityEditor;

namespace ScrapToSkyline.EditorTests
{
    /// <summary>Plays a simulated average player through the authored balance and checks pacing targets.</summary>
    public sealed class EconomySimulatorTests
    {
        private static EconomySimulator.Report Run()
        {
            var up = AssetDatabase.LoadAssetAtPath<CartUpgradeBalance>("Assets/Games/ScrapToSkyline/Content/CartUpgradeBalance.asset");
            var zones = AssetDatabase.LoadAssetAtPath<ZoneExpansionBalance>("Assets/Games/ScrapToSkyline/Content/ZoneExpansionBalance.asset");
            var pb = AssetDatabase.LoadAssetAtPath<ProgressionBalance>("Assets/Games/ScrapToSkyline/Content/Resources/ProgressionBalance.asset");
            var idle = AssetDatabase.LoadAssetAtPath<IdleIncomeSettings>("Assets/Games/ScrapToSkyline/Content/Resources/IdleIncomeSettings.asset");
            Assert.That(up != null && zones != null && pb != null && idle != null, "balance assets must exist");
            Assert.That(up.IsValid() && zones.IsValid() && pb.IsValid(), "balance assets must be valid");
            var report = new EconomySimulator(up, zones, pb, idle).Run();
            TestContext.WriteLine(report.ToString());
            return report;
        }

        [Test]
        public void FirstMinuteRewardsArriveFast()
        {
            var r = Run();
            Assert.That(r.firstCoins, Is.InRange(0f, 10f), "first coins within 10 s");
            Assert.That(r.firstRestoration, Is.InRange(0f, 30f), "first restoration within 30 s");
            Assert.That(r.firstUpgradeAffordable, Is.InRange(0f, 60f), "first upgrade affordable within 60 s");
        }

        [Test]
        public void DistrictsAndLandmarkUnlockOnSchedule()
        {
            var r = Run();
            Assert.That(r.zoneUnlock[0] / 60f, Is.InRange(7.5f, 12.5f), "Workshop Street around 8-12 min");
            Assert.That(r.zoneUnlock[1] / 60f, Is.InRange(30f, 45f), "Riverside Park around 30-45 min");
            Assert.That(r.landmarkComplete / 3600f, Is.InRange(2f, 3f), "final landmark around 2-3 h");
        }

        [Test]
        public void UpgradeTracksTakeHoursWithoutWalls()
        {
            var r = Run();
            Assert.That(r.allTracksMaxed / 3600f, Is.InRange(3f, 4.5f), "all tracks max after about 3-4 h");
            Assert.That(r.MaxGap(0, 600), Is.LessThanOrEqualTo(90f), "early game: something to buy every 60-90 s");
            Assert.That(r.MaxGap(600, 3600), Is.LessThanOrEqualTo(300f), "mid game: every 3-5 min");
            Assert.That(r.MaxGap(3600, float.MaxValue), Is.LessThanOrEqualTo(900f), "late game: every 8-15 min at most");
        }
    }
}
