using UnityEngine;

#if FIREBASE_ANALYTICS
using Firebase.Analytics;
using AnalyticsParameter = Firebase.Analytics.Parameter;
#else
using AnalyticsParameter = Games.ScrapToSkyline.Analytics.EditorAnalyticsParameter;
#endif

namespace Games.ScrapToSkyline.Analytics
{
#if !FIREBASE_ANALYTICS
    internal readonly struct EditorAnalyticsParameter
    {
        private readonly string _name;
        private readonly string _value;

        public EditorAnalyticsParameter(string name, string value)
        {
            _name = name;
            _value = value;
        }

        public EditorAnalyticsParameter(string name, int value)
            : this(name, value.ToString())
        {
        }

        public EditorAnalyticsParameter(string name, long value)
            : this(name, value.ToString())
        {
        }

        public override string ToString()
        {
            return _name + "=" + _value;
        }
    }
#endif

    public static class AnalyticsService
    {
        public static void SessionStart()
        {
            LogEvent("session_start");
        }

        public static void TutorialComplete()
        {
            LogEvent("tutorial_complete");
        }

        public static void SiteComplete(string siteId)
        {
            LogEvent("site_complete", StringParameter("site_id", siteId));
        }

        public static void ZoneUnlock(string zoneId)
        {
            LogEvent("zone_unlock", StringParameter("zone_id", zoneId));
        }

        public static void Upgrade(string type, int level)
        {
            LogEvent(
                "upgrade",
                StringParameter("upgrade_type", type),
                new AnalyticsParameter("upgrade_level", level));
        }

        public static void HelperHire()
        {
            LogEvent("helper_hire");
        }

        public static void AdRewardedShown(string placement)
        {
            LogEvent("ad_rewarded_shown", StringParameter("placement", placement));
        }

        public static void AdRewardedComplete(string placement)
        {
            LogEvent("ad_rewarded_complete", StringParameter("placement", placement));
        }

        public static void InterstitialShown()
        {
            LogEvent("interstitial_shown");
        }

        public static void Purchase(string productId)
        {
            LogEvent("purchase", StringParameter("product_id", productId));
        }

        public static void TutorialStep(int step, string name)
        {
            LogEvent("tutorial_step", new AnalyticsParameter("step", step), StringParameter("step_name", name));
        }

        public static void LevelUp(int level)
        {
            LogEvent("level_up", new AnalyticsParameter("level", level));
        }

        public static void DailyTaskComplete(string task)
        {
            LogEvent("daily_task_complete", StringParameter("task", task));
        }

        public static void AdRewardedOffer(string placement)
        {
            LogEvent("ad_rewarded_offer", StringParameter("placement", placement));
        }

        public static void OfflineClaim(int coins, bool doubled)
        {
            LogEvent("offline_claim", new AnalyticsParameter("coins", coins), new AnalyticsParameter("doubled", doubled ? 1 : 0));
        }

        private static AnalyticsParameter StringParameter(string name, string value)
        {
            return new AnalyticsParameter(name, value ?? string.Empty);
        }

        private static void LogEvent(string eventName, params AnalyticsParameter[] parameters)
        {
#if FIREBASE_ANALYTICS
            if (parameters == null || parameters.Length == 0)
                FirebaseAnalytics.LogEvent(eventName);
            else
                FirebaseAnalytics.LogEvent(eventName, parameters);
#elif UNITY_EDITOR
            string details = parameters == null || parameters.Length == 0
                ? string.Empty
                : " (" + string.Join(", ", parameters) + ")";
            Debug.Log("[Analytics] " + eventName + details);
#endif
        }
    }
}
