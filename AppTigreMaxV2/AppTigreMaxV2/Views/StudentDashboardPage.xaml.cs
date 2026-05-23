using AppTigreMaxV2.ViewModels;
namespace AppTigreMaxV2.Views
{
    public partial class StudentDashboardPage : ContentPage
    {
        private readonly StudentDashboardViewModel _vm;
        public StudentDashboardPage(StudentDashboardViewModel vm)
        {
            InitializeComponent();
            BindingContext = _vm = vm;
        }
        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await _vm.InitializeAsync();
        }
    }
}