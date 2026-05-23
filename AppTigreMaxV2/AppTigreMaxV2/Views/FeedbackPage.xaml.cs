using AppTigreMaxV2.ViewModels;
namespace AppTigreMaxV2.Views
{
    public partial class FeedbackPage : ContentPage
    {
        public FeedbackPage(FeedbackViewModel vm)
        {
            InitializeComponent();
            BindingContext = vm;
        }
    }
}