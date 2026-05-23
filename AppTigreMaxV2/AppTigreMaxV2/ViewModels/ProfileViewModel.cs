using AppTigreMaxV2.Services;
using AppTigreMaxV2.Views;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using SharedResources.Data;
using static Microsoft.Maui.ApplicationModel.Permissions; 

namespace AppTigreMaxV2.ViewModels
{
    public partial class ProfileViewModel : BaseViewModel
    {
        [ObservableProperty] private string _fullName = string.Empty;
        [ObservableProperty] private string _email = string.Empty;
        [ObservableProperty] private string _phone = string.Empty;
        [ObservableProperty] private string _profilePhotoPath = string.Empty;
        [ObservableProperty] private bool _isTutor;
        [ObservableProperty] private bool _isEditing;
        [ObservableProperty]
        private ImageSource _profileImage =
            ImageSource.FromFile("user_placeholder.png");

        private readonly DataContext _dataContext;
        private readonly SessionService _sessionService;
        private int _userId;

        public ProfileViewModel(DataContext dataContext, SessionService sessionService)
        {
            _dataContext = dataContext;
            _sessionService = sessionService;
        }

        public async Task InitializeAsync()
        {
            _userId = _sessionService.GetCurrentUserId();
            if (_userId <= 0) return;

            var user = await _dataContext.Users.AsNoTracking()
                           .FirstOrDefaultAsync(u => u.Id == _userId);
            if (user == null) return;

            FullName = user.FullName;
            Email = user.Email;
            Phone = user.Phone;
            ProfilePhotoPath = user.ProfilePhotoPath;
            IsTutor = user.IsTutor;

            if (!string.IsNullOrEmpty(ProfilePhotoPath) && File.Exists(ProfilePhotoPath))
                ProfileImage = ImageSource.FromFile(ProfilePhotoPath);
        }

        [RelayCommand]
        public async Task PickPhotoAsync()
        {
            try
            {
                var photo = await MediaPicker.Default.PickPhotoAsync();
                if (photo == null) return;

                var stream = await photo.OpenReadAsync();
                var fileName = $"profile_{_userId}.jpg";
                var localPath = Path.Combine(FileSystem.AppDataDirectory, fileName);

                await using var fileStream = File.OpenWrite(localPath);
                await stream.CopyToAsync(fileStream);

                ProfilePhotoPath = localPath;
                ProfileImage = ImageSource.FromFile(localPath);
            }
            catch
            {
                await Shell.Current.DisplayAlert("Error", "No se pudo seleccionar la foto", "OK");
            }
        }

        [RelayCommand]
        public async Task SaveProfileAsync()
        {
            if (IsBusy) return;
            try
            {
                IsBusy = true;
                var user = await _dataContext.Users.FindAsync(_userId);
                if (user == null) return;

                user.FullName = FullName;
                user.Phone = Phone;
                user.ProfilePhotoPath = ProfilePhotoPath;

                _dataContext.Users.Update(user);
                await _dataContext.SaveChangesAsync();
                IsEditing = false;

                await Shell.Current.DisplayAlert("Éxito", "Perfil actualizado correctamente", "OK");
            }
            catch
            {
                await Shell.Current.DisplayAlert("Error", "No se pudo guardar el perfil", "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        public void ToggleEdit() => IsEditing = !IsEditing;

        [RelayCommand]
        public async Task SwitchModeAsync()
        {
            var currentMode = _sessionService.IsTutorMode();
            _sessionService.SetSession(_userId, !currentMode);
            await Shell.Current.GoToAsync(!currentMode
                ? "//TutorDashboardPage" : "//StudentDashboardPage");
        }

        [RelayCommand]
        public async Task LogoutAsync()
        {
            _sessionService.ClearSession();
            await Shell.Current.GoToAsync("//LoginPage");
        }
    }
}