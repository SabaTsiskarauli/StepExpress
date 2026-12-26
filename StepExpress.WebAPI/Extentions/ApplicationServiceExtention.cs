using Microsoft.EntityFrameworkCore;
using StepExpress.Application.Profiles;
using StepExpress.Application.Services.Implementations;
using StepExpress.Application.Services.Interfaces;
using StepExpress.Domain.Interfaces;
using StepExpress.Infrastructure;
using StepExpress.Infrastructure.Data;
using StepExpress.Infrastructure.Repositories;

namespace StepExpress.WebAPI.Extentions
{
    public static class ApplicationServiceExtention
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
        {
            //context
            services.AddDbContext<StepExpressDbContext>(options =>
            {
                options.UseSqlServer
                (configuration
                .GetConnectionString("DefaultConnection"));
            });

            //services
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IDriverRepository, DriverRepository>();
            services.AddScoped<IDriverService, DriverService>();
            services.AddScoped<ITruckRepository, TruckRepository>();
            services.AddScoped<ITruckService, TruckService>();
            services.AddScoped<IRouteRepository, RouteRepository>();
            services.AddScoped<IRouteService, RouteService>();


            services.AddAutoMapper(cf =>
            {
                cf.AddProfile<DriverProfile>();
                cf.AddProfile<TruckProfile>();
                cf.AddProfile<RouteProfile>();
                cf.AddProfile<UserProfile>();
            });

            return services;
        }
    }
}
