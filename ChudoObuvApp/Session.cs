namespace ChudoObuvApp
{
    public static class Session
    {
        public static int UserId { get; set; } = 0; // 0 = Не авторизован
        public static string FullName { get; set; } = "";
        public static int RoleId { get; set; } = 0;
        // Роли: 1 - Админ, 2 - Менеджер, 3 - Авторизованный пользователь
    }
}