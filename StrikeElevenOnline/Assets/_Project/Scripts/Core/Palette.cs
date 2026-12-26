using UnityEngine;

namespace StrikeEleven.Core
{
    /// <summary>
    /// Art Bible (3 dong) — StrikeEleven Online:
    /// 1. Style: Stylized Broadcast 3D sach se, hinh khoi toi gian sac net, doc ro tu goc may truyen hinh.
    /// 2. Palette: San xanh ngoc bich ke soc dam/nhat, doi Xanh Royal vs Do Crimson, vong active Cyan neon.
    /// 3. Mood: Chieu nang vang am chieu xien tu khan dai, bong do xanh lanh mem tao chieu sau san.
    /// </summary>
    public static class Palette
    {
        public static readonly Color TurfLight = Hex("#2D7A3E");
        public static readonly Color TurfDark = Hex("#246632");
        public static readonly Color SurroundGrass = Hex("#1A4B26");
        public static readonly Color ChalkWhite = Hex("#F4F6F0");

        public static readonly Color HomePrimary = Hex("#1E6BFF");
        public static readonly Color HomeSecondary = Hex("#0D2F7A");
        public static readonly Color HomeGk = Hex("#F5B700");

        public static readonly Color AwayPrimary = Hex("#E83B3B");
        public static readonly Color AwaySecondary = Hex("#6D1515");
        public static readonly Color AwayGk = Hex("#00C2A8");

        public static readonly Color SkinTone = Hex("#E8BE9E");
        public static readonly Color DarkHair = Hex("#1C1F26");
        public static readonly Color VisorGlow = Hex("#FFF4CC");

        public static readonly Color BallWhite = Hex("#F8FAFC");
        public static readonly Color ShadowBlob = new Color(0.04f, 0.08f, 0.05f, 0.45f);
        public static readonly Color ActiveRing = Hex("#29F0FF");
        public static readonly Color RunIndicator = Hex("#FFD447");

        public static readonly Color GoalPost = Hex("#E8EEF2");
        public static readonly Color GoalNet = new Color(0.92f, 0.96f, 0.98f, 0.55f);

        public static readonly Color SunWarm = Hex("#FFF1D6");
        public static readonly Color SkyHorizon = Hex("#8EC5FC");
        public static readonly Color FogCool = Hex("#A9CBE8");

        public static readonly Color HudPanel = new Color(0.06f, 0.09f, 0.14f, 0.86f);
        public static readonly Color HudBorder = Hex("#2B3B54");
        public static readonly Color HudText = Hex("#F4F7FB");
        public static readonly Color PowerLow = Hex("#22C55E");
        public static readonly Color PowerMid = Hex("#F59E0B");
        public static readonly Color PowerHigh = Hex("#EF4444");
        public static readonly Color AccentGold = Hex("#FFC83D");

        private static Color Hex(string hex)
        {
            return ColorUtility.TryParseHtmlString(hex, out Color color) ? color : Color.magenta;
        }
    }
}
