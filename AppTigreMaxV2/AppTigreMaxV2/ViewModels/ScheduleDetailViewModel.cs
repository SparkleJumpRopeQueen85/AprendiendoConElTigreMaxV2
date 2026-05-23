using AppTigreMaxV2.Views;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using SharedResources.Data;
using SharedResources.Models;
using System.Collections.ObjectModel;
using System.Numerics;

namespace AppTigreMaxV2.ViewModels
{
    public class TimeSlot
    {
        public TimeSpan Start { get; set; }
        public TimeSpan End { get; set; }
        public string Label { get; set; } = string.Empty;
    }

    [QueryProperty(nameof(TutorId), "TutorId")]
    [QueryProperty(nameof(SubjectId), "SubjectId")]
    public partial class ScheduleDetailViewModel : BaseViewModel
    {
        [ObservableProperty] private int _tutorId;
        [ObservableProperty] private int _subjectId;
        [ObservableProperty] private UserModel? _tutor;
        [ObservableProperty] private ObservableCollection<SubjectModel> _tutorSubjects = new();
        [ObservableProperty] private SubjectModel? _selectedSubject;
        [ObservableProperty] private DateTime _selectedDate = DateTime.Today;
        [ObservableProperty] private DateTime _minDate = DateTime.Today;
        [ObservableProperty] private ObservableCollection<TimeSlot> _timeSlots = new();
        [ObservableProperty] private TimeSlot? _selectedTimeSlot;
        [ObservableProperty] private ObservableCollection<PlaceModel> _places = new();
        [ObservableProperty] private PlaceModel? _selectedPlace;

        private readonly DataContext _dataContext;

        public ScheduleDetailViewModel(DataContext dataContext)
        {
            _dataContext = dataContext;
        }

        partial void OnTutorIdChanged(int value)
        {
            if (value > 0) _ = LoadDataAsync();
        }

        private async Task LoadDataAsync()
        {
            Tutor = await _dataContext.Users.AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == TutorId);

            TutorSubjects = new(await _dataContext.TutorSubjects
                .AsNoTracking().Include(ts => ts.Subject)
                .Where(ts => ts.UserId == TutorId)
                .Select(ts => ts.Subject).ToListAsync());

            SelectedSubject = TutorSubjects.FirstOrDefault(s => s.Id == SubjectId)
                              ?? TutorSubjects.FirstOrDefault();

            Places = new(await _dataContext.Places.AsNoTracking().ToListAsync());
            SelectedPlace = Places.FirstOrDefault();

            TimeSlots = new ObservableCollection<TimeSlot>
            {
                new() { Start = new(8,0,0), End = new(10,0,0), Label = "8:00 AM - 10:00 AM" },
                new() { Start = new(10,0,0), End = new(12,0,0), Label = "10:00 AM - 12:00 PM" },
                new() { Start = new(13,0,0), End = new(15,0,0), Label = "1:00 PM - 3:00 PM" },
                new() { Start = new(15,0,0), End = new(17,0,0), Label = "3:00 PM - 5:00 PM" },
                new() { Start = new(17,0,0), End = new(19,0,0), Label = "5:00 PM - 7:00 PM" },
            };
            SelectedTimeSlot = TimeSlots[2];
        }

        [RelayCommand]
        public async Task ContinueAsync()
        {
            if (SelectedSubject == null || SelectedTimeSlot == null || SelectedPlace == null)
            {
                await Shell.Current.DisplayAlert("Error",
                    "Por favor selecciona materia, horario y lugar", "OK");
                return;
            }
            await Shell.Current.GoToAsync(nameof(ScheduleSummaryPage),
                new Dictionary<string, object>
                {
                    ["TutorId"] = TutorId,
                    ["SubjectId"] = SelectedSubject.Id,
                    ["SelectedDate"] = SelectedDate,
                    ["StartTime"] = SelectedTimeSlot.Start,
                    ["EndTime"] = SelectedTimeSlot.End,
                    ["PlaceId"] = SelectedPlace.Id
                });
        }

        [RelayCommand]
        public async Task GoBackAsync() => await Shell.Current.GoToAsync("..");
    }
}