using FluentValidation;
using IExpertTravel.Domain.Contracts.Repos;
using IExpertTravel.Domain.Contracts.Service;
using IExpertTravel.Features.Wiatlist.Dtos.Requests;
using IExpertTravel.Features.Wiatlist.Service;
using IExpertTravel.Features.Wiatlist.Validators;
using IExpertTravel.Infrastucture.Presistence;
using IExpertTravel.Infrastucture.Repos;
using Microsoft.EntityFrameworkCore;

namespace IExpertTravel
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            builder.Services.AddScoped<IWaitListService, WaitListService>();
            builder.Services.AddScoped<IValidator<WaitlistRequestDto>, AddToWaitListValidator>();

            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAngular", policy =>
                {
                    policy.WithOrigins("http://localhost:4200").AllowAnyHeader().AllowAnyMethod();
                });
            });
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();
            app.UseCors("AllowAngular");

            app.MapControllers();

            app.Run();
        }
    }
}
