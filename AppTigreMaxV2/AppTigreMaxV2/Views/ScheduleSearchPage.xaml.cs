using AppTigreMaxV2.ViewModels;
namespace AppTigreMaxV2.Views
{
    public partial class ScheduleSearchPage : ContentPage
    {
        private readonly ScheduleSearchViewModel _vm;
        public ScheduleSearchPage(ScheduleSearchViewModel vm)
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