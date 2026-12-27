using StrikeEleven.Core;

namespace StrikeEleven.UI
{
    public static class VietnameseStrings
    {
        public const string FullVietnameseCharset =
            " !\"#$%&'()*+,-./0123456789:;<=>?@" +
            "ABCDEFGHIJKLMNOPQRSTUVWXYZ[\\]^_`" +
            "abcdefghijklmnopqrstuvwxyz{|}~" +
            "ÀÁÂÃÈÉÊÌÍÒÓÔÕÙÚÝàáâãèéêìíòóôõùúý" +
            "ĂăĐđĨĩŨũƠơƯư" +
            "ẠạẢảẤấẦầẨẩẪẫẬậẮắẰằẲẳẴẵẶặ" +
            "ẸẹẺẻẼẽẾếỀềỂểỄễỆệỈỉỊị" +
            "ỌọỎỏỐốỒồỔổỖỗỘộỚớỜờỞởỠỡỢợ" +
            "ỤụỦủỨứỪừỬửỮữỰựỲỳỴỵỶỷỸỹ" +
            "–—“”•…×";

        public const string GameTitle = "STRIKE ELEVEN ONLINE";
        public const string PlayVsAi = "CHƠI VỚI MÁY (5v5)";
        public const string OpenOnline = "ĐẤU ONLINE 1v1";
        public const string GuideButton = "HƯỚNG DẪN & PHÍM TẮT";
        public const string ControlsArrows = "ĐIỀU KHIỂN: MŨI TÊN";
        public const string ControlsWasd = "ĐIỀU KHIỂN: WASD";
        public const string SoundOn = "ÂM THANH: BẬT";
        public const string SoundOff = "ÂM THANH: TẮT";
        public const string Quit = "THOÁT GAME";

        public const string OnlineTitle = "ĐẤU ONLINE 1v1 (MẠNG LAN / LOCAL)";
        public const string HostButton = "TẠO PHÒNG (CỔNG 7777)";
        public const string JoinButton = "VÀO PHÒNG";
        public const string BackButton = "QUAY LẠI";
        public const string OnlineReady = "Sẵn sàng (Cổng 7777)";
        public const string OnlineHosting = "Đang tạo phòng cổng 7777 — Chờ Người chơi 2...";
        public const string OnlineClientConnected = "Đã kết nối! Bạn điều khiển Đội Đỏ";
        public const string OnlineP2Joined = "Người chơi 2 đã vào phòng! Trận 1v1 bắt đầu";
        public const string OnlineP2Left = "Người chơi 2 đã thoát — Đội Đỏ về AI";
        public const string OnlineMissingTransport = "Thiếu thành phần mạng (NetworkManager / Transport).";
        public const string OnlineHostFailed = "Không thể mở phòng Chủ (Host).";
        public const string OnlineDisconnected = "Đã ngắt kết nối khỏi Chủ phòng.";
        public static string FormatOnlineHosting(ushort port) => $"Đang mở phòng cổng {port} — Chờ Người chơi 2...";
        public static string FormatOnlineConnecting(string ip, ushort port) => $"Đang kết nối tới {ip}:{port}...";
        public static string FormatOnlineConnectFailed(string ip, ushort port) => $"Không thể kết nối tới {ip}:{port}.";

        public const string PauseTitle = "TẠM DỪNG";
        public const string Resume = "TIẾP TỤC";
        public const string Rematch = "ĐÁ LẠI";
        public const string MainMenu = "VỀ MÀN HÌNH CHÍNH";
        public const string SfxVolumeLabel = "ÂM LƯỢNG HIỆU ỨNG";
        public const string CrowdVolumeLabel = "ÂM LƯỢNG KHÁN ĐÀI";

        public const string StaminaLabel = "THỂ LỰC";
        public const string KickOff = "GIAO BÓNG!";
        public const string GoalHome = "VÀO!!! ĐỘI XANH GHI BÀN!";
        public const string GoalAway = "VÀO!!! ĐỘI ĐỎ GHI BÀN!";
        public const string ReplayBadge = "XEM LẠI  [SPACE BỎ QUA]";
        public const string GoldenGoalBanner = "BÀN THẮNG VÀNG! AI GHI TRƯỚC SẼ VÔ ĐỊCH";
        public const string CeremonyBadge = "LỄ TRAO CÚP VÔ ĐỊCH  [SPACE ĐỂ TIẾP TỤC]";
        public const string ChampionHome = "CHÚC MỪNG! ĐỘI XANH ĐOẠT CÚP VÔ ĐỊCH!";
        public const string ChampionAway = "ĐỘI ĐỎ ĐOẠT CÚP VÔ ĐỊCH!";

        public const string SkillNormalShot = "SÚT THƯỜNG [D]";
        public const string SkillPowerDrive = "SÚT MẠNH [FD]";
        public const string SkillFinesse = "CỨA LÒNG [ZD]";
        public const string SkillLowDriven = "SÚT SỆT [DD]";
        public const string SkillLoftThrough = "CHỌC KHE BỔNG";

        public const string CalloutPowerDrive = "ĐẠI BÁC FD!";
        public const string CalloutFinesse = "CỨA LÒNG ZD!";
        public const string CalloutLowDriven = "SÚT SỆT DD!";
        public const string CalloutLoftThrough = "CHỌC KHE BỔNG!";
        public const string CalloutKnockOn = "BỨT TỐC KNOCK-ON!";

        public static string FormatCareer(LocalCareerProfileData p)
        {
            if (p == null) return "Thành tích: 0T - 0H - 0B  |  Cúp: 0  |  Bàn: 0:0";
            return $"Thành tích: {p.Wins}T - {p.Draws}H - {p.Losses}B  |  Cúp: {p.TrophiesWon}  |  Bàn: {p.GoalsFor}:{p.GoalsAgainst}";
        }

        public static string FormatScore(int home, int away) => $"ĐỘI XANH  {home} - {away}  ĐỘI ĐỎ";

        public static string FormatFullTimeResult(int home, int away)
        {
            string headline = home > away ? "CHÚC MỪNG NHÀ VÔ ĐỊCH!"
                : home < away ? "ĐỘI ĐỎ VÔ ĐỊCH"
                : "HÒA TRẬN";
            return $"{headline}\nĐỘI XANH  {home} - {away}  ĐỘI ĐỎ";
        }

        public static string FormatFullTimeStats(int homeShots, int awayShots, int trophies)
            => $"Cú sút: {homeShots} - {awayShots}  |  Tổng Cúp: {trophies}";

        public static string GetContextualHint(bool hasBall, bool inAttackingThird, bool useWasd)
        {
            if (useWasd)
            {
                if (!hasBall) return "Không bóng: [Q] Đổi người  |  [K] Xoạc bóng  |  [J] Áp sát\n[O] Kèm người (Jockey)  |  [ESC] Tạm dừng";
                if (inAttackingThird) return "Dứt điểm: [H+K] Sút mạnh FD  |  [L+K] Cứa lòng ZD\n[K+K] Sút sệt DD  |  [K] Sút thường  |  [I] Chọc khe";
                return "Cầm bóng: [J] Chuyền sệt  |  [I] Chọc khe  |  [U] Tạt bổng\n[Q] Gọi đồng đội chạy chỗ  |  Nhấp đúp [Shift] Đẩy bóng dài";
            }

            if (!hasBall) return "Không bóng: [Q] Đổi người  |  [D] Xoạc bóng  |  [S] Áp sát\n[C] Kèm người (Jockey)  |  [ESC] Tạm dừng";
            if (inAttackingThird) return "Dứt điểm: [F+D] Sút mạnh FD  |  [Z+D] Cứa lòng ZD\n[D+D] Sút sệt DD  |  [D] Sút thường  |  [W] Chọc khe";
            return "Cầm bóng: [S] Chuyền sệt  |  [W] Chọc khe  |  [A] Tạt bổng\n[Q] Gọi đồng đội chạy chỗ  |  Nhấp đúp [E] Đẩy bóng dài";
        }

        public static void GetGuideColumns(bool useWasd, out string col1, out string col2, out string col3)
        {
            if (useWasd)
            {
                col1 = "<b>TẤN CÔNG (CÓ BÓNG)</b>\n" +
                       "• WASD: Di chuyển & rê bóng\n" +
                       "• Shift: Chạy nước rút\n" +
                       "• Nhấp đúp Shift: Đẩy bóng dài (Knock-On)\n" +
                       "• O: Giữ bóng / rê chậm\n" +
                       "• J: Chuyền sệt thông minh\n" +
                       "• I: Chọc khe sệt đón đầu\n" +
                       "• U: Tạt bóng / Chuyền bổng\n" +
                       "• Q: Gọi đồng đội chạy chỗ";
                col2 = "<b>PHÒNG NGỰ (KHÔNG BÓNG)</b>\n" +
                       "• Q: Đổi sang người gần bóng\n" +
                       "• J (Giữ): Tự áp sát bóng\n" +
                       "• O (Giữ): Kèm người (Jockey)\n" +
                       "• K: Xoạc / Tranh cướp bóng\n" +
                       "• ESC: Tạm dừng / Cài đặt\n" +
                       "• Space / Enter: Bỏ qua Replay\n" +
                       "  hoặc bỏ qua Lễ trao cúp";
                col3 = "<b>KỸ NĂNG SÚT & NÂNG CAO</b>\n" +
                       "• K: Sút thường theo hướng\n" +
                       "• <b>H + K (FD)</b>: Sút mạnh uy lực\n" +
                       "  tốc độ cao + Knuckleball\n" +
                       "• <b>L + K (ZD)</b>: Cứa lòng xoáy\n" +
                       "  hiệu ứng Magnus cong vào góc\n" +
                       "• <b>K + K (DD)</b>: Sút sệt căng chìm\n" +
                       "• <b>Q + I</b>: Chọc khe bổng\n" +
                       "• Bấm sẵn nút khi bóng gần chân\n" +
                       "  để đệm bóng 1 chạm tức thì!";
            }
            else
            {
                col1 = "<b>TẤN CÔNG (CÓ BÓNG)</b>\n" +
                       "• Mũi tên: Di chuyển & rê bóng\n" +
                       "• E / Shift: Chạy nước rút\n" +
                       "• Nhấp đúp E: Đẩy bóng dài (Knock-On)\n" +
                       "• C: Giữ bóng / rê chậm\n" +
                       "• S: Chuyền sệt thông minh\n" +
                       "• W: Chọc khe sệt đón đầu\n" +
                       "• A: Tạt bóng / Chuyền bổng\n" +
                       "• Q: Gọi đồng đội chạy chỗ";
                col2 = "<b>PHÒNG NGỰ (KHÔNG BÓNG)</b>\n" +
                       "• Q: Đổi sang người gần bóng\n" +
                       "• S (Giữ): Tự áp sát bóng\n" +
                       "• C (Giữ): Kèm người (Jockey)\n" +
                       "• D: Xoạc / Tranh cướp bóng\n" +
                       "• ESC: Tạm dừng / Cài đặt\n" +
                       "• Space / Enter: Bỏ qua Replay\n" +
                       "  hoặc bỏ qua Lễ trao cúp";
                col3 = "<b>KỸ NĂNG SÚT & NÂNG CAO</b>\n" +
                       "• D: Sút thường theo hướng\n" +
                       "• <b>F + D (FD)</b>: Sút mạnh uy lực\n" +
                       "  tốc độ cao + Knuckleball\n" +
                       "• <b>Z + D (ZD)</b>: Cứa lòng xoáy\n" +
                       "  hiệu ứng Magnus cong vào góc\n" +
                       "• <b>D + D (DD)</b>: Sút sệt căng chìm\n" +
                       "• <b>Q + W</b>: Chọc khe bổng\n" +
                       "• Bấm sẵn nút khi bóng gần chân\n" +
                       "  để đệm bóng 1 chạm tức thì!";
            }
        }
    }
}
