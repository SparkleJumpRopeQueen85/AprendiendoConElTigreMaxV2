using AppTigreMaxV2.ViewModels;
namespace AppTigreMaxV2.Views
{
    public partial class TutorDashboardPage : ContentPage
    {
        private readonly TutorDashboardViewModel _vm;
        public TutorDashboardPage(TutorDashboardViewModel vm)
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