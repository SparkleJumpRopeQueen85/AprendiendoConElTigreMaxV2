using AppTigreMaxV2.Services;
using AppTigreMaxV2.Views;
using Microsoft.Maui.Controls;

namespace AppTigreMaxV2
{
    public partial class AppShell : Shell
    {
        private readonly SessionService _sessionService;

        public AppShell(SessionService sessionService)
        {
            InitializeComponent();
            _sessionService = sessionService;
            RegisterRoutes();
            Navigated += OnNavigated;
            Loaded += OnShellLoaded;
        }

        private async void OnShellLoaded(object? sender, EventArgs e)
        {
            if (_sessionService.IsLoggedIn())
            {
                ApplyTheme(_sessionService.IsTutorMode());
                await GoToAsync(_sessionService.IsTutorMode()
                    ? "//TutorDashboardPage"
                    : "//StudentDashboardPage");
            }
            else
            {
                await GoToAsync("//LoginPage");
            }
        }

        private void OnNavigated(object? sender, ShellNavigatedEventArgs e)
        {
            if (_sessionService.IsLoggedIn())
                ApplyTheme(_sessionService.IsTutorMode());
        }

        public void ApplyTheme(bool isTutor)
        {
            var color = isTutor
                ? Color.FromArgb("#7B1212")   // Rojo tutor
                : Color.FromArgb("#1A237E");  // Azul estudiante

            Shell.SetBackgroundColor(this, color);

            // Actualiza recursos dinámicos globales
            if (Application.Current?.Resources != null)
            {
                Application.Current.Resources["CurrentNavColor"] = color;
            }
        }

        private void RegisterRoutes()
        {
            Routing.RegisterRoute(nameof(ProfilePage), typeof(ProfilePage));
            Routing.RegisterRoute(nameof(TutoringAdminPage), typeof(TutoringAdminPage));
            Routing.RegisterRoute(nameof(ScheduleSearchPage), typeof(ScheduleSearchPage));
            Routing.RegisterRoute(nameof(TutorListPage), typeof(TutorListPage));
            Routing.RegisterRoute(nameof(ScheduleDetailPage), typeof(ScheduleDetailPage));
            Routing.RegisterRoute(nameof(ScheduleSummaryPage), typeof(ScheduleSummaryPage));
            Routing.RegisterRoute(nameof(ScheduleConfirmationPage), typeof(ScheduleConfirmationPage));
            Routing.RegisterRoute(nameof(ChatPage), typeof(ChatPage));
            Routing.RegisterRoute(nameof(FeedbackPage), typeof(FeedbackPage));
        }
    }
}