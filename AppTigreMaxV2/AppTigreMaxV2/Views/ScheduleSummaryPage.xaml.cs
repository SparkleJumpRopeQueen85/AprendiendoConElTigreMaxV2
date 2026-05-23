using AppTigreMaxV2.ViewModels;
namespace AppTigreMaxV2.Views
{
    public partial class ScheduleSummaryPage : ContentPage
    {
        public ScheduleSummaryPage(ScheduleSummaryViewModel vm)
        {
            InitializeComponent();
            BindingContext = vm;
        }
    }
}