using Microsoft.EntityFrameworkCore;
using MySqlConnector;
using Projeto_Streamline.Core.Interfaces;
using Projeto_Streamline.Infrastructure.Data;
using Projeto_Streamline.Infrastructure.Repositories;

namespace Projeto_Streamline.Common.Extensions
{
    /// <summary>
    /// Extension methods for dependency injection configuration
    /// </summary>
    public static class ServiceCollectionExtensions
    {
        /// <summary>
        /// Add database and repository services to the service collection
        /// </summary>
        public static IServiceCollection AddApplicationServices(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            // Configure DbContext
            string mySqlConnection = configuration.GetConnectionString("DefaultConnection");
            services.AddDbContext<ApplicationDbContext>(opt =>
            {
                opt.UseMySql(mySqlConnection, ServerVersion.AutoDetect(mySqlConnection));
            });

            // Register repositories
            services.AddScoped<IComputerRepository, ComputerRepository>();
            services.AddScoped<IRoomRepository, RoomRepository>();
            services.AddScoped<IMessageRepository, MessageRepository>();

            return services;
        }
    }
}
