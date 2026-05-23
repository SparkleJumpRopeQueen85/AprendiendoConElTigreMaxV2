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
    public partial class TutoringAdminViewModel : BaseViewModel
    {
        [ObservableProperty] private ObservableCollection<TutoringModel> _confirmedTutorings = new();
        [ObservableProperty] private ObservableCollection<TutoringModel> _inProgressTutorings = new();
        [ObservableProperty] private bool _isTutorMode;

        private readonly DataContext _dataContext;
        private readonly SessionService _sessionService;

        public TutoringAdminViewModel(DataContext dataContext, SessionService sessionService)
        {
            _dataContext = dataContext;
            _sessionService = sessionService;
        }

        public async Task InitializeAsync()
        {
            var userId = _sessionService.GetCurrentUserId();
            IsTutorMode = _sessionService.IsTutorMode();

            var query = IsTutorMode
                ? _dataContext.Tutorings.Where(t => t.TutorId == userId)
                : _dataContext.Tutorings.Where(t => t.StudentId == userId);

            var tutorings = await query
                .AsNoTracking()
                .Include(t => t.Student)
                .Include(t => t.Tutor)
                .Include(t => t.Subject)
                .Include(t => t.Place)
                .OrderByDescending(t => t.ScheduledDate)
                .ToListAsync();

            ConfirmedTutorings = new(tutorings.Where(t => t.Status == TutoringStatus.Confirmed));
            InProgressTutorings = new(tutorings.Where(t => t.Status == TutoringStatus.InProgress));
        }

        [RelayCommand]
        public async Task StartTutoringAsync(TutoringModel tutoring)
        {
            bool confirm = await Shell.Current.DisplayAlert(
                "Iniciar Asesoría",
                "¿Estás seguro que deseas iniciar la asesoría?",
                "Sí, deseo iniciar la asesoría", "En otro momento");
            if (!confirm) return;

            var entity = await _dataContext.Tutorings.FindAsync(tutoring.Id);
            if (entity == null) return;
            entity.Status = TutoringStatus.InProgress;
            entity.StartedAt = DateTime.UtcNow;
            _dataContext.Tutorings.Update(entity);
            await _dataContext.SaveChangesAsync();
            await InitializeAsync();
        }

        [RelayCommand]
        public async Task FinalizeTutoringAsync(TutoringModel tutoring)
        {
            bool confirm = await Shell.Current.DisplayAlert(
                "Finalizar Asesoría",
                "¿Estás seguro que deseas finalizar la asesoría?",
                "Sí, deseo finalizar la asesoría", "En otro momento");
            if (!confirm) return;

            var entity = await _dataContext.Tutorings.FindAsync(tutoring.Id);
            if (entity == null) return;
            entity.Status = TutoringStatus.Completed;
            entity.FinishedAt = DateTime.UtcNow;
            _dataContext.Tutorings.Update(entity);
            await _dataContext.SaveChangesAsync();

            await Shell.Current.GoToAsync(nameof(FeedbackPage),
                new Dictionary<string, object> { ["TutoringId"] = tutoring.Id });
            await InitializeAsync();
        }

        [RelayCommand]
        public async Task CancelTutoringAsync(TutoringModel tutoring)
        {
            bool confirm = await Shell.Current.DisplayAlert(
                "Cancelar Asesoría",
                "¿Estás seguro que deseas cancelar la asesoría?",
                "Sí, cancelar", "No");
            if (!confirm) return;

            var entity = await _dataContext.Tutorings.FindAsync(tutoring.Id);
            if (entity == null) return;
            entity.Status = TutoringStatus.Cancelled;
            _dataContext.Tutorings.Update(entity);
            await _dataContext.SaveChangesAsync();
            await InitializeAsync();
        }

        [RelayCommand]
        public async Task GoToChatAsync(TutoringModel tutoring) =>
            await Shell.Current.GoToAsync(nameof(ChatPage),
                new Dictionary<string, object> { ["TutoringId"] = tutoring.Id });
    }
}