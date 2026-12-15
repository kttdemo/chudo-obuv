using Demo2.Models;

namespace Demo2.Services
{
    public class SessionService
    {
        public User CurrentUser { get; private set; }
        public Role CurrentRole { get { return CurrentUser == null ? Role.Guest : CurrentUser.Role; } }
        public bool IsGuest { get { return CurrentRole == Role.Guest; } }
        public bool CanManageOrders { get { return CurrentRole == Role.Manager || CurrentRole == Role.Administrator; } }
        public bool CanEditAnyOrder { get { return CurrentRole == Role.Administrator; } }

        public void SignIn(User user)
        {
            CurrentUser = user;
        }

        public void ContinueAsGuest()
        {
            CurrentUser = new User { Login = "guest", FirstName = "Гость", Role = Role.Guest };
        }
    }
}
