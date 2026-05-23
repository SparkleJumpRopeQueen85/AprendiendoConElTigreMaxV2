using AppTigreMaxV2.ViewModels;
namespace AppTigreMaxV2.Views
{
    public partial class TutorListPage : ContentPage
    {
        public TutorListPage(TutorListViewModel vm)
        {
            InitializeComponent();
            BindingContext = vm;
        }
    }
}