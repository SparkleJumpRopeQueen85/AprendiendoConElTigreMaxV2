using AppTigreMaxV2.ViewModels;
namespace AppTigreMaxV2.Views
{
    public partial class TutoringAdminPage : ContentPage
    {
        private readonly TutoringAdminViewModel _vm;
        public TutoringAdminPage(TutoringAdminViewModel vm)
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