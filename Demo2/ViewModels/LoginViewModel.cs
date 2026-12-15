using System;
using Demo2.Services;

namespace Demo2.ViewModels
{
    public class LoginViewModel : ObservableObject
    {
        private string login;
        private string errorMessage;
        public string Login
        {
            get { return login; }
            set
            {
                login = value;
                OnPropertyChanged();
                if (ContinueCommand != null) ContinueCommand.RaiseCanExecuteChanged();
            }
        }
        public string ErrorMessage { get { return errorMessage; } private set { errorMessage = value; OnPropertyChanged(); } }
        public RelayCommand ContinueCommand { get; private set; }
        public RelayCommand GuestCommand { get; private set; }
        public Action<object> LoggedIn { get; set; }

        public LoginViewModel()
        {
            ContinueCommand = new RelayCommand(Continue, p => !string.IsNullOrWhiteSpace(Login));
            GuestCommand = new RelayCommand(ContinueAsGuest);
        }

        private void Continue(object parameter)
        {
            var user = AppServices.Store.Authenticate(Login);
            if (user == null)
            {
                ErrorMessage = "Пользователь с таким логином не найден.";
                return;
            }
            ErrorMessage = string.Empty;
            AppServices.Session.SignIn(user);
            if (LoggedIn != null) LoggedIn(null);
        }

        private void ContinueAsGuest(object parameter)
        {
            ErrorMessage = string.Empty;
            AppServices.Session.ContinueAsGuest();
            if (LoggedIn != null) LoggedIn(null);
        }
    }
}
