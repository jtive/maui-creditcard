using Microsoft.Extensions.Logging;
using MauiAppPersonalInfo.Services;
using MauiAppPersonalInfo.ViewModels;
using MauiAppPersonalInfo.Pages;

namespace MauiAppPersonalInfo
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
                });

            // File logging provider to persist logs
            var logsDir = Path.Combine(FileSystem.AppDataDirectory, "logs");
            builder.Logging.AddProvider(new FileLoggerProvider(logsDir));

            // Register HTTP Client and API Service
            builder.Services.AddHttpClient<IPersonalInfoApiService, PersonalInfoApiService>(client =>
            {
                client.BaseAddress = new Uri("https://mhadxupkmr.us-east-2.awsapprunner.com/");
                client.Timeout = TimeSpan.FromSeconds(30);
                client.DefaultRequestHeaders.Add("Accept", "application/json");
                client.DefaultRequestHeaders.Add("User-Agent", "PersonalInfoMaui/1.0");
            });

            // Register API Test Service
            builder.Services.AddHttpClient<ApiTestService>(client =>
            {
                client.BaseAddress = new Uri("https://mhadxupkmr.us-east-2.awsapprunner.com/");
                client.Timeout = TimeSpan.FromSeconds(30);
                client.DefaultRequestHeaders.Add("Accept", "application/json");
                client.DefaultRequestHeaders.Add("User-Agent", "PersonalInfoMaui/1.0");
            });

            // Register ViewModels
            builder.Services.AddTransient<DashboardViewModel>();
            builder.Services.AddTransient<PersonsViewModel>();
            builder.Services.AddTransient<ViewPersonViewModel>();
            builder.Services.AddTransient<EditPersonViewModel>();
            builder.Services.AddTransient<AddAddressViewModel>();
            builder.Services.AddTransient<ViewAddressViewModel>();
            builder.Services.AddTransient<EditAddressViewModel>();

            // Register Pages
            builder.Services.AddTransient<MainPage>();
            builder.Services.AddTransient<PersonsPage>();
            builder.Services.AddTransient<AddPersonPage>();
            builder.Services.AddTransient<ViewPersonPage>();
            builder.Services.AddTransient<EditPersonPage>();
            builder.Services.AddTransient<Pages.AddAddressPage>();
            builder.Services.AddTransient<Pages.ViewAddressPage>();
            builder.Services.AddTransient<Pages.EditAddressPage>();

#if DEBUG
			builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
