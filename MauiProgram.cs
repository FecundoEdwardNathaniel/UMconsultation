
using CommunityToolkit.Maui;
using Constultation.Services.IServices;
using Constultation.Services;
using Consultation.Domain;
using Consultation.Infrastructure.Data;
using Consultation.Repository.IRepository;
using Consultation.Repository;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using UM_Consultation_App_MAUI.ViewModels;

namespace UM_Consultation_App_MAUI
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
            builder.Services.AddDbContext<AppDbContext>(opt =>
            {
                opt.UseSqlServer("Server=tcp:consultationserver.database.windows.net,1433;" +
                    "Initial Catalog=ConsultationDatabase;Encrypt=True;TrustServerCertificate=False;" +
                    "Connection Timeout=30;Authentication=\"Active Directory Default\";");
            });
            builder.Services.AddTransient<ILogInServices, LogInServices>();
            builder.Services.AddTransient<ILogInRepository, LogInRepository>();
            builder.Services.AddSingleton<IPasswordHasher<Users>, PasswordHasher<Users>>();
            builder.Services.AddTransient<LoginPage>();
          //  builder.Services.AddTransient<HomePage>();
            builder.Services.AddTransient<LogInViewModel>();
#if DEBUG
            builder.Logging.AddDebug();
#endif
            return builder.Build();
        }
    }
}