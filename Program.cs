
using ApiTutorials.Data;
using ApiTutorials.Models;

using ApiTutorials.Repositories.AuthRepositories;
using ApiTutorials.Repositories.CourseRegistrationRespositories;
using ApiTutorials.Repositories.CourseRespositories;
using ApiTutorials.Repositories.GenericRepositories;
using ApiTutorials.Repositories.StudentRepositories;
using ApiTutorials.Repositories.TeacherRepositories;
using ApiTutorials.Repositories.UnitOfWork;

using ApiTutorials.Services.Implementation;
using ApiTutorials.Services.Interfaces;

using Microsoft.EntityFrameworkCore;
using Serilog;
using Serilog.Events;
using System.Text.Json.Serialization;

namespace ApiTutorials
{
    public partial class Program
    {
        public static void Main(string[] args)
        {
            Log.Logger = new LoggerConfiguration()
                .Enrich.FromLogContext()
                .Enrich.WithMachineName()
                .Enrich.WithThreadId()
                .Enrich.WithProperty("Application", "ApiTutorial")
                .WriteTo.Console(
                    outputTemplate:
                    "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj} {Properties:j}{NewLine}{Exception}")
                .MinimumLevel.Information()
                .MinimumLevel.Override(
                    "Microsoft.AspNetCore",
                    LogEventLevel.Warning)
                .MinimumLevel.Override(
                    "Microsoft.EntityFrameworkCore",
                    LogEventLevel.Warning)
                .CreateLogger();

            var builder = WebApplication.CreateBuilder(args);

            builder.Host.UseSerilog();

            // Controllers
            builder.Services
                .AddControllers()
                .AddJsonOptions(options =>
                {
                    options.JsonSerializerOptions.Converters.Add(
                        new JsonStringEnumConverter());
                });

            // Database
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(
                    builder.Configuration.GetConnectionString("DefaultConnection")));

            // Swagger
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            // Student
            builder.Services.AddScoped<IStudentRepository, StudentRepository>();
            builder.Services.AddScoped<IStudentServices, StudentServices>();

            // Course
            builder.Services.AddScoped<ICourseRepository, CourseRepository>();
            builder.Services.AddScoped<ICourseServices, CourseServices>();

            // Course Registration
            builder.Services.AddScoped<
                ICourseRegistrationRepository,
                CourseRegistrationRepository>();

            builder.Services.AddScoped<
                ICourseRegistrationServices,
                CourseRegistrationServices>();

            // Teacher
            builder.Services.AddScoped<ITeacherRepository, TeacherRepository>();
            builder.Services.AddScoped<ITeacherServices, TeacherServices>();

            // Authentication
            builder.Services.AddScoped<IAuthRepository, AuthRepository>();
            builder.Services.AddScoped<IAuthServices, AuthServices>();

            // Generic Repositories
            builder.Services.AddScoped<
                IGenericRepository<Student>,
                GenericRepository<Student>>();

            builder.Services.AddScoped<
                IGenericRepository<Course>,
                GenericRepository<Course>>();

            builder.Services.AddScoped<
                IGenericRepository<CourseRegistration>,
                GenericRepository<CourseRegistration>>();

            builder.Services.AddScoped<
                IGenericRepository<Teacher>,
                GenericRepository<Teacher>>();

            // Unit Of Work
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

            // Session
            builder.Services.AddDistributedMemoryCache();

            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(30);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });

            var app = builder.Build();

            app.UseSerilogRequestLogging();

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
    }
}
