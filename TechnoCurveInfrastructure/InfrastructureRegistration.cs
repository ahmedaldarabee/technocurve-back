using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TechnoCurveCore.Interfaces;
using TechnoCurveCore.Services;
using TechnoCurveInfrastructure.Data;
using TechnoCurveInfrastructure.Repositories;
using TechnoCurveInfrastructure.Repositories.Services;

namespace TechnoCurveInfrastructure {
    public static class InfrastructureRegistration {

        public static IServiceCollection InfrastructureConfiguration(this IServiceCollection services, IConfiguration configuration){

            //Interface, Implementation
            //typeof: to define type where if using by product that will define and set product and same idea to another class
            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IEmailService, EmailService>();
            services.AddScoped<IImageManagementService,ImageManagementService>();
            services.AddScoped<IGenerateToken, GenerateToken>();
            services.AddScoped<IOrderService, OrderService>();
            services.AddScoped<IPayment, Payment>();
            services.AddScoped<IStoreService, StoreService>();
            services.AddScoped<IAIHandler, AIHandler>();

            services.AddDbContext<AppDbContext>(options => {
                options.UseSqlServer(configuration.GetConnectionString("connection"));
            });

            return services;
        }
    }
}
