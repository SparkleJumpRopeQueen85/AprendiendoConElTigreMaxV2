using AppTigreMaxV2.Services;
using AppTigreMaxV2.Views;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using SharedResources.Data;
using SharedResources.Models;
using System.Collections.ObjectModel;

namespace AppTigreMaxV2.ViewModels
{
    public partial class StudentDashboardViewModel : BaseViewModel
    {
        [ObservableProperty] private string _userName = string.Empty;
        [ObservableProperty] private ObservableCollection<TutoringModel> _confirmedTutorings = new();
        [ObservableProperty] private ObservableCollection<TutoringModel> _pendingTutorings = new();
        [ObservableProperty] private ObservableCollection<TutoringModel> _inProgressTutorings = new();
        [ObservableProperty] private bool _hasConfirmed;
        [ObservableProperty] private bool _hasPending;
        [ObservableProperty] private bool _hasInProgress;

        private readonly DataContext _dataContext;
        private readonly SessionService _sessionService;

        public StudentDashboardViewModel(DataContext dataContext, SessionService sessionService)
        {
            _dataContext = dataContext;
            _sessionService = sessionService;
        }

        public async Task InitializeAsync()
        {
            var userId = _sessionService.GetCurrentUserId();
            var user = await _dataContext.Users.AsNoTracking()
                           .FirstOrDefaultAsync(u => u.Id == userId);
            if (user != null) UserName = user.FullName;

            var tutorings = await _dataContext.Tutorings
                .AsNoTracking()
                .Include(t => t.Tutor)
                .Include(t => t.Subject)
                .Include(t => t.Place)
                .Where(t => t.StudentId == userId)
                .OrderByDescending(t => t.ScheduledDate)
                .ToListAsync();

            ConfirmedTutorings = new(tutorings.Where(t => t.Status == TutoringStatus.Confirmed));
            PendingTutorings = new(tutorings.Where(t => t.Status == TutoringStatus.Pending));
            InProgressTutorings = new(tutorings.Where(t => t.Status == TutoringStatus.InProgress));
            HasConfirmed = ConfirmedTutorings.Any();
            HasPending = PendingTutorings.Any();
            HasInProgress = InProgressTutorings.Any();
        }

        [RelayCommand]
        public async Task GoToScheduleAsync() =>
            await Shell.Current.GoToAsync(nameof(ScheduleSearchPage));

        [RelayCommand]
        public async Task GoToProfileAsync() =>
            await Shell.Current.GoToAsync(nameof(ProfilePage));

        [RelayCommand]
        public async Task GoToTutoringsAsync() =>
            await Shell.Current.GoToAsync(nameof(TutoringAdminPage));

        [RelayCommand]
        public async Task SwitchToTutorModeAsync()
        {
            _sessionService.SetSession(_sessionService.GetCurrentUserId(), true);
            await Shell.Current.GoToAsync("//TutorDashboardPage");
        }

        [RelayCommand]
        public async Task LogoutAsync()
        {
            _sessionService.ClearSession();
            await Shell.Current.GoToAsync("//LoginPage");
        }
    }
}