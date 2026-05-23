using AppTigreMaxV2.Services;
using AppTigreMaxV2.Views;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using SharedResources.Data;
using SharedResources.Models;
using System.Globalization;
using System.Numerics;

namespace AppTigreMaxV2.ViewModels
{
    [QueryProperty(nameof(TutorId), "TutorId")]
    [QueryProperty(nameof(SubjectId), "SubjectId")]
    [QueryProperty(nameof(SelectedDate), "SelectedDate")]
    [QueryProperty(nameof(StartTime), "StartTime")]
    [QueryProperty(nameof(EndTime), "EndTime")]
    [QueryProperty(nameof(PlaceId), "PlaceId")]
    public partial class ScheduleSummaryViewModel : BaseViewModel
    {
        [ObservableProperty] private int _tutorId;
        [ObservableProperty] private int _subjectId;
        [ObservableProperty] private DateTime _selectedDate;
        [ObservableProperty] private TimeSpan _startTime;
        [ObservableProperty] private TimeSpan _endTime;
        [ObservableProperty] private int _placeId;
        [ObservableProperty] private UserModel? _tutor;
        [ObservableProperty] private SubjectModel? _subject;
        [ObservableProperty] private PlaceModel? _place;
        [ObservableProperty] private string _formattedDate = string.Empty;
        [ObservableProperty] private string _formattedTime = string.Empty;

        private readonly DataContext _dataContext;
        private readonly SessionService _sessionService;

        public ScheduleSummaryViewModel(DataContext dataContext, SessionService sessionService)
        {
            _dataContext = dataContext;
            _sessionService = sessionService;
        }

        partial void OnTutorIdChanged(int value)
        {
            if (value > 0) _ = LoadDataAsync();
        }

        private async Task LoadDataAsync()
        {
            Tutor = await _dataContext.Users.AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == TutorId);
            Subject = await _dataContext.Subjects.AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == SubjectId);
            Place = await _dataContext.Places.AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == PlaceId);

            var culture = new CultureInfo("es-MX");
            FormattedDate = SelectedDate.ToString("dddd, d 'de' MMMM 'de' yyyy", culture);
            FormattedTime =
                $"{DateTime.Today.Add(StartTime).ToString("h:mm tt", culture)} - " +
                $"{DateTime.Today.Add(EndTime).ToString("h:mm tt", culture)}";
        }

        [RelayCommand]
        public async Task SendRequestAsync()
        {
            if (IsBusy) return;
            try
            {
                IsBusy = true;
                var studentId = _sessionService.GetCurrentUserId();
                var tutoring = new TutoringModel
                {
                    StudentId = studentId,
                    TutorId = TutorId,
                    SubjectId = SubjectId,
                    PlaceId = PlaceId,
                    ScheduledDate = SelectedDate,
                    StartTime = StartTime,
                    EndTime = EndTime,
                    Status = TutoringStatus.Pending,
                    CreatedAt = DateTime.UtcNow
                };
                await _dataContext.Tutorings.AddAsync(tutoring);
                await _dataContext.SaveChangesAsync();

                await Shell.Current.GoToAsync(nameof(ScheduleConfirmationPage),
                    new Dictionary<string, object> { ["TutoringId"] = tutoring.Id });
            }
            finally { IsBusy = false; }
        }

        [RelayCommand]
        public async Task GoBackAsync() => await Shell.Current.GoToAsync("..");
    }
}