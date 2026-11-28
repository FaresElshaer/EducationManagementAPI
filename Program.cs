using ApiTutorials.Data;
using ApiTutorials.Models;
using ApiTutorials.Repositories.AuthRepositories;
using ApiTutorials.Repositories.CourseRegistrationRespositories;
using ApiTutorials.Repositories.CourseRespositories;
using ApiTutorials.Repositories.GenericRepositories;
using ApiTutorials.Repositories.StudentRepositories;
using ApiTutorials.Repositories.UnitOfWork;
using ApiTutorials.Services.Implementation;
using ApiTutorials.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Serilog;
using Serilog.Events;
using System.Text.Json.Serialization;

namespace ApiTutorials
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Log.Logger = new LoggerConfiguration()
                    .Enrich.FromLogContext()
                    .Enrich.WithMachineName()
                    .Enrich.WithThreadId()
                    .Enrich.WithProperty("Application", "ApiTutorial")
                    .WriteTo.Console(
                        outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj} {Properties:j}{NewLine}{Exception}")
                    .WriteTo.Seq("https://localhost:5341")   // Optional Seq dashboard
                    .MinimumLevel.Information()
                    .MinimumLevel.Override("Microsoft.AspNetCore", LogEventLevel.Warning)
                    .MinimumLevel.Override("Microsoft.EntityFrameworkCore", LogEventLevel.Warning)
                    .CreateLogger();

            try
            {
                Log.Information("Starting up");
                var builder = WebApplication.CreateBuilder(args);
                builder.Host.UseSerilog();

                builder.Services.AddControllers().AddJsonOptions(options =>
                {
                    options.JsonSerializerOptions.Converters.Add(
                        new JsonStringEnumConverter()
                    );
                });
                builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

                // Add services to the container.

                builder.Services.AddControllers();
                builder.Services.AddSwaggerGen();
                builder.Services.AddScoped<IStudentRepository, StudentRepository>();
                builder.Services.AddScoped<IStudentServices, StudentServices>();
                builder.Services.AddScoped<ICourseRepository, CourseRepository>();
                builder.Services.AddScoped<IAuthRepository, AuthRepository>();
                builder.Services.AddScoped<ICourseServices, CourseServices>();
                builder.Services.AddScoped<ICourseRegistrationRepository, CourseRegistrationRepository>();
                builder.Services.AddScoped<ICourseRegistrationServices, CourseRegistrationServices>();
                builder.Services.AddScoped<IAuthServices, AuthServices>();
                builder.Services.AddScoped<IGenericRepository<Student>, GenericRepository<Student>>();
                builder.Services.AddScoped<IGenericRepository<Course>, GenericRepository<Course>>();
                builder.Services.AddScoped<IGenericRepository<CourseRegistration>, GenericRepository<CourseRegistration>>();

                builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

                builder.Services.AddDistributedMemoryCache();

                builder.Services.AddSession(options =>
                {
                    options.IdleTimeout = TimeSpan.FromMinutes(30);
                    options.Cookie.HttpOnly = true;
                    options.Cookie.IsEssential = true;
                });


                var app = builder.Build();
                app.UseSerilogRequestLogging();

                // Configure the HTTP request pipeline.
                if (app.Environment.IsDevelopment())
                {
                    app.UseSwagger();
                    app.UseSwaggerUI();
                }

                app.UseHttpsRedirection();
                app.UseSession();

                app.UseAuthorization();


                app.MapControllers();

                app.Run();
            }
            catch (Exception ex)
            {
                Log.Fatal(ex, "Application start-up failed");
            }
            finally
            {
                Log.CloseAndFlush();
            }
        }
    }
}
