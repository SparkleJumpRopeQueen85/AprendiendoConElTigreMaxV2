using AppTigreMaxV2.ViewModels;

namespace AppTigreMaxV2.Views
{
    public partial class LoginPage : ContentPage
    {
        public LoginPage(LoginViewModel vm)
        {
            InitializeComponent();
            BindingContext = vm;
        }
    }
}