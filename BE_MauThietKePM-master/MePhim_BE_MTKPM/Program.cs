using dotenv.net;
using MePhim_BE_MTKPM.Config.Database;
using MePhim_BE_MTKPM.Repositories;
using MePhim_BE_MTKPM.Repositories.Interfaces;
using MePhim_BE_MTKPM.Services;
using MePhim_BE_MTKPM.Services.Interfaces;
using MePhimBackend.Repositories;

namespace MePhim_BE_MTKPM
{
    public class Program
    {
        public static void Main(string[] args)
        {
            DotEnv.Load();

            string connectionString = Environment.GetEnvironmentVariable("MONGODB_URI")!;
            string databaseName = Environment.GetEnvironmentVariable("DATABASE_NAME")!;
            DatabaseConnection.Init(connectionString, databaseName);

            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            // Repositories
            builder.Services.AddScoped<IUserRepository, UserRepository>();
            builder.Services.AddScoped<IMovieRepository, MovieRepository>();
            builder.Services.AddScoped<IMovieDetailRepository, MovieDetailRepository>();


            // Services
            builder.Services.AddScoped<IUserService, UserService>();
            builder.Services.AddScoped<IMovieService, MovieService>();


            

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();
            app.UseAuthorization();
            app.MapControllers();
            app.Run();
        }
    }
}