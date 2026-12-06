namespace CallCenterATS.Helpers
{
    public static class UserSession
    {
        public static int UserID { get; set; }
        public static string FullName { get; set; }
        public static string Role { get; set; }
        public static bool IsAdmin => Role == "Admin";
        public static bool CanManage => Role == "Admin" || Role == "Recruitment Manager";
        public static void Clear() { UserID = 0; FullName = null; Role = null; }
    }
}
