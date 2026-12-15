namespace Demo2.Services
{
    public static class AppServices
    {
        public static IShoeStoreService Store { get; } = new DatabaseShoeStoreService();
        public static SessionService Session { get; } = new SessionService();
    }
}
