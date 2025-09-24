using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;

namespace Assignment_12._3._2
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
            builder.Services.AddSingleton<MainPage>();
            builder.Services.AddDbContext<Data.LFCPlayerDataContext>(options =>
            {
                options.UseSqlite("Data Source=liverpoolPlayers_2.0.db");
            });
            
#if DEBUG
    		builder.Logging.AddDebug();
#endif

            var app = builder.Build();
            using (var scope = app.Services.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<Data.LFCPlayerDataContext>();
                context.Database.EnsureCreated();
                if(!context.LiverpoolPlayers.Any())
                {
                    context.LiverpoolPlayers.AddRange(
                        new Models.LiverpoolPlayer { Name = "Steven Gerrard" },
                        new Models.LiverpoolPlayer { Name = "Mohammad Salah" },
                        new Models.LiverpoolPlayer { Name = "Virgil Van Dijk" },
                        new Models.LiverpoolPlayer { Name = "Sadio Mane"}
                        );
                    context.SaveChanges();
                }
            }
            return app;
        }
    }
}
