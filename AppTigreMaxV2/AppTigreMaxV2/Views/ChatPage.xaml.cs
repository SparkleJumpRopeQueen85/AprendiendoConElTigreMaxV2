using AppTigreMaxV2.ViewModels;
namespace AppTigreMaxV2.Views
{
    public partial class ChatPage : ContentPage
    {
        private readonly ChatViewModel _vm;
        public ChatPage(ChatViewModel vm)
        {
            InitializeComponent();
            BindingContext = _vm = vm;
        }
        protected override async void OnAppearing()
        {
            base.OnAppearing();
            if (_vm.TutoringId > 0)
                await _vm.InitializeAsync(_vm.TutoringId);
        }
    }
}