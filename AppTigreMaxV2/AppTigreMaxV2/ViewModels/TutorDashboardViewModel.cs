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
    public partial class TutorDashboardViewModel : BaseViewModel
    {
        [ObservableProperty] private string _userName = string.Empty;
        [ObservableProperty] private ObservableCollection<TutoringModel> _pendingRequests = new();
        [ObservableProperty] private ObservableCollection<TutoringModel> _confirmedTutorings = new();
        [ObservableProperty] private int _completedCount;
        [ObservableProperty] private double _totalHours;
        [ObservableProperty] private int _cancelledCount;
        [ObservableProperty] private bool _hasPendingRequests;

        private readonly DataContext _dataContext;
        private readonly SessionService _sessionService;

        public TutorDashboardViewModel(DataContext dataContext, SessionService sessionService)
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
                .Include(t => t.Student)
                .Include(t => t.Subject)
                .Include(t => t.Place)
                .Where(t => t.TutorId == userId)
                .OrderByDescending(t => t.ScheduledDate)
                .ToListAsync();

            PendingRequests = new(tutorings.Where(t => t.Status == TutoringStatus.Pending));
            ConfirmedTutorings = new(tutorings.Where(t => t.Status == TutoringStatus.Confirmed));
            HasPendingRequests = PendingRequests.Any();

            var last7Days = DateTime.UtcNow.AddDays(-7);
            var recent = tutorings.Where(t => t.Status == TutoringStatus.Completed
                                              && t.FinishedAt >= last7Days).ToList();
            CompletedCount = recent.Count;
            TotalHours = recent.Sum(t =>
                t is { FinishedAt: not null, StartedAt: not null }
                    ? (t.FinishedAt.Value - t.StartedAt.Value).TotalHours : 0);
            CancelledCount = tutorings.Count(t =>
                t.Status == TutoringStatus.Cancelled && t.CreatedAt >= last7Days);
        }

        [RelayCommand]
        public async Task ConfirmTutoringAsync(TutoringModel tutoring)
        {
            var entity = await _dataContext.Tutorings.FindAsync(tutoring.Id);
            if (entity == null) return;
            entity.Status = TutoringStatus.Confirmed;
            _dataContext.Tutorings.Update(entity);
            await _dataContext.SaveChangesAsync();
            await InitializeAsync();
        }

        [RelayCommand]
        public async Task GoToChatAsync(TutoringModel tutoring) =>
            await Shell.Current.GoToAsync(nameof(ChatPage),
                new Dictionary<string, object> { ["TutoringId"] = tutoring.Id });

        [RelayCommand]
        public async Task GoToTutoringsAsync() =>
            await Shell.Current.GoToAsync(nameof(TutoringAdminPage));

        [RelayCommand]
        public async Task GoToProfileAsync() =>
            await Shell.Current.GoToAsync(nameof(ProfilePage));

        [RelayCommand]
        public async Task SwitchToStudentModeAsync()
        {
            _sessionService.SetSession(_sessionService.GetCurrentUserId(), false);
            await Shell.Current.GoToAsync("//StudentDashboardPage");
        }

        [RelayCommand]
        public async Task LogoutAsync()
        {
            _sessionService.ClearSession();
            await Shell.Current.GoToAsync("//LoginPage");
        }
    }
}