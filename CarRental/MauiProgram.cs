using Microsoft.Extensions.Logging;

namespace CarRental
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

#if DEBUG
            builder.Logging.AddDebug();
#endif

            builder.Services.AddSingleton<SQLiteCarRentalDatabase>();

            builder.Services.AddSingleton<ICarDatabase>(sp => sp.GetRequiredService<SQLiteCarRentalDatabase>());
            builder.Services.AddSingleton<IRentDatabase>(sp => sp.GetRequiredService<SQLiteCarRentalDatabase>());

            builder.Services.AddSingleton<MainPageViewModel>();
            builder.Services.AddSingleton<MainPage>();

            builder.Services.AddTransient<RentPageViewModel>();
            builder.Services.AddTransient<RentPage>();

            builder.Services.AddSingleton<MyRentPageViewModel>();
            builder.Services.AddSingleton<MyRentPage>();

            builder.Services.AddTransient<UpdateMyRentPageViewModel>();
            builder.Services.AddTransient<UpdateMyRentPage>();

            return builder.Build();
        }
    }
}
