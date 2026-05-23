using AppTigreMaxV2.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Text.RegularExpressions;

namespace AppTigreMaxV2.ViewModels
{
    public partial class RegisterViewModel : BaseViewModel
    {
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsFormValid))]
        private string _fullName = string.Empty;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsFormValid))]
        private string _email = string.Empty;

        [ObservableProperty]
        private string _phone = string.Empty;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsFormValid))]
        private string _password = string.Empty;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsFormValid))]
        private string _confirmPassword = string.Empty;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsFormValid))]
        private bool _isFullNameValid = true;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsFormValid))]
        private bool _isEmailValid = true;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsFormValid))]
        private bool _isPasswordValid = true;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsFormValid))]
        private bool _isConfirmPasswordValid = true;

        [ObservableProperty]
        private string _errorMessage = string.Empty;

        public bool IsFormValid =>
            IsFullNameValid && IsEmailValid && IsPasswordValid && IsConfirmPasswordValid &&
            !string.IsNullOrEmpty(FullName) && !string.IsNullOrEmpty(Email) &&
            !string.IsNullOrEmpty(Password) && !string.IsNullOrEmpty(ConfirmPassword);

        private readonly AuthService _authService;

        public RegisterViewModel(AuthService authService)
        {
            _authService = authService;
        }

        partial void OnFullNameChanged(string value)
        {
            if (!string.IsNullOrWhiteSpace(value))
                IsFullNameValid = value.Trim().Length >= 2;
            else
                IsFullNameValid = true;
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

            if (!string.IsNullOrWhiteSpace(ConfirmPassword))
                IsConfirmPasswordValid = ConfirmPassword == value;
        }

        partial void OnConfirmPasswordChanged(string value)
        {
            if (!string.IsNullOrWhiteSpace(value))
                IsConfirmPasswordValid = value == Password;
            else
                IsConfirmPasswordValid = true;
        }

        [RelayCommand]
        public async Task RegisterAsync()
        {
            if (IsBusy) return;

            IsFullNameValid = !string.IsNullOrWhiteSpace(FullName) && FullName.Trim().Length >= 2;
            IsEmailValid = !string.IsNullOrWhiteSpace(Email) &&
                           Regex.IsMatch(Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
            IsPasswordValid = !string.IsNullOrWhiteSpace(Password) && Password.Length >= 8;
            IsConfirmPasswordValid = !string.IsNullOrWhiteSpace(ConfirmPassword) &&
                                     ConfirmPassword == Password;

            if (!IsFormValid) return;

            try
            {
                IsBusy = true;
                ErrorMessage = string.Empty;

                var (user, error) = await _authService.RegisterAsync(FullName, Email, Phone, Password);
                if (user == null)
                {
                    ErrorMessage = error;
                    return;
                }

                await Shell.Current.DisplayAlert( "¡Registro exitoso!", "Tu cuenta ha sido creada. Ahora puedes iniciar sesión.", "Aceptar");

                await Shell.Current.GoToAsync("//LoginPage");
            }
            catch
            {
                ErrorMessage = "Error al crear la cuenta. Intente de nuevo.";
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        public async Task GoToLoginAsync() =>
            await Shell.Current.GoToAsync("//LoginPage");
    }
}