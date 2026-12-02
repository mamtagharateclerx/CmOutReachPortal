using CmOutReachPortal.Application.Interfaces;
using CmOutReachPortal.Application.Services;
using CmOutReachPortal.Domain.Interfaces;
using CmOutReachPortal.Infra.Data.Repository;
using LoggerService;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace CmOutReachPortal.Infra.IoC
{
    public class DependencyContainer
    {
        public static void RegisterServices(IServiceCollection services)
        {
            //Application Layer 

            services.AddSingleton<ILoggerManager, LoggerManager>();
            services.AddScoped<ILoginServices, LoginService>();
            services.AddScoped<IEmailService, EmailService>();
            services.AddScoped<IPendingRequirementService, PendingRequirementService>();
            services.AddScoped<IClientOnboardingService, ClientOnboardingService>();


            //Infra.Data Layer
            services.AddScoped<ILoginRepository, LoginRepository>();
            services.AddScoped<IEmailRepository, EmailRepository>();
            services.AddScoped<IUserManagementService, UserManagementService>();
            services.AddScoped<IUserManagementRepository, UserManagementRepository>();
            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            services.AddScoped<IPendingRequirementRepository, PendingRequirementRepository>();
            services.AddScoped<IClientOnboardingRepository, ClientOnboardingRepository  >();
            services.AddScoped<IAppSettingsRepository, AppSettingsRepository>();

        }
    }
}
