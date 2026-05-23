using AppTigreMaxV2.Views;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using SharedResources.Data;
using SharedResources.Models;
using System.Collections.ObjectModel;

namespace AppTigreMaxV2.ViewModels
{
    public partial class ScheduleSearchViewModel : BaseViewModel
    {
        [ObservableProperty] private string _searchQuery = string.Empty;
        [ObservableProperty] private ObservableCollection<DepartmentModel> _departments = new();
        [ObservableProperty] private ObservableCollection<SubjectModel> _subjects = new();
        [ObservableProperty] private DepartmentModel? _selectedDepartment;

        private readonly DataContext _dataContext;

        public ScheduleSearchViewModel(DataContext dataContext)
        {
            _dataContext = dataContext;
        }

        public async Task InitializeAsync()
        {
            Departments = new(await _dataContext.Departments.AsNoTracking().ToListAsync());
        }

        partial void OnSelectedDepartmentChanged(DepartmentModel? value)
        {
            if (value != null) _ = LoadSubjectsAsync(value.Id);
        }

        private async Task LoadSubjectsAsync(int departmentId)
        {
            Subjects = new(await _dataContext.Subjects.AsNoTracking()
                .Where(s => s.DepartmentId == departmentId).ToListAsync());
        }

        [RelayCommand]
        public async Task SelectSubjectAsync(SubjectModel subject) =>
            await Shell.Current.GoToAsync(nameof(TutorListPage),
                new Dictionary<string, object>
                {
                    ["SubjectId"] = subject.Id,
                    ["SearchQuery"] = subject.Name
                });

        [RelayCommand]
        public async Task SearchAsync()
        {
            if (string.IsNullOrWhiteSpace(SearchQuery)) return;
            await Shell.Current.GoToAsync(nameof(TutorListPage),
                new Dictionary<string, object>
                {
                    ["SubjectId"] = 0,
                    ["SearchQuery"] = SearchQuery
                });
        }
    }
}