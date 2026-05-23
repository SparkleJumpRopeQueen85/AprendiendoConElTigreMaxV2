using AppTigreMaxV2.Services;
using AppTigreMaxV2.ViewModels;
using AppTigreMaxV2.Views;
using CommunityToolkit.Maui;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SharedResources.Data;

namespace AppTigreMaxV2
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            // Base de datos SQLite → TigreMaxV2.db
            string dbPath = Path.Combine(FileSystem.AppDataDirectory, "TigreMaxV2.db");
            builder.Services.AddDbContext<DataContext>(
                options => options.UseSqlite($"Filename={dbPath}"),
                ServiceLifetime.Transient);

            // ── Services ──────────────────────────────────
            builder.Services.AddSingleton<SessionService>();
            builder.Services.AddTransient<AuthService>();

            // ── ViewModels ────────────────────────────────
            builder.Services.AddTransient<LoginViewModel>();
            builder.Services.AddTransient<RegisterViewModel>();
            builder.Services.AddTransient<ProfileViewModel>();
            builder.Services.AddTransient<StudentDashboardViewModel>();
            builder.Services.AddTransient<TutorDashboardViewModel>();
            builder.Services.AddTransient<TutoringAdminViewModel>();
            builder.Services.AddTransient<ScheduleSearchViewModel>();
            builder.Services.AddTransient<TutorListViewModel>();
            builder.Services.AddTransient<ScheduleDetailViewModel>();
            builder.Services.AddTransient<ScheduleSummaryViewModel>();
            builder.Services.AddTransient<ScheduleConfirmationViewModel>();
            builder.Services.AddTransient<ChatViewModel>();
            builder.Services.AddTransient<FeedbackViewModel>();

            // ── Views ─────────────────────────────────────
            builder.Services.AddTransient<LoginPage>();
            builder.Services.AddTransient<RegisterPage>();
            builder.Services.AddTransient<ProfilePage>();
            builder.Services.AddTransient<StudentDashboardPage>();
            builder.Services.AddTransient<TutorDashboardPage>();
            builder.Services.AddTransient<TutoringAdminPage>();
            builder.Services.AddTransient<ScheduleSearchPage>();
            builder.Services.AddTransient<TutorListPage>();
            builder.Services.AddTransient<ScheduleDetailPage>();
            builder.Services.AddTransient<ScheduleSummaryPage>();
            builder.Services.AddTransient<ScheduleConfirmationPage>();
            builder.Services.AddTransient<ChatPage>();
            builder.Services.AddTransient<FeedbackPage>();

            // Shell registrado en DI para recibir SessionService
            builder.Services.AddSingleton<AppShell>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            var app = builder.Build();

            // Aplicar migraciones al iniciar
            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<DataContext>();
                db.Database.Migrate();
            }

            return app;
        }
    }
}