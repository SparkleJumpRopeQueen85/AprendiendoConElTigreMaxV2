using AppTigreMaxV2.Views;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using SharedResources.Data;
using SharedResources.Models;
using System.Collections.ObjectModel;

namespace AppTigreMaxV2.ViewModels
{
    public class TutorDisplayModel
    {
        public UserModel Tutor { get; set; } = new();
        public ObservableCollection<SubjectModel> Subjects { get; set; } = new();
        public double AverageRating { get; set; }
        public int ReviewCount { get; set; }
    }

    [QueryProperty(nameof(SubjectId), "SubjectId")]
    [QueryProperty(nameof(SearchQuery), "SearchQuery")]
    public partial class TutorListViewModel : BaseViewModel
    {
        [ObservableProperty] private int _subjectId;
        [ObservableProperty] private string _searchQuery = string.Empty;
        [ObservableProperty] private ObservableCollection<TutorDisplayModel> _tutors = new();
        [ObservableProperty] private string _subjectName = string.Empty;
        [ObservableProperty] private int _totalCount;
        [ObservableProperty] private bool _filterMonday;
        [ObservableProperty] private bool _filterTuesday;
        [ObservableProperty] private bool _filterWednesday;
        [ObservableProperty] private bool _filterThursday;
        [ObservableProperty] private bool _filterFriday;
        [ObservableProperty] private bool _filterSaturday;
        [ObservableProperty] private bool _filterSunday;

        private readonly DataContext _dataContext;

        public TutorListViewModel(DataContext dataContext)
        {
            _dataContext = dataContext;
        }

        partial void OnSubjectIdChanged(int value) => _ = LoadTutorsAsync();
        partial void OnSearchQueryChanged(string value)
        {
            if (!string.IsNullOrEmpty(value)) _ = LoadTutorsAsync();
        }

        private async Task LoadTutorsAsync()
        {
            if (IsBusy) return;
            try
            {
                IsBusy = true;
                var subject = await _dataContext.Subjects.AsNoTracking()
                    .FirstOrDefaultAsync(s => s.Id == SubjectId);
                SubjectName = subject?.Name ?? SearchQuery;

                var tutorSubjectQuery = _dataContext.TutorSubjects
                    .AsNoTracking()
                    .Include(ts => ts.User)
                    .Include(ts => ts.Subject);

                var filtered = SubjectId > 0
                    ? tutorSubjectQuery.Where(ts => ts.SubjectId == SubjectId)
                    : tutorSubjectQuery.Where(ts =>
                        ts.Subject.Name.Contains(SearchQuery) ||
                        ts.User.FullName.Contains(SearchQuery));

                var tutorSubjects = await filtered.ToListAsync();
                var tutorIds = tutorSubjects.Select(ts => ts.UserId).Distinct().ToList();
                TotalCount = tutorIds.Count;

                var displayList = new List<TutorDisplayModel>();
                foreach (var tutorId in tutorIds)
                {
                    var tutor = tutorSubjects.First(ts => ts.UserId == tutorId).User;
                    var subjects = await _dataContext.TutorSubjects
                        .AsNoTracking().Include(ts => ts.Subject)
                        .Where(ts => ts.UserId == tutorId)
                        .Select(ts => ts.Subject).ToListAsync();

                    var feedbacks = await _dataContext.Feedbacks
                        .AsNoTracking().Include(f => f.Tutoring)
                        .Where(f => f.Tutoring.TutorId == tutorId).ToListAsync();

                    displayList.Add(new TutorDisplayModel
                    {
                        Tutor = tutor,
                        Subjects = new(subjects),
                        AverageRating = feedbacks.Count > 0 ? feedbacks.Average(f => f.Rating) : 0,
                        ReviewCount = feedbacks.Count
                    });
                }
                Tutors = new(displayList);
            }
            finally { IsBusy = false; }
        }

        [RelayCommand]
        public async Task SelectTutorAsync(TutorDisplayModel model) =>
            await Shell.Current.GoToAsync(nameof(ScheduleDetailPage),
                new Dictionary<string, object>
                {
                    ["TutorId"] = model.Tutor.Id,
                    ["SubjectId"] = SubjectId
                });

        [RelayCommand]
        public async Task GoBackAsync() => await Shell.Current.GoToAsync("..");
    }
}