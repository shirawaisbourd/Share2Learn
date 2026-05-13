using Microsoft.Extensions.Logging;
using Share2Learn.Service;
using Share2Learn.Service.DBService;
using Share2Learn.Service.DBService.Firebase;

namespace Share2Learn
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();

            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                    fonts.AddFont("MaterialIcons-Regular.ttf", "MaterialIcons");
                });

#if DEBUG
            builder.Logging.AddDebug();
#endif

            builder
                .RegisterServices()
                .RegisterViewModels()
                .RegisterViews();

            return builder.Build();
        }

        // ── Services ─────────────────────────────────────────────────────────
        public static MauiAppBuilder RegisterServices(this MauiAppBuilder builder)
        {
            // Logger — singleton (one instance for the whole app)
            builder.Services.AddSingleton<IAppLogger, LogService>();

            // Firebase Auth — singleton (shares one FirebaseAuthClient)
            builder.Services.AddSingleton<IAuthService, FirebaseAuthService>();

            // Realtime DB user repository — singleton
            builder.Services.AddSingleton<IAppUserRepository, FirebaseUsersRepository>();

            // Session repository — singleton
            builder.Services.AddSingleton<ISessionRepository, FirebaseSessionRepository>();

            return builder;
        }

        // ── ViewModels ───────────────────────────────────────────────────────
        public static MauiAppBuilder RegisterViewModels(this MauiAppBuilder builder)
        {
            builder.Services.AddTransient<ViewModels.LandingViewModel>();
            builder.Services.AddTransient<ViewModels.RegisterViewModel>();
            builder.Services.AddTransient<ViewModels.LoginViewModel>();
            builder.Services.AddTransient<ViewModels.MainViewModel>();
            builder.Services.AddTransient<ViewModels.ProfileViewModel>();
            builder.Services.AddTransient<ViewModels.CalendarViewModel>();
            builder.Services.AddTransient<ViewModels.MentorCalendarViewModel>();
            builder.Services.AddTransient<ViewModels.AddSlotViewModel>();
            builder.Services.AddTransient<ViewModels.PendingRequestsViewModel>();
            return builder;
        }

        // ── Views ────────────────────────────────────────────────────────────
        public static MauiAppBuilder RegisterViews(this MauiAppBuilder builder)
        {
            builder.Services.AddTransient<Views.LandingPage>();
            builder.Services.AddTransient<Views.RegisterPage>();
            builder.Services.AddTransient<Views.LoginPage>();
            builder.Services.AddTransient<Views.MainPage>();
            builder.Services.AddTransient<Views.ProfilePage>();
            builder.Services.AddTransient<Views.CalendarPage>();
            builder.Services.AddTransient<Views.MentorCalendarPage>();
            builder.Services.AddTransient<Views.AddSlotPage>();
            builder.Services.AddTransient<Views.PendingRequestsPage>();
            return builder;
        }
    }
}
