using Microsoft.Extensions.Logging;
using SkiaSharp.Views.Maui.Controls.Hosting;
using Travel_Journal.Services;
using Travel_Journal.ViewModels;
using Travel_Journal.Views;

namespace Travel_Journal;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .UseSkiaSharp()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        // Register HttpClient + API service (replaces SQLite service)
        builder.Services.AddHttpClient<IJournalApi, HttpJournalApiService>();

        builder.Services.AddSingleton<EntriesViewModel>();
        builder.Services.AddSingleton<EntriesPage>();
        builder.Services.AddTransient<EntryDetailViewModel>();
        builder.Services.AddTransient<EntryDetailPage>();
        builder.Services.AddTransient<MapPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif
        return builder.Build();
    }
}