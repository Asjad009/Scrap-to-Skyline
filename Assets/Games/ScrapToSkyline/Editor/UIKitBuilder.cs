using System;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Games.ScrapToSkyline.Editor
{
    public static class UIKitBuilder
    {
        private const string RootDir = "Assets/Games/ScrapToSkyline/Content/UI";
        private const string TexDir = RootDir + "/Textures";
        private const string FontPath = "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset";

        // Brand & Theme Palette
        private static readonly Color ColorInk = new Color(0.06f, 0.09f, 0.16f);          // #0F172A Dark Slate
        private static readonly Color ColorMuted = new Color(0.39f, 0.45f, 0.55f);        // #64748B Secondary Slate
        private static readonly Color ColorCardBg = new Color(1.00f, 1.00f, 1.00f, 0.98f); // #FFFFFF Card Body
        private static readonly Color ColorCardBorder = new Color(0.89f, 0.91f, 0.94f);    // #E2E8F0 Border
        private static readonly Color ColorTeal = new Color(0.08f, 0.72f, 0.65f);          // #14B8A6 Skyline Teal
        private static readonly Color ColorTealDark = new Color(0.05f, 0.58f, 0.53f);      // #0D9488 Darker Teal
        private static readonly Color ColorOrange = new Color(0.98f, 0.45f, 0.09f);        // #F97316 Marigold Orange
        private static readonly Color ColorOrangeDark = new Color(0.92f, 0.35f, 0.05f);    // #EA580C Darker Orange
        private static readonly Color ColorGold = new Color(0.96f, 0.62f, 0.04f);          // #F59E0B Coin Gold
        private static readonly Color ColorGreen = new Color(0.09f, 0.64f, 0.29f);         // #16A34A Ad / Bonus Green
        private static readonly Color ColorBackdrop = new Color(0.06f, 0.09f, 0.16f, 0.72f);// Modal Dimmer
        private static readonly Color ColorDisabled = new Color(0.80f, 0.84f, 0.88f);      // #CBD5E1 Disabled
        private static readonly Color ColorDisabledText = new Color(0.58f, 0.64f, 0.72f);  // #94A3B8 Disabled Text
        private static readonly Color ColorWood = new Color(1.00f, 0.57f, 0.12f);          // #FF921F Wood Badge
        private static readonly Color ColorMetal = new Color(0.12f, 0.64f, 0.98f);         // #1FA3FA Metal Badge

        [MenuItem("ScrapToSkyline/UI Kit/Build All")]
        public static void BuildAll()
        {
            Debug.Log("[UIKitBuilder] Starting Mobile UI Kit build...");
            EnsureDirectories();

            TMP_FontAsset font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontPath);
            if (font == null)
            {
                Debug.LogWarning("[UIKitBuilder] LiberationSans SDF font not found at " + FontPath);
            }

            // 1. Procedural Sprites Generation
            var sprites = GenerateSprites();

            // 2. Build the 7 Required Prefabs
            BuildHUDPrefab(font, sprites);
            BuildUpgradePanelPrefab(font, sprites);
            BuildZoneUnlockPopupPrefab(font, sprites);
            BuildOfflineEarningsPopupPrefab(font, sprites);
            BuildDailyGiftPopupPrefab(font, sprites);
            BuildMainMenuPrefab(font, sprites);
            BuildSettingsPrefab(font, sprites);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[UIKitBuilder] UI Kit build complete! 7 prefabs created under Assets/Games/ScrapToSkyline/Content/UI/");
        }

        private static void EnsureDirectories()
        {
            if (!AssetDatabase.IsValidFolder("Assets/Games/ScrapToSkyline/Content/UI"))
            {
                if (!AssetDatabase.IsValidFolder("Assets/Games/ScrapToSkyline/Content"))
                    AssetDatabase.CreateFolder("Assets/Games/ScrapToSkyline", "Content");
                AssetDatabase.CreateFolder("Assets/Games/ScrapToSkyline/Content", "UI");
            }

            if (!AssetDatabase.IsValidFolder(TexDir))
                AssetDatabase.CreateFolder(RootDir, "Textures");
        }

        // =========================================================================
        // PROCEDURAL SPRITES GENERATION
        // =========================================================================

        public class UISprites
        {
            public Sprite Card;
            public Sprite ButtonPrimary;
            public Sprite ButtonSecondary;
            public Sprite ButtonTeal;
            public Sprite ButtonGreen;
            public Sprite ButtonDisabled;
            public Sprite Pill;
            public Sprite BarTrack;
            public Sprite BarFill;
            public Sprite DotActive;
            public Sprite DotInactive;
            public Sprite Coin;
            public Sprite AdIcon;
            public Sprite ToggleTrackOn;
            public Sprite ToggleTrackOff;
            public Sprite ToggleKnob;
            public Sprite IconBox;
            public Sprite CloseX;
        }

        private static UISprites GenerateSprites()
        {
            var s = new UISprites();
            s.Card = CreateAndImportSprite("Sprite_Card", 64, 64, new Vector4(18, 18, 18, 18), (x, y, w, h) =>
            {
                float d = RoundedRectDistance(x, y, w, h, 16f);
                if (d < 0) return Color.white;
                if (d < 1.5f) return Color.Lerp(Color.white, ColorCardBorder, d / 1.5f);
                return Color.clear;
            });

            s.ButtonPrimary = CreateAndImportSprite("Sprite_Button_Primary", 64, 64, new Vector4(20, 20, 20, 20), (x, y, w, h) =>
            {
                float d = RoundedRectDistance(x, y, w, h, 18f);
                if (d < 0) return (y < 12) ? ColorOrangeDark : ColorOrange;
                return Color.clear;
            });

            s.ButtonSecondary = CreateAndImportSprite("Sprite_Button_Secondary", 64, 64, new Vector4(20, 20, 20, 20), (x, y, w, h) =>
            {
                float d = RoundedRectDistance(x, y, w, h, 18f);
                if (d < 0) return Color.white;
                if (d < 1.5f) return ColorCardBorder;
                return Color.clear;
            });

            s.ButtonTeal = CreateAndImportSprite("Sprite_Button_Teal", 64, 64, new Vector4(20, 20, 20, 20), (x, y, w, h) =>
            {
                float d = RoundedRectDistance(x, y, w, h, 18f);
                if (d < 0) return (y < 12) ? ColorTealDark : ColorTeal;
                return Color.clear;
            });

            s.ButtonGreen = CreateAndImportSprite("Sprite_Button_Green", 64, 64, new Vector4(20, 20, 20, 20), (x, y, w, h) =>
            {
                float d = RoundedRectDistance(x, y, w, h, 18f);
                if (d < 0) return (y < 12) ? new Color(0.07f, 0.52f, 0.23f) : ColorGreen;
                return Color.clear;
            });

            s.ButtonDisabled = CreateAndImportSprite("Sprite_Button_Disabled", 64, 64, new Vector4(20, 20, 20, 20), (x, y, w, h) =>
            {
                float d = RoundedRectDistance(x, y, w, h, 18f);
                if (d < 0) return ColorDisabled;
                return Color.clear;
            });

            s.Pill = CreateAndImportSprite("Sprite_Pill", 48, 48, new Vector4(23, 23, 23, 23), (x, y, w, h) =>
            {
                float d = RoundedRectDistance(x, y, w, h, 23f);
                if (d < 0) return Color.white;
                return Color.clear;
            });

            s.BarTrack = CreateAndImportSprite("Sprite_Bar_Track", 32, 32, new Vector4(12, 12, 12, 12), (x, y, w, h) =>
            {
                float d = RoundedRectDistance(x, y, w, h, 12f);
                if (d < 0) return new Color(0.85f, 0.88f, 0.92f);
                return Color.clear;
            });

            s.BarFill = CreateAndImportSprite("Sprite_Bar_Fill", 32, 32, new Vector4(12, 12, 12, 12), (x, y, w, h) =>
            {
                float d = RoundedRectDistance(x, y, w, h, 12f);
                if (d < 0) return ColorTeal;
                return Color.clear;
            });

            s.DotActive = CreateAndImportSprite("Sprite_Dot_Active", 32, 32, Vector4.zero, (x, y, w, h) =>
            {
                float dist = Vector2.Distance(new Vector2(x, y), new Vector2(15.5f, 15.5f));
                if (dist <= 13f) return ColorTeal;
                return Color.clear;
            });

            s.DotInactive = CreateAndImportSprite("Sprite_Dot_Inactive", 32, 32, Vector4.zero, (x, y, w, h) =>
            {
                float dist = Vector2.Distance(new Vector2(x, y), new Vector2(15.5f, 15.5f));
                if (dist <= 13f && dist >= 8f) return ColorCardBorder;
                return Color.clear;
            });

            s.Coin = CreateAndImportSprite("Sprite_Coin", 48, 48, Vector4.zero, (x, y, w, h) =>
            {
                float dist = Vector2.Distance(new Vector2(x, y), new Vector2(23.5f, 23.5f));
                if (dist <= 21f)
                {
                    if (dist > 18f) return new Color(0.85f, 0.52f, 0.04f); // dark rim
                    if (dist > 16f) return new Color(1.00f, 0.84f, 0.25f); // highlight rim
                    return ColorGold;
                }
                return Color.clear;
            });

            s.AdIcon = CreateAndImportSprite("Sprite_AdIcon", 48, 48, Vector4.zero, (x, y, w, h) =>
            {
                float dist = Vector2.Distance(new Vector2(x, y), new Vector2(23.5f, 23.5f));
                if (dist <= 21f)
                {
                    // Play triangle in center
                    float px = x - 18f;
                    float py = Mathf.Abs(y - 23.5f);
                    if (px >= 0 && px <= 14f && py <= (14f - px) * 0.75f)
                        return Color.white;
                    return ColorGreen;
                }
                return Color.clear;
            });

            s.ToggleTrackOn = CreateAndImportSprite("Sprite_ToggleTrack_On", 64, 36, new Vector4(17, 17, 17, 17), (x, y, w, h) =>
            {
                float d = RoundedRectDistance(x, y, w, h, 17f);
                if (d < 0) return ColorTeal;
                return Color.clear;
            });

            s.ToggleTrackOff = CreateAndImportSprite("Sprite_ToggleTrack_Off", 64, 36, new Vector4(17, 17, 17, 17), (x, y, w, h) =>
            {
                float d = RoundedRectDistance(x, y, w, h, 17f);
                if (d < 0) return ColorDisabled;
                return Color.clear;
            });

            s.ToggleKnob = CreateAndImportSprite("Sprite_ToggleKnob", 32, 32, Vector4.zero, (x, y, w, h) =>
            {
                float dist = Vector2.Distance(new Vector2(x, y), new Vector2(15.5f, 15.5f));
                if (dist <= 14f) return Color.white;
                return Color.clear;
            });

            s.IconBox = CreateAndImportSprite("Sprite_IconBox", 48, 48, new Vector4(14, 14, 14, 14), (x, y, w, h) =>
            {
                float d = RoundedRectDistance(x, y, w, h, 12f);
                if (d < 0) return new Color(0.94f, 0.96f, 0.98f);
                if (d < 1.5f) return ColorCardBorder;
                return Color.clear;
            });

            s.CloseX = CreateAndImportSprite("Sprite_CloseX", 40, 40, Vector4.zero, (x, y, w, h) =>
            {
                float dist = Vector2.Distance(new Vector2(x, y), new Vector2(19.5f, 19.5f));
                if (dist <= 18f)
                {
                    float dx = Mathf.Abs(x - 19.5f);
                    float dy = Mathf.Abs(y - 19.5f);
                    if (Mathf.Abs(dx - dy) < 2.5f && dx < 10f && dy < 10f)
                        return ColorInk;
                    return new Color(0.92f, 0.94f, 0.96f);
                }
                return Color.clear;
            });

            return s;
        }

        private static float RoundedRectDistance(float x, float y, float w, float h, float radius)
        {
            float dx = Mathf.Max(radius - x, 0, x - (w - radius));
            float dy = Mathf.Max(radius - y, 0, y - (h - radius));
            if (dx > 0 && dy > 0)
                return Mathf.Sqrt(dx * dx + dy * dy) - radius;
            return -1f;
        }

        private static Sprite CreateAndImportSprite(string name, int w, int h, Vector4 border, Func<int, int, int, int, Color> colorFunc)
        {
            string pngPath = $"{TexDir}/{name}.png";
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    tex.SetPixel(x, y, colorFunc(x, y, w, h));
                }
            }
            tex.Apply();

            byte[] bytes = tex.EncodeToPNG();
            string physicalPath = Path.Combine(Application.dataPath, pngPath.Substring("Assets/".Length));
            string dir = Path.GetDirectoryName(physicalPath);
            if (!Directory.Exists(dir))
                Directory.CreateDirectory(dir);
            File.WriteAllBytes(physicalPath, bytes);
            AssetDatabase.ImportAsset(pngPath, ImportAssetOptions.ForceUpdate);

            var importer = AssetImporter.GetAtPath(pngPath) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.spriteBorder = border;
                importer.spritePivot = new Vector2(0.5f, 0.5f);
                importer.spritePixelsPerUnit = 100f;
                importer.filterMode = FilterMode.Bilinear;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.isReadable = false;
                importer.mipmapEnabled = false;
                importer.SaveAndReimport();
            }

            return AssetDatabase.LoadAssetAtPath<Sprite>(pngPath);
        }

        // =========================================================================
        // PREFAB 1: HUD
        // =========================================================================

        private static void BuildHUDPrefab(TMP_FontAsset font, UISprites sp)
        {
            var root = CreateCanvasRoot("HUD");
            var safe = CreateSafeArea(root.transform);

            // 1. Top Bar: Coin Counter (Left) & Pause Button (Right)
            var coinPill = CreatePanel(safe, "CoinCounter", new Vector2(170, 52), sp.Pill, Color.white);
            SetAnchors(coinPill, 0f, 1f, 0f, 1f, new Vector2(16, -68), new Vector2(186, -16));

            var coinIcon = CreateImage(coinPill, "CoinIcon", new Vector2(36, 36), sp.Coin, Color.white);
            SetAnchors(coinIcon, 0f, 0.5f, 0f, 0.5f, new Vector2(8, -18), new Vector2(44, 18));

            var coinText = CreateText(coinPill, "CoinText", "1,250", 22, ColorInk, TextAlignmentOptions.Left, font, true);
            SetAnchors(coinText.rectTransform, 0f, 0f, 1f, 1f, new Vector2(50, 0), new Vector2(-12, 0));

            // Pause Button (Top-Right, 52x52)
            var pauseBtn = CreateButton(safe, "PauseButton", "||", new Vector2(52, 52), sp.ButtonSecondary, Color.white, ColorInk, 24, font);
            SetAnchors(pauseBtn.GetComponent<RectTransform>(), 1f, 1f, 1f, 1f, new Vector2(-68, -68), new Vector2(-16, -16));

            // 2. Current Goal Chip (Top-Center, under top bar)
            var goalChip = CreatePanel(safe, "GoalChip", new Vector2(508, 96), sp.Card, ColorCardBg);
            SetAnchors(goalChip, 0.5f, 1f, 0.5f, 1f, new Vector2(-254, -180), new Vector2(254, -84));

            var goalBadge = CreatePanel(goalChip, "Badge", new Vector2(140, 26), sp.Pill, ColorTeal);
            SetAnchors(goalBadge, 0f, 1f, 0f, 1f, new Vector2(14, -36), new Vector2(154, -10));
            var badgeText = CreateText(goalBadge, "BadgeText", "JOB 1 OF 3", 14, Color.white, TextAlignmentOptions.Center, font, true);
            Stretch(badgeText.rectTransform);

            var goalTitle = CreateText(goalChip, "GoalTitle", "Restore Street Kiosk", 22, ColorInk, TextAlignmentOptions.Left, font, true);
            SetAnchors(goalTitle.rectTransform, 0f, 1f, 1f, 1f, new Vector2(166, -38), new Vector2(-16, -8));

            var goalDesc = CreateText(goalChip, "GoalProgressText", "Delivered 6 / 12 Wood Scraps", 16, ColorMuted, TextAlignmentOptions.Left, font, false);
            SetAnchors(goalDesc.rectTransform, 0f, 0f, 1f, 0f, new Vector2(14, 28), new Vector2(-16, 52));

            var goalBarTrack = CreateImage(goalChip, "ProgressBarTrack", new Vector2(480, 12), sp.BarTrack, Color.white);
            SetAnchors(goalBarTrack, 0f, 0f, 1f, 0f, new Vector2(14, 10), new Vector2(-14, 22));
            var goalBarFill = CreateImage(goalBarTrack, "ProgressBarFill", new Vector2(240, 12), sp.BarFill, ColorOrange);
            SetAnchors(goalBarFill, 0f, 0f, 0.5f, 1f, Vector2.zero, Vector2.zero);

            // 3. Bottom Bar: Cart Load Card (Anchored to bottom)
            var cartCard = CreatePanel(safe, "CartCard", new Vector2(508, 120), sp.Card, ColorCardBg);
            SetAnchors(cartCard, 0.5f, 0f, 0.5f, 0f, new Vector2(-254, 20), new Vector2(254, 140));

            var cartBadge = CreatePanel(cartCard, "CartBadge", new Vector2(120, 26), sp.Pill, ColorTeal);
            SetAnchors(cartBadge, 0f, 1f, 0f, 1f, new Vector2(16, -38), new Vector2(136, -12));
            var cartBadgeText = CreateText(cartBadge, "Text", "YOUR CART", 14, Color.white, TextAlignmentOptions.Center, font, true);
            Stretch(cartBadgeText.rectTransform);

            var cartLoadCount = CreateText(cartCard, "CartCountText", "8 / 12", 28, ColorInk, TextAlignmentOptions.Left, font, true);
            SetAnchors(cartLoadCount.rectTransform, 0f, 1f, 0f, 1f, new Vector2(150, -42), new Vector2(280, -10));

            var cartMaterialSplit = CreateText(cartCard, "MaterialSplit", "Wood: 6   Metal: 2", 17, ColorMuted, TextAlignmentOptions.Right, font, false);
            SetAnchors(cartMaterialSplit.rectTransform, 0f, 1f, 1f, 1f, new Vector2(280, -40), new Vector2(-16, -12));

            // Load Progress Bar
            var cartBarTrack = CreateImage(cartCard, "CartBarTrack", new Vector2(476, 22), sp.BarTrack, Color.white);
            SetAnchors(cartBarTrack, 0f, 0f, 1f, 0f, new Vector2(16, 24), new Vector2(-16, 46));
            var cartBarFill = CreateImage(cartBarTrack, "CartBarFill", new Vector2(317, 22), sp.BarFill, ColorTeal);
            SetAnchors(cartBarFill, 0f, 0f, 0.67f, 1f, Vector2.zero, Vector2.zero);

            SaveAsPrefab(root, "HUD");
        }

        // =========================================================================
        // PREFAB 2: UPGRADE PANEL
        // =========================================================================

        private static void BuildUpgradePanelPrefab(TMP_FontAsset font, UISprites sp)
        {
            var root = CreateCanvasRoot("UpgradePanel");
            CreateBackdrop(root.transform, sp.Card);

            var safe = CreateSafeArea(root.transform);
            var card = CreatePanel(safe, "UpgradeCard", new Vector2(480, 660), sp.Card, ColorCardBg);
            SetCenter(card, 0, 0, 480, 660);

            // Header
            var title = CreateText(card, "HeaderTitle", "CART UPGRADES", 28, ColorInk, TextAlignmentOptions.Left, font, true);
            SetAnchors(title.rectTransform, 0f, 1f, 1f, 1f, new Vector2(24, -54), new Vector2(-70, -18));

            var subtitle = CreateText(card, "HeaderSubtitle", "Expand your capacity, push speed & magnet", 16, ColorMuted, TextAlignmentOptions.Left, font, false);
            SetAnchors(subtitle.rectTransform, 0f, 1f, 1f, 1f, new Vector2(24, -84), new Vector2(-24, -56));

            var closeBtn = CreateButton(card, "CloseButton", "X", new Vector2(44, 44), sp.CloseX, Color.white, ColorInk, 20, font);
            SetAnchors(closeBtn.GetComponent<RectTransform>(), 1f, 1f, 1f, 1f, new Vector2(-60, -60), new Vector2(-16, -16));

            // 3 Upgrade Rows
            float startY = -110f;
            float rowHeight = 130f;

            // Row 1: Cart Capacity
            BuildUpgradeRow(card, "Row_Capacity", "Max Capacity", "Carry +4 more materials", 3, 5, "150", false, startY, font, sp);
            // Row 2: Push Speed
            BuildUpgradeRow(card, "Row_Speed", "Movement Speed", "Push the cart 15% faster", 2, 5, "250", false, startY - rowHeight, font, sp);
            // Row 3: Pickup Magnet (Max Level / Disabled State)
            BuildUpgradeRow(card, "Row_Magnet", "Magnet Radius", "Pull scraps from further away", 5, 5, "MAX", true, startY - rowHeight * 2, font, sp);

            // Footer Balance
            var balanceChip = CreatePanel(card, "BalanceChip", new Vector2(240, 44), sp.Pill, new Color(0.95f, 0.96f, 0.98f));
            SetAnchors(balanceChip, 0.5f, 0f, 0.5f, 0f, new Vector2(-120, 24), new Vector2(120, 68));
            var coinIcon = CreateImage(balanceChip, "CoinIcon", new Vector2(28, 28), sp.Coin, Color.white);
            SetAnchors(coinIcon, 0f, 0.5f, 0f, 0.5f, new Vector2(12, -14), new Vector2(40, 14));
            var balanceText = CreateText(balanceChip, "BalanceText", "Coins: 1,250", 18, ColorInk, TextAlignmentOptions.Left, font, true);
            SetAnchors(balanceText.rectTransform, 0f, 0f, 1f, 1f, new Vector2(48, 0), new Vector2(-12, 0));

            SaveAsPrefab(root, "UpgradePanel");
        }

        private static void BuildUpgradeRow(RectTransform parent, string name, string rowTitle, string rowDesc,
            int currentLevel, int maxLevel, string costText, bool isDisabled, float posY, TMP_FontAsset font, UISprites sp)
        {
            var row = CreatePanel(parent, name, new Vector2(432, 116), sp.Card, new Color(0.97f, 0.98f, 0.99f));
            SetAnchors(row, 0.5f, 1f, 0.5f, 1f, new Vector2(-216, posY - 116), new Vector2(216, posY));

            // Icon Box
            var iconBox = CreateImage(row, "IconBox", new Vector2(56, 56), sp.IconBox, Color.white);
            SetAnchors(iconBox, 0f, 0.5f, 0f, 0.5f, new Vector2(14, -28), new Vector2(70, 28));

            // Title & Desc
            var title = CreateText(row, "Title", rowTitle, 20, ColorInk, TextAlignmentOptions.Left, font, true);
            SetAnchors(title.rectTransform, 0f, 1f, 0f, 1f, new Vector2(80, -38), new Vector2(280, -12));

            var desc = CreateText(row, "Desc", rowDesc, 14, ColorMuted, TextAlignmentOptions.Left, font, false);
            SetAnchors(desc.rectTransform, 0f, 1f, 0f, 1f, new Vector2(80, -66), new Vector2(280, -40));

            // Level Dots Container (5 dots)
            var dotsContainer = CreateEmptyRect(row, "LevelDots");
            SetAnchors(dotsContainer, 0f, 0f, 0f, 0f, new Vector2(80, 14), new Vector2(240, 42));
            for (int i = 0; i < maxLevel; i++)
            {
                bool active = i < currentLevel;
                var dotSprite = active ? sp.DotActive : sp.DotInactive;
                var dot = CreateImage(dotsContainer, $"Dot_{i + 1}", new Vector2(20, 20), dotSprite, Color.white);
                SetAnchors(dot, 0f, 0.5f, 0f, 0.5f, new Vector2(i * 24, -10), new Vector2(i * 24 + 20, 10));
            }

            // Cost Button (or Disabled Max button)
            if (isDisabled)
            {
                var btn = CreateButton(row, "CostButton", "MAX", new Vector2(120, 52), sp.ButtonDisabled, ColorDisabled, ColorDisabledText, 18, font);
                btn.interactable = false;
                SetAnchors(btn.GetComponent<RectTransform>(), 1f, 0.5f, 1f, 0.5f, new Vector2(-134, -26), new Vector2(-14, 26));
            }
            else
            {
                var btn = CreateButton(row, "CostButton", costText, new Vector2(124, 52), sp.ButtonPrimary, ColorOrange, Color.white, 20, font);
                SetAnchors(btn.GetComponent<RectTransform>(), 1f, 0.5f, 1f, 0.5f, new Vector2(-138, -26), new Vector2(-14, 26));
                // Add mini coin icon inside button
                var btnCoin = CreateImage(btn.GetComponent<RectTransform>(), "BtnCoin", new Vector2(22, 22), sp.Coin, Color.white);
                SetAnchors(btnCoin, 0f, 0.5f, 0f, 0.5f, new Vector2(10, -11), new Vector2(32, 11));
            }
        }

        // =========================================================================
        // PREFAB 3: ZONE UNLOCK POPUP
        // =========================================================================

        private static void BuildZoneUnlockPopupPrefab(TMP_FontAsset font, UISprites sp)
        {
            var root = CreateCanvasRoot("ZoneUnlockPopup");
            CreateBackdrop(root.transform, sp.Card);

            var safe = CreateSafeArea(root.transform);
            var card = CreatePanel(safe, "PopupCard", new Vector2(460, 580), sp.Card, ColorCardBg);
            SetCenter(card, 0, 0, 460, 580);

            // Close button
            var closeBtn = CreateButton(card, "CloseButton", "X", new Vector2(44, 44), sp.CloseX, Color.white, ColorInk, 20, font);
            SetAnchors(closeBtn.GetComponent<RectTransform>(), 1f, 1f, 1f, 1f, new Vector2(-58, -58), new Vector2(-14, -14));

            // Header Banner
            var header = CreateText(card, "HeaderTitle", "ZONE UNLOCKED!", 30, ColorOrange, TextAlignmentOptions.Center, font, true);
            SetAnchors(header.rectTransform, 0f, 1f, 1f, 1f, new Vector2(24, -64), new Vector2(-24, -22));

            // Zone Preview Placeholder Art Box
            var previewBox = CreatePanel(card, "PreviewBox", new Vector2(400, 180), sp.Card, new Color(0.92f, 0.95f, 0.98f));
            SetAnchors(previewBox, 0.5f, 1f, 0.5f, 1f, new Vector2(-200, -256), new Vector2(200, -76));
            var previewLabel = CreateText(previewBox, "PlaceholderLabel", "WORKSHOP STREET\nPREVIEW", 22, ColorMuted, TextAlignmentOptions.Center, font, true);
            Stretch(previewLabel.rectTransform);

            // Zone Title & Description
            var zoneTitle = CreateText(card, "ZoneTitle", "Workshop Street", 26, ColorInk, TextAlignmentOptions.Center, font, true);
            SetAnchors(zoneTitle.rectTransform, 0f, 1f, 1f, 1f, new Vector2(24, -300), new Vector2(-24, -264));

            var desc = CreateText(card, "ZoneDesc", "New craftsman kiosks, repair benches, and tool sheds await your restoration!", 17, ColorMuted, TextAlignmentOptions.Center, font, false);
            SetAnchors(desc.rectTransform, 0f, 1f, 1f, 1f, new Vector2(28, -366), new Vector2(-28, -306));

            // Feature Badges
            var badgeRow = CreateEmptyRect(card, "FeatureBadges");
            SetAnchors(badgeRow, 0.5f, 1f, 0.5f, 1f, new Vector2(-190, -420), new Vector2(190, -376));
            var b1 = CreatePillBadge(badgeRow, "B1", "3 New Jobs", ColorTeal, font, sp);
            SetAnchors(b1, 0f, 0f, 0.48f, 1f, Vector2.zero, Vector2.zero);
            var b2 = CreatePillBadge(badgeRow, "B2", "+500 Bonus", ColorGold, font, sp);
            SetAnchors(b2, 0.52f, 0f, 1f, 1f, Vector2.zero, Vector2.zero);

            // Primary Action Button
            var unlockBtn = CreateButton(card, "UnlockButton", "ENTER ZONE", new Vector2(400, 62), sp.ButtonPrimary, ColorOrange, Color.white, 24, font);
            SetAnchors(unlockBtn.GetComponent<RectTransform>(), 0.5f, 0f, 0.5f, 0f, new Vector2(-200, 26), new Vector2(200, 88));

            SaveAsPrefab(root, "ZoneUnlockPopup");
        }

        // =========================================================================
        // PREFAB 4: OFFLINE EARNINGS POPUP
        // =========================================================================

        private static void BuildOfflineEarningsPopupPrefab(TMP_FontAsset font, UISprites sp)
        {
            var root = CreateCanvasRoot("OfflineEarningsPopup");
            CreateBackdrop(root.transform, sp.Card);

            var safe = CreateSafeArea(root.transform);
            var card = CreatePanel(safe, "PopupCard", new Vector2(460, 560), sp.Card, ColorCardBg);
            SetCenter(card, 0, 0, 460, 560);

            // Close button
            var closeBtn = CreateButton(card, "CloseButton", "X", new Vector2(44, 44), sp.CloseX, Color.white, ColorInk, 20, font);
            SetAnchors(closeBtn.GetComponent<RectTransform>(), 1f, 1f, 1f, 1f, new Vector2(-58, -58), new Vector2(-14, -14));

            // Header
            var title = CreateText(card, "HeaderTitle", "WELCOME BACK!", 32, ColorInk, TextAlignmentOptions.Center, font, true);
            SetAnchors(title.rectTransform, 0f, 1f, 1f, 1f, new Vector2(24, -64), new Vector2(-24, -20));

            var subtitle = CreateText(card, "HeaderSubtitle", "Your workshop earned coins while you were away", 16, ColorMuted, TextAlignmentOptions.Center, font, false);
            SetAnchors(subtitle.rectTransform, 0f, 1f, 1f, 1f, new Vector2(24, -98), new Vector2(-24, -68));

            // Time Away Pill
            var timePill = CreatePanel(card, "TimePill", new Vector2(200, 36), sp.Pill, new Color(0.94f, 0.96f, 0.98f));
            SetAnchors(timePill, 0.5f, 1f, 0.5f, 1f, new Vector2(-100, -148), new Vector2(100, -112));
            var timeText = CreateText(timePill, "TimeText", "Away: 3h 45m", 16, ColorMuted, TextAlignmentOptions.Center, font, true);
            Stretch(timeText.rectTransform);

            // Big Coin Showcase
            var coinShowcase = CreatePanel(card, "CoinShowcase", new Vector2(380, 120), sp.Card, new Color(0.99f, 0.98f, 0.93f));
            SetAnchors(coinShowcase, 0.5f, 1f, 0.5f, 1f, new Vector2(-190, -285), new Vector2(190, -165));

            var bigCoin = CreateImage(coinShowcase, "BigCoin", new Vector2(64, 64), sp.Coin, Color.white);
            SetAnchors(bigCoin, 0f, 0.5f, 0f, 0.5f, new Vector2(24, -32), new Vector2(88, 32));

            var coinAmount = CreateText(coinShowcase, "CoinAmount", "+450", 38, ColorGold, TextAlignmentOptions.Left, font, true);
            SetAnchors(coinAmount.rectTransform, 0f, 0.5f, 1f, 0.5f, new Vector2(104, -24), new Vector2(-20, 24));

            // 1. Watch Ad for 2x Button (Green bonus button)
            var doubleBtn = CreateButton(card, "WatchAdButton", "WATCH AD FOR 2X  (+900)", new Vector2(400, 64), sp.ButtonGreen, ColorGreen, Color.white, 21, font);
            SetAnchors(doubleBtn.GetComponent<RectTransform>(), 0.5f, 0f, 0.5f, 0f, new Vector2(-200, 96), new Vector2(200, 160));
            var adIcon = CreateImage(doubleBtn.GetComponent<RectTransform>(), "AdIcon", new Vector2(32, 32), sp.AdIcon, Color.white);
            SetAnchors(adIcon, 0f, 0.5f, 0f, 0.5f, new Vector2(14, -16), new Vector2(46, 16));

            // 2. Standard Claim Button (Secondary)
            var claimBtn = CreateButton(card, "CollectButton", "Collect 450 Coins", new Vector2(400, 52), sp.ButtonSecondary, Color.white, ColorInk, 19, font);
            SetAnchors(claimBtn.GetComponent<RectTransform>(), 0.5f, 0f, 0.5f, 0f, new Vector2(-200, 28), new Vector2(200, 80));

            SaveAsPrefab(root, "OfflineEarningsPopup");
        }

        // =========================================================================
        // PREFAB 5: DAILY GIFT POPUP
        // =========================================================================

        private static void BuildDailyGiftPopupPrefab(TMP_FontAsset font, UISprites sp)
        {
            var root = CreateCanvasRoot("DailyGiftPopup");
            CreateBackdrop(root.transform, sp.Card);

            var safe = CreateSafeArea(root.transform);
            var card = CreatePanel(safe, "PopupCard", new Vector2(480, 640), sp.Card, ColorCardBg);
            SetCenter(card, 0, 0, 480, 640);

            // Close button
            var closeBtn = CreateButton(card, "CloseButton", "X", new Vector2(44, 44), sp.CloseX, Color.white, ColorInk, 20, font);
            SetAnchors(closeBtn.GetComponent<RectTransform>(), 1f, 1f, 1f, 1f, new Vector2(-58, -58), new Vector2(-14, -14));

            // Header
            var title = CreateText(card, "HeaderTitle", "DAILY REWARDS", 30, ColorInk, TextAlignmentOptions.Center, font, true);
            SetAnchors(title.rectTransform, 0f, 1f, 1f, 1f, new Vector2(24, -62), new Vector2(-24, -20));

            var subtitle = CreateText(card, "HeaderSubtitle", "Log in every day for bigger rewards!", 16, ColorMuted, TextAlignmentOptions.Center, font, false);
            SetAnchors(subtitle.rectTransform, 0f, 1f, 1f, 1f, new Vector2(24, -94), new Vector2(-24, -66));

            // Day Cards Row 1 (Days 1 to 4)
            float cardW = 98f;
            float cardH = 110f;
            float spacingX = 108f;
            float startX = -162f;

            for (int d = 1; d <= 4; d++)
            {
                bool isPast = d < 3;
                bool isToday = d == 3;
                string dayName = $"Day_{d}";
                Color bgCol = isToday ? new Color(1.00f, 0.98f, 0.90f) : new Color(0.95f, 0.96f, 0.98f);
                var dayCard = CreatePanel(card, dayName, new Vector2(cardW, cardH), sp.Card, bgCol);
                float posX = startX + (d - 1) * spacingX;
                SetAnchors(dayCard, 0.5f, 1f, 0.5f, 1f, new Vector2(posX - cardW * 0.5f, -230), new Vector2(posX + cardW * 0.5f, -120));

                var dayHeader = CreateText(dayCard, "DayLabel", $"Day {d}", 15, isToday ? ColorOrange : ColorInk, TextAlignmentOptions.Center, font, true);
                SetAnchors(dayHeader.rectTransform, 0f, 1f, 1f, 1f, new Vector2(4, -28), new Vector2(-4, -6));

                var coinImg = CreateImage(dayCard, "CoinIcon", new Vector2(32, 32), sp.Coin, Color.white);
                SetAnchors(coinImg, 0.5f, 0.5f, 0.5f, 0.5f, new Vector2(-16, -16), new Vector2(16, 16));

                var rewardAmt = CreateText(dayCard, "Amount", $"+{d * 50}", 15, ColorGold, TextAlignmentOptions.Center, font, true);
                SetAnchors(rewardAmt.rectTransform, 0f, 0f, 1f, 0f, new Vector2(4, 6), new Vector2(-4, 26));

                if (isPast)
                {
                    // Claimed checkmark overlay
                    var check = CreatePanel(dayCard, "CheckmarkBadge", new Vector2(cardW, cardH), sp.Card, new Color(0.1f, 0.7f, 0.3f, 0.35f));
                    Stretch(check);
                }
            }

            // Day Cards Row 2 (Days 5 to 7)
            for (int d = 5; d <= 7; d++)
            {
                string dayName = $"Day_{d}";
                bool isDay7 = d == 7;
                float w = isDay7 ? 190f : cardW;
                var dayCard = CreatePanel(card, dayName, new Vector2(w, cardH), sp.Card, new Color(0.95f, 0.96f, 0.98f));
                float posX = (d == 5) ? -135f : (d == 6) ? -27f : 120f;
                SetAnchors(dayCard, 0.5f, 1f, 0.5f, 1f, new Vector2(posX - w * 0.5f, -360), new Vector2(posX + w * 0.5f, -250));

                var dayHeader = CreateText(dayCard, "DayLabel", isDay7 ? "Day 7 (SUPER)" : $"Day {d}", 15, isDay7 ? ColorTeal : ColorInk, TextAlignmentOptions.Center, font, true);
                SetAnchors(dayHeader.rectTransform, 0f, 1f, 1f, 1f, new Vector2(4, -28), new Vector2(-4, -6));

                var coinImg = CreateImage(dayCard, "Icon", new Vector2(36, 36), sp.Coin, Color.white);
                SetAnchors(coinImg, 0.5f, 0.5f, 0.5f, 0.5f, new Vector2(-18, -18), new Vector2(18, 18));

                var rewardAmt = CreateText(dayCard, "Amount", isDay7 ? "+1,000 & SKIN" : $"+{d * 75}", 15, ColorGold, TextAlignmentOptions.Center, font, true);
                SetAnchors(rewardAmt.rectTransform, 0f, 0f, 1f, 0f, new Vector2(4, 6), new Vector2(-4, 26));
            }

            // Big Highlight Card for Day 3 (Today)
            var todayHighlight = CreatePanel(card, "TodayHighlight", new Vector2(420, 76), sp.Card, new Color(0.99f, 0.98f, 0.92f));
            SetAnchors(todayHighlight, 0.5f, 1f, 0.5f, 1f, new Vector2(-210, -455), new Vector2(210, -379));
            var todayText = CreateText(todayHighlight, "TodayLabel", "TODAY'S GIFT: 150 COINS", 20, ColorOrange, TextAlignmentOptions.Center, font, true);
            Stretch(todayText.rectTransform);

            // Primary Claim Button
            var claimBtn = CreateButton(card, "ClaimButton", "CLAIM DAY 3 GIFT", new Vector2(420, 64), sp.ButtonTeal, ColorTeal, Color.white, 23, font);
            SetAnchors(claimBtn.GetComponent<RectTransform>(), 0.5f, 0f, 0.5f, 0f, new Vector2(-210, 30), new Vector2(210, 94));

            SaveAsPrefab(root, "DailyGiftPopup");
        }

        // =========================================================================
        // PREFAB 6: MAIN MENU
        // =========================================================================

        private static void BuildMainMenuPrefab(TMP_FontAsset font, UISprites sp)
        {
            var root = CreateCanvasRoot("MainMenu");

            // Fullscreen Soft Gradient/Panel
            var bg = CreateImage(root.transform, "Background", new Vector2(540, 960), sp.Card, new Color(0.94f, 0.96f, 0.99f));
            Stretch(bg);

            var safe = CreateSafeArea(root.transform);

            // Top Status Bar: Version (Left) & Coins (Right)
            var verPill = CreatePanel(safe, "VersionChip", new Vector2(140, 36), sp.Pill, Color.white);
            SetAnchors(verPill, 0f, 1f, 0f, 1f, new Vector2(20, -56), new Vector2(160, -20));
            var verText = CreateText(verPill, "Text", "v0.4.0 PROTOTYPE", 13, ColorMuted, TextAlignmentOptions.Center, font, true);
            Stretch(verText.rectTransform);

            var coinPill = CreatePanel(safe, "CoinBadge", new Vector2(140, 44), sp.Pill, Color.white);
            SetAnchors(coinPill, 1f, 1f, 1f, 1f, new Vector2(-160, -60), new Vector2(-20, -16));
            var coinIcon = CreateImage(coinPill, "CoinIcon", new Vector2(30, 30), sp.Coin, Color.white);
            SetAnchors(coinIcon, 0f, 0.5f, 0f, 0.5f, new Vector2(8, -15), new Vector2(38, 15));
            var coinText = CreateText(coinPill, "CoinText", "1,250", 18, ColorInk, TextAlignmentOptions.Left, font, true);
            SetAnchors(coinText.rectTransform, 0f, 0f, 1f, 1f, new Vector2(44, 0), new Vector2(-10, 0));

            // Center Logo & Hero
            var logoCard = CreateEmptyRect(safe, "LogoContainer");
            SetAnchors(logoCard, 0.5f, 1f, 0.5f, 1f, new Vector2(-240, -320), new Vector2(240, -120));

            var logoTitle = CreateText(logoCard, "LogoTitle", "SCRAP TO\nSKYLINE", 42, ColorInk, TextAlignmentOptions.Center, font, true);
            SetAnchors(logoTitle.rectTransform, 0f, 0.35f, 1f, 1f, Vector2.zero, Vector2.zero);

            var logoTagline = CreateText(logoCard, "LogoTagline", "COLLECT · RESTORE · BUILD", 17, ColorTeal, TextAlignmentOptions.Center, font, true);
            SetAnchors(logoTagline.rectTransform, 0f, 0f, 1f, 0.35f, Vector2.zero, Vector2.zero);

            // Hero Graphic Box (Artwork placeholder card)
            var heroCard = CreatePanel(safe, "HeroCard", new Vector2(460, 260), sp.Card, Color.white);
            SetAnchors(heroCard, 0.5f, 0.5f, 0.5f, 0.5f, new Vector2(-230, -100), new Vector2(230, 160));
            var heroLabel = CreateText(heroCard, "HeroLabel", "YARD RESTORATION\nADVENTURE", 24, ColorMuted, TextAlignmentOptions.Center, font, true);
            Stretch(heroLabel.rectTransform);

            // Bottom Action Buttons
            var playBtn = CreateButton(safe, "PlayButton", "PLAY NOW", new Vector2(400, 68), sp.ButtonPrimary, ColorOrange, Color.white, 28, font);
            SetAnchors(playBtn.GetComponent<RectTransform>(), 0.5f, 0f, 0.5f, 0f, new Vector2(-200, 116), new Vector2(200, 184));

            var settingsBtn = CreateButton(safe, "SettingsButton", "SETTINGS", new Vector2(400, 54), sp.ButtonSecondary, Color.white, ColorInk, 20, font);
            SetAnchors(settingsBtn.GetComponent<RectTransform>(), 0.5f, 0f, 0.5f, 0f, new Vector2(-200, 46), new Vector2(200, 100));

            SaveAsPrefab(root, "MainMenu");
        }

        // =========================================================================
        // PREFAB 7: SETTINGS
        // =========================================================================

        private static void BuildSettingsPrefab(TMP_FontAsset font, UISprites sp)
        {
            var root = CreateCanvasRoot("Settings");
            CreateBackdrop(root.transform, sp.Card);

            var safe = CreateSafeArea(root.transform);
            var card = CreatePanel(safe, "SettingsCard", new Vector2(460, 580), sp.Card, ColorCardBg);
            SetCenter(card, 0, 0, 460, 580);

            // Close button
            var closeBtn = CreateButton(card, "CloseButton", "X", new Vector2(44, 44), sp.CloseX, Color.white, ColorInk, 20, font);
            SetAnchors(closeBtn.GetComponent<RectTransform>(), 1f, 1f, 1f, 1f, new Vector2(-58, -58), new Vector2(-14, -14));

            // Header Title
            var title = CreateText(card, "HeaderTitle", "SETTINGS", 28, ColorInk, TextAlignmentOptions.Left, font, true);
            SetAnchors(title.rectTransform, 0f, 1f, 1f, 1f, new Vector2(24, -56), new Vector2(-70, -18));

            // Toggles
            float startY = -90f;
            float rowH = 84f;

            BuildToggleRow(card, "Toggle_Music", "Music", "Background soundtrack", true, startY, font, sp);
            BuildToggleRow(card, "Toggle_SFX", "Sound Effects", "Pickup and delivery audio", true, startY - rowH, font, sp);
            BuildToggleRow(card, "Toggle_Haptics", "Haptic Feedback", "Phone vibration on actions", true, startY - rowH * 2, font, sp);

            // Restore Purchases Button
            var restoreBtn = CreateButton(card, "RestorePurchasesButton", "Restore Purchases", new Vector2(400, 54), sp.ButtonSecondary, Color.white, ColorInk, 19, font);
            SetAnchors(restoreBtn.GetComponent<RectTransform>(), 0.5f, 0f, 0.5f, 0f, new Vector2(-200, 96), new Vector2(200, 150));

            // Footer copyright / version
            var footer = CreateText(card, "FooterText", "Scrap to Skyline · Prototype v0.4.0\nAll rights reserved 2026", 14, ColorMuted, TextAlignmentOptions.Center, font, false);
            SetAnchors(footer.rectTransform, 0f, 0f, 1f, 0f, new Vector2(20, 22), new Vector2(-20, 68));

            SaveAsPrefab(root, "Settings");
        }

        private static void BuildToggleRow(RectTransform parent, string name, string label, string desc, bool isOn, float posY, TMP_FontAsset font, UISprites sp)
        {
            var row = CreatePanel(parent, name, new Vector2(412, 72), sp.Card, new Color(0.97f, 0.98f, 0.99f));
            SetAnchors(row, 0.5f, 1f, 0.5f, 1f, new Vector2(-206, posY - 72), new Vector2(206, posY));

            var labelText = CreateText(row, "Label", label, 20, ColorInk, TextAlignmentOptions.Left, font, true);
            SetAnchors(labelText.rectTransform, 0f, 1f, 0f, 1f, new Vector2(16, -34), new Vector2(280, -8));

            var descText = CreateText(row, "Desc", desc, 14, ColorMuted, TextAlignmentOptions.Left, font, false);
            SetAnchors(descText.rectTransform, 0f, 1f, 0f, 1f, new Vector2(16, -60), new Vector2(280, -36));

            // Toggle Switch (Track & Knob)
            var toggleTrack = CreateImage(row, "ToggleTrack", new Vector2(64, 36), isOn ? sp.ToggleTrackOn : sp.ToggleTrackOff, Color.white);
            SetAnchors(toggleTrack, 1f, 0.5f, 1f, 0.5f, new Vector2(-80, -18), new Vector2(-16, 18));

            var knobPos = isOn ? new Vector2(16, 0) : new Vector2(-16, 0);
            var knob = CreateImage(toggleTrack, "Knob", new Vector2(28, 28), sp.ToggleKnob, Color.white);
            SetCenter(knob, knobPos.x, knobPos.y, 28, 28);
        }

        // =========================================================================
        // UI HIERARCHY & UTILITY HELPERS
        // =========================================================================

        private static GameObject CreateCanvasRoot(string name)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var c = go.GetComponent<Canvas>();
            c.renderMode = RenderMode.ScreenSpaceOverlay;

            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(540f, 960f);
            scaler.matchWidthOrHeight = 0.5f;

            return go;
        }

        private static RectTransform CreateSafeArea(Transform parent)
        {
            var go = new GameObject("SafeArea", typeof(RectTransform));
            var rt = go.GetComponent<RectTransform>();
            rt.SetParent(parent, false);
            // Safe area insets: 44px top for notch/status bar, 34px bottom for home gesture bar
            SetAnchors(rt, 0f, 0f, 1f, 1f, new Vector2(0, 34), new Vector2(0, -44));
            return rt;
        }

        private static RectTransform CreateEmptyRect(Transform parent, string name)
        {
            var go = new GameObject(name, typeof(RectTransform));
            var rt = go.GetComponent<RectTransform>();
            rt.SetParent(parent, false);
            return rt;
        }

        private static void CreateBackdrop(Transform parent, Sprite cardSprite)
        {
            var go = new GameObject("ModalBackdrop", typeof(RectTransform), typeof(Image));
            var rt = go.GetComponent<RectTransform>();
            rt.SetParent(parent, false);
            Stretch(rt);

            var img = go.GetComponent<Image>();
            img.color = ColorBackdrop;
            img.raycastTarget = true;
        }

        private static RectTransform CreatePanel(Transform parent, string name, Vector2 size, Sprite sprite, Color col)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            var rt = go.GetComponent<RectTransform>();
            rt.SetParent(parent, false);
            rt.sizeDelta = size;

            var img = go.GetComponent<Image>();
            img.sprite = sprite;
            img.type = (sprite != null && sprite.border != Vector4.zero) ? Image.Type.Sliced : Image.Type.Simple;
            img.color = col;
            img.raycastTarget = false;
            return rt;
        }

        private static RectTransform CreateImage(Transform parent, string name, Vector2 size, Sprite sprite, Color col)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            var rt = go.GetComponent<RectTransform>();
            rt.SetParent(parent, false);
            rt.sizeDelta = size;

            var img = go.GetComponent<Image>();
            img.sprite = sprite;
            img.type = (sprite != null && sprite.border != Vector4.zero) ? Image.Type.Sliced : Image.Type.Simple;
            img.color = col;
            img.raycastTarget = false;
            return rt;
        }

        private static Button CreateButton(Transform parent, string name, string labelText, Vector2 size,
            Sprite sprite, Color btnColor, Color textColor, int fontSize, TMP_FontAsset font)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            var rt = go.GetComponent<RectTransform>();
            rt.SetParent(parent, false);
            rt.sizeDelta = size;

            var img = go.GetComponent<Image>();
            img.sprite = sprite;
            img.type = (sprite != null && sprite.border != Vector4.zero) ? Image.Type.Sliced : Image.Type.Simple;
            img.color = btnColor;
            img.raycastTarget = true;

            var btn = go.GetComponent<Button>();
            btn.targetGraphic = img;

            // Child Text
            var label = CreateText(rt, "Text", labelText, fontSize, textColor, TextAlignmentOptions.Center, font, true);
            Stretch(label.rectTransform);

            return btn;
        }

        private static TextMeshProUGUI CreateText(Transform parent, string name, string text, int fontSize,
            Color color, TextAlignmentOptions align, TMP_FontAsset font, bool isBold)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
            var rt = go.GetComponent<RectTransform>();
            rt.SetParent(parent, false);

            var tmp = go.GetComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = fontSize;
            tmp.color = color;
            tmp.alignment = align;
            if (font != null)
                tmp.font = font;
            if (isBold)
                tmp.fontStyle = FontStyles.Bold;
            tmp.raycastTarget = false;
            return tmp;
        }

        private static RectTransform CreatePillBadge(Transform parent, string name, string text, Color bgColor, TMP_FontAsset font, UISprites sp)
        {
            var pill = CreatePanel(parent, name, new Vector2(120, 36), sp.Pill, bgColor);
            var t = CreateText(pill, "Text", text, 15, Color.white, TextAlignmentOptions.Center, font, true);
            Stretch(t.rectTransform);
            return pill;
        }

        private static void SetAnchors(RectTransform rt, float minX, float minY, float maxX, float maxY, Vector2 offMin, Vector2 offMax)
        {
            rt.anchorMin = new Vector2(minX, minY);
            rt.anchorMax = new Vector2(maxX, maxY);
            rt.offsetMin = offMin;
            rt.offsetMax = offMax;
        }

        private static void SetCenter(RectTransform rt, float posX, float posY, float width, float height)
        {
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = new Vector2(posX, posY);
            rt.sizeDelta = new Vector2(width, height);
        }

        private static void Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        private static void SaveAsPrefab(GameObject go, string name)
        {
            string path = $"{RootDir}/{name}.prefab";
            PrefabUtility.SaveAsPrefabAsset(go, path);
            UnityEngine.Object.DestroyImmediate(go);
            Debug.Log($"[UIKitBuilder] Saved prefab: {path}");
        }
    }
}
