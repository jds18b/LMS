
using API.LMS.Database;
using API.LMS.EC;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

namespace API.LMS
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            var conString = builder.Configuration.GetConnectionString("EFDB") ??
                throw new InvalidOperationException("Connection string not found");

            builder.Services.AddControllers()
                .AddJsonOptions(opt =>
                {
                    opt.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
                });

            builder.Services.AddDbContext<EFContext>(options =>
                options.UseSqlServer(conString));

            builder.Services.AddScoped<CourseEC>();
            builder.Services.AddScoped<EnrollmentEC>();
            builder.Services.AddScoped<StudentEC>();
            builder.Services.AddScoped<ModuleEC>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            //app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
