
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using StepExpress.Application.Profiles;
using StepExpress.Application.Services.Implementations;
using StepExpress.Application.Services.Interfaces;
using StepExpress.Domain.Interfaces;
using StepExpress.Domain.Models.Entities;
using StepExpress.Infrastructure;
using StepExpress.Infrastructure.Data;
using StepExpress.Infrastructure.Identity;
using StepExpress.Infrastructure.Repositories;
using System.Text;

namespace StepExpress.WebAPI
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();


            //swagger
            //builder.Services.AddSwaggerGen();
            builder.Services.AddEndpointsApiExplorer();

            //es daemata
            builder.Services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "StepExpress API",
                    Version = "v1"
                });
                options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    In = ParameterLocation.Header,
                    Description = "Please enter a valid token",
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    BearerFormat = "JWT",
                    Scheme = "Bearer"
                });
                options.AddSecurityRequirement(document =>

                    new OpenApiSecurityRequirement
                    {
                        [new OpenApiSecuritySchemeReference(
                             "Bearer",
                             document)] = []
                    });

            });
            //aqamde daemata

            //context
            builder.Services.AddDbContext<StepExpressDbContext>(options =>
            {
                options.UseSqlServer
                (builder.Configuration
                .GetConnectionString("DefaultConnection"));
            });


            //identity
            builder.Services
                .AddIdentityCore<ApplicationUser>()
                .AddRoles<IdentityRole>()
                .AddEntityFrameworkStores<StepExpressDbContext>();

           builder.Services.AddScoped<IAuthService, AuthService>();



            //services
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            builder.Services.AddScoped<IDriverRepository, DriverRepository>();
            builder.Services.AddScoped<IDriverService, DriverService>();
            builder.Services.AddScoped<ITruckRepository, TruckRepository>();
            builder.Services.AddScoped<ITruckService, TruckService>();
            builder.Services.AddScoped<IRouteRepository, RouteRepository>();
            builder.Services.AddScoped<IRouteService, RouteService>();


            builder.Services.AddAutoMapper(cf =>
            {
                cf.AddProfile<DriverProfile>();
                cf.AddProfile<TruckProfile>();
                cf.AddProfile<RouteProfile>();
                cf.AddProfile<UserProfile>();
            });


            //esesc davamate
            var jwtKey = builder.Configuration["Jwt:Key"];
            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = builder.Configuration["Jwt:Issuer"],
                    ValidAudience = builder.Configuration["Jwt:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
                };
            });
            //
           


            var app = builder.Build();

            


            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();
            //esec davamate
            app.UseAuthentication();
            //
            app.UseAuthorization();


            app.MapControllers();


            //role seeder

            using (var scope = app.Services.CreateScope())
            {
                await RoleSeeder.SeedRolesAsync(scope.ServiceProvider);
            }

            //




            app.Run();
        }
    }
}
