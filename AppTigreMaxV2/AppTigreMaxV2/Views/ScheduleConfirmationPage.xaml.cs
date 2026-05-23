using AppTigreMaxV2.ViewModels;
namespace AppTigreMaxV2.Views
{
    public partial class ScheduleConfirmationPage : ContentPage
    {
        public ScheduleConfirmationPage(ScheduleConfirmationViewModel vm)
        {
            InitializeComponent();
            BindingContext = vm;
        }
    }
}