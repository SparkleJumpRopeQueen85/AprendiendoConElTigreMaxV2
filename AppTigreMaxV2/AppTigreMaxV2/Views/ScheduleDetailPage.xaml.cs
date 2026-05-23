using AppTigreMaxV2.ViewModels;
namespace AppTigreMaxV2.Views
{
    public partial class ScheduleDetailPage : ContentPage
    {
        public ScheduleDetailPage(ScheduleDetailViewModel vm)
        {
            InitializeComponent();
            BindingContext = vm;
        }
    }
}