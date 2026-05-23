using AppTigreMaxV2.Views;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using SharedResources.Data;
using SharedResources.Models;

namespace AppTigreMaxV2.ViewModels
{
    [QueryProperty(nameof(TutoringId), "TutoringId")]
    public partial class ScheduleConfirmationViewModel : BaseViewModel
    {
        [ObservableProperty] private int _tutoringId;
        [ObservableProperty] private TutoringModel? _tutoring;
        [ObservableProperty] private string _formattedDate = string.Empty;
        [ObservableProperty] private string _formattedTime = string.Empty;

        private readonly DataContext _dataContext;

        public ScheduleConfirmationViewModel(DataContext dataContext)
        {
            _dataContext = dataContext;
        }

        partial void OnTutoringIdChanged(int value)
        {
            if (value > 0) _ = LoadAsync(value);
        }

        private async Task LoadAsync(int id)
        {
            Tutoring = await _dataContext.Tutorings
                .AsNoTracking()
                .Include(t => t.Tutor)
                .Include(t => t.Subject)
                .Include(t => t.Place)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (Tutoring == null) return;

            var culture = new System.Globalization.CultureInfo("es-MX");
            FormattedDate = Tutoring.ScheduledDate.ToString(
                "dddd, d 'de' MMMM 'de' yyyy", culture);
            FormattedTime =
                $"{DateTime.Today.Add(Tutoring.StartTime).ToString("h:mm tt", culture)} - " +
                $"{DateTime.Today.Add(Tutoring.EndTime).ToString("h:mm tt", culture)}";
        }

        [RelayCommand]
        public async Task GoToChatAsync()
        {
            if (Tutoring == null) return;
            await Shell.Current.GoToAsync(nameof(ChatPage),
                new Dictionary<string, object> { ["TutoringId"] = Tutoring.Id });
        }

        [RelayCommand]
        public async Task GoToTutoringsAsync() =>
            await Shell.Current.GoToAsync(nameof(TutoringAdminPage));
    }
}