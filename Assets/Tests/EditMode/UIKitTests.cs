using System.IO;
using NUnit.Framework;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Games.ScrapToSkyline.EditorTests
{
    [TestFixture]
    public class UIKitTests
    {
        private const string RootDir = "Assets/Games/ScrapToSkyline/Content/UI";

        private static readonly string[] PrefabNames = new[]
        {
            "HUD",
            "UpgradePanel",
            "ZoneUnlockPopup",
            "OfflineEarningsPopup",
            "DailyGiftPopup",
            "MainMenu",
            "Settings"
        };

        [Test]
        public void UIKit_AllSevenPrefabs_ExistAndLoad()
        {
            Assert.AreEqual(7, PrefabNames.Length);

            foreach (string name in PrefabNames)
            {
                string path = $"{RootDir}/{name}.prefab";
                Assert.IsTrue(File.Exists(path), $"Missing prefab file at {path}");

                var go = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                Assert.IsNotNull(go, $"Failed to load prefab at {path}");
            }
        }

        [Test]
        public void UIKit_Prefabs_HaveCanvasScalerAndSafeArea()
        {
            foreach (string name in PrefabNames)
            {
                string path = $"{RootDir}/{name}.prefab";
                var go = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                Assert.IsNotNull(go);

                var canvas = go.GetComponent<Canvas>();
                Assert.IsNotNull(canvas, $"Prefab {name} must have a Canvas root.");

                var scaler = go.GetComponent<CanvasScaler>();
                Assert.IsNotNull(scaler, $"Prefab {name} must have a CanvasScaler.");
                Assert.AreEqual(CanvasScaler.ScaleMode.ScaleWithScreenSize, scaler.uiScaleMode);
                Assert.AreEqual(new Vector2(540, 960), scaler.referenceResolution);

                var safeArea = go.transform.Find("SafeArea");
                Assert.IsNotNull(safeArea, $"Prefab {name} must have a SafeArea container.");
            }
        }

        [Test]
        public void UIKit_Prefabs_UseTextMeshProUGUI_NoTinyText()
        {
            foreach (string name in PrefabNames)
            {
                string path = $"{RootDir}/{name}.prefab";
                var go = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                Assert.IsNotNull(go);

                // No legacy UnityEngine.UI.Text
                var legacyTexts = go.GetComponentsInChildren<Text>(true);
                Assert.AreEqual(0, legacyTexts.Length, $"Prefab {name} should not use legacy Text; found {legacyTexts.Length}.");

                var tmpTexts = go.GetComponentsInChildren<TextMeshProUGUI>(true);
                Assert.Greater(tmpTexts.Length, 0, $"Prefab {name} must contain TextMeshProUGUI elements.");

                foreach (var tmp in tmpTexts)
                {
                    Assert.IsFalse(string.IsNullOrEmpty(tmp.text), $"Prefab {name} text element {tmp.name} has empty text.");
                    Assert.GreaterOrEqual(tmp.fontSize, 12, $"Prefab {name} text element {tmp.name} font size {tmp.fontSize} is too small.");
                }
            }
        }

        [Test]
        public void UIKit_Prefabs_HaveButtonsWithEmptyHooksAndNoGameplayScripts()
        {
            foreach (string name in PrefabNames)
            {
                string path = $"{RootDir}/{name}.prefab";
                var go = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                Assert.IsNotNull(go);

                var buttons = go.GetComponentsInChildren<Button>(true);
                Assert.Greater(buttons.Length, 0, $"Prefab {name} should have button hooks.");

                foreach (var btn in buttons)
                {
                    Assert.IsNotNull(btn.targetGraphic, $"Button {btn.name} on {name} must have targetGraphic assigned.");
                }

                // Check that no gameplay MonoBehaviours exist (only uGUI & TMPro components)
                var components = go.GetComponentsInChildren<MonoBehaviour>(true);
                foreach (var comp in components)
                {
                    string ns = comp.GetType().Namespace ?? "";
                    bool isStandardUI = ns.StartsWith("UnityEngine.UI") || ns.StartsWith("TMPro") || ns.StartsWith("UnityEngine.EventSystems");
                    Assert.IsTrue(isStandardUI, $"Prefab {name} contains custom gameplay component: {comp.GetType().FullName}");
                }
            }
        }

        [Test]
        public void UIKit_HUD_Structure_Verified()
        {
            var hud = AssetDatabase.LoadAssetAtPath<GameObject>($"{RootDir}/HUD.prefab");
            Assert.IsNotNull(hud);

            var safe = hud.transform.Find("SafeArea");
            Assert.IsNotNull(safe.Find("CoinCounter"), "HUD must have CoinCounter.");
            Assert.IsNotNull(safe.Find("PauseButton"), "HUD must have PauseButton.");
            Assert.IsNotNull(safe.Find("GoalChip"), "HUD must have GoalChip.");
            Assert.IsNotNull(safe.Find("CartCard"), "HUD must have CartCard (cart load bar).");
        }

        [Test]
        public void UIKit_UpgradePanel_Structure_Verified()
        {
            var panel = AssetDatabase.LoadAssetAtPath<GameObject>($"{RootDir}/UpgradePanel.prefab");
            Assert.IsNotNull(panel);

            var card = panel.transform.Find("SafeArea/UpgradeCard");
            Assert.IsNotNull(card);
            Assert.IsNotNull(card.Find("Row_Capacity"), "UpgradePanel must have Row_Capacity.");
            Assert.IsNotNull(card.Find("Row_Speed"), "UpgradePanel must have Row_Speed.");
            Assert.IsNotNull(card.Find("Row_Magnet"), "UpgradePanel must have Row_Magnet.");

            // Verify level dots on a row
            var dots = card.Find("Row_Capacity/LevelDots");
            Assert.IsNotNull(dots);
            Assert.AreEqual(5, dots.childCount, "Row must have 5 level dots.");

            // Verify disabled state on Max level row
            var disabledBtn = card.Find("Row_Magnet/CostButton").GetComponent<Button>();
            Assert.IsNotNull(disabledBtn);
            Assert.IsFalse(disabledBtn.interactable, "Max level row button should be disabled.");
        }

        [Test]
        public void UIKit_Popups_Structure_Verified()
        {
            // 1. Zone Unlock
            var zonePopup = AssetDatabase.LoadAssetAtPath<GameObject>($"{RootDir}/ZoneUnlockPopup.prefab");
            Assert.IsNotNull(zonePopup.transform.Find("SafeArea/PopupCard/UnlockButton"));
            Assert.IsNotNull(zonePopup.transform.Find("SafeArea/PopupCard/PreviewBox"));

            // 2. Offline Earnings
            var offlinePopup = AssetDatabase.LoadAssetAtPath<GameObject>($"{RootDir}/OfflineEarningsPopup.prefab");
            Assert.IsNotNull(offlinePopup.transform.Find("SafeArea/PopupCard/WatchAdButton"), "Offline earnings must have 'Watch ad for 2x' button.");
            Assert.IsNotNull(offlinePopup.transform.Find("SafeArea/PopupCard/CollectButton"));
            Assert.IsNotNull(offlinePopup.transform.Find("SafeArea/PopupCard/CoinShowcase"));

            // 3. Daily Gift
            var dailyPopup = AssetDatabase.LoadAssetAtPath<GameObject>($"{RootDir}/DailyGiftPopup.prefab");
            Assert.IsNotNull(dailyPopup.transform.Find("SafeArea/PopupCard/ClaimButton"));
            Assert.IsNotNull(dailyPopup.transform.Find("SafeArea/PopupCard/Day_1"));
            Assert.IsNotNull(dailyPopup.transform.Find("SafeArea/PopupCard/Day_7"));
        }

        [Test]
        public void UIKit_MenuAndSettings_Structure_Verified()
        {
            // 1. Main Menu
            var menu = AssetDatabase.LoadAssetAtPath<GameObject>($"{RootDir}/MainMenu.prefab");
            Assert.IsNotNull(menu.transform.Find("SafeArea/PlayButton"), "MainMenu must have PlayButton.");
            Assert.IsNotNull(menu.transform.Find("SafeArea/SettingsButton"), "MainMenu must have SettingsButton.");

            // 2. Settings
            var settings = AssetDatabase.LoadAssetAtPath<GameObject>($"{RootDir}/Settings.prefab");
            var card = settings.transform.Find("SafeArea/SettingsCard");
            Assert.IsNotNull(card.Find("Toggle_Music"), "Settings must have Music toggle.");
            Assert.IsNotNull(card.Find("Toggle_SFX"), "Settings must have SFX toggle.");
            Assert.IsNotNull(card.Find("Toggle_Haptics"), "Settings must have Haptics toggle.");
            Assert.IsNotNull(card.Find("RestorePurchasesButton"), "Settings must have Restore Purchases button.");
        }

        [Test]
        public void MobileQuality_Settings_DefaultsAndToggleBehavior()
        {
            var settings = new Games.ScrapToSkyline.Gameplay.GameSettings();
            Assert.IsTrue(settings.highQuality, "High quality should be default.");

            string json = JsonUtility.ToJson(settings);
            var loaded = JsonUtility.FromJson<Games.ScrapToSkyline.Gameplay.GameSettings>(json);
            Assert.IsTrue(loaded.highQuality, "highQuality must roundtrip through JsonUtility.");

            loaded.highQuality = false;
            string lowJson = JsonUtility.ToJson(loaded);
            var reloaded = JsonUtility.FromJson<Games.ScrapToSkyline.Gameplay.GameSettings>(lowJson);
            Assert.IsFalse(reloaded.highQuality, "False highQuality must roundtrip through JsonUtility.");
        }
    }
}
