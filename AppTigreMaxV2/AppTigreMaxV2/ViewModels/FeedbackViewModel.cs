using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using SharedResources.Data;
using SharedResources.Models;
using System.Xml.Linq;

namespace AppTigreMaxV2.ViewModels
{
    [QueryProperty(nameof(TutoringId), "TutoringId")]
    public partial class FeedbackViewModel : BaseViewModel
    {
        [ObservableProperty] private int _tutoringId;
        [ObservableProperty] private int _rating = 5;
        [ObservableProperty] private string _comments = string.Empty;
        [ObservableProperty] private UserModel? _tutor;
        [ObservableProperty] private SubjectModel? _subject;
        [ObservableProperty] private string _duration = string.Empty;

        private readonly DataContext _dataContext;

        public FeedbackViewModel(DataContext dataContext)
        {
            _dataContext = dataContext;
        }

        partial void OnTutoringIdChanged(int value)
        {
            if (value > 0) _ = LoadDataAsync(value);
        }

        private async Task LoadDataAsync(int id)
        {
            var tutoring = await _dataContext.Tutorings.AsNoTracking()
                .Include(t => t.Tutor).Include(t => t.Subject)
                .FirstOrDefaultAsync(t => t.Id == id);
            if (tutoring == null) return;
            Tutor = tutoring.Tutor;
            Subject = tutoring.Subject;
            if (tutoring is { StartedAt: not null, FinishedAt: not null })
            {
                var d = tutoring.FinishedAt.Value - tutoring.StartedAt.Value;
                Duration = d.TotalHours >= 1
                    ? $"{(int)d.TotalHours} horas {d.Minutes} min"
                    : $"{d.Minutes} minutos";
            }
        }

        [RelayCommand]
        public void SetRating(int stars) => Rating = stars;

        [RelayCommand]
        public async Task SubmitFeedbackAsync()
        {
            if (IsBusy) return;
            try
            {
                IsBusy = true;
                await _dataContext.Feedbacks.AddAsync(new FeedbackModel
                {
                    TutoringId = TutoringId,
                    Rating = Rating,
                    Comments = Comments,
                    CreatedAt = DateTime.UtcNow
                });
                await _dataContext.SaveChangesAsync();
                await Shell.Current.GoToAsync("//StudentDashboardPage");
            }
            finally { IsBusy = false; }
        }
    }
}