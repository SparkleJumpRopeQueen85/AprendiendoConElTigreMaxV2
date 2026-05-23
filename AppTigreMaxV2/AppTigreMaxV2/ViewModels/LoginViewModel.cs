using AppTigreMaxV2.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Text.RegularExpressions;

namespace AppTigreMaxV2.ViewModels
{
    public partial class LoginViewModel : BaseViewModel
    {
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsFormValid))]
        private string _email = string.Empty;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsFormValid))]
        private string _password = string.Empty;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsFormValid))]
        private bool _isEmailValid = true;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsFormValid))]
        private bool _isPasswordValid = true;

        [ObservableProperty]
        private string _errorMessage = string.Empty;

        public bool IsFormValid => IsEmailValid && IsPasswordValid &&
            !string.IsNullOrEmpty(Email) && !string.IsNullOrEmpty(Password);

        private readonly AuthService _authService;
        private readonly SessionService _sessionService;

        public LoginViewModel(AuthService authService, SessionService sessionService)
        {
            _authService = authService;
            _sessionService = sessionService;
        }

        partial void OnEmailChanged(string value)
        {
            if (!string.IsNullOrWhiteSpace(value))
                IsEmailValid = Regex.IsMatch(value, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
            else
                IsEmailValid = true;
        }

        partial void OnPasswordChanged(string value)
        {
            if (!string.IsNullOrWhiteSpace(value))
                IsPasswordValid = value.Length >= 8;
            else
                IsPasswordValid = true;
        }

        [RelayCommand]
        public async Task LoginAsync()
        {
            if (IsBusy) return;

            IsEmailValid = !string.IsNullOrWhiteSpace(Email) &&
                           Regex.IsMatch(Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
            IsPasswordValid = !string.IsNullOrWhiteSpace(Password) && Password.Length >= 8;

            if (!IsFormValid) return;

            try
            {
                IsBusy = true;
                ErrorMessage = string.Empty;

                var user = await _authService.LoginAsync(Email, Password);
                if (user == null)
                {
                    ErrorMessage = "Correo o contraseña incorrectos";
                    return;
                }

                _sessionService.SetSession(user.Id, user.IsTutor);
                await Shell.Current.GoToAsync(user.IsTutor
                    ? "//TutorDashboardPage" : "//StudentDashboardPage");
            }
            catch
            {
                ErrorMessage = "Error al iniciar sesión. Intente de nuevo.";
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        public async Task GoToRegisterAsync() =>
            await Shell.Current.GoToAsync("//RegisterPage");
    }
}