using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SistemaTarefas.Infra.Data.Context;
using System;
using System.Collections.Generic;
using System.Text;

namespace SistemaTarefas.Infra.Data.Configurations
{
    public static class DatabaseConfig
    {
        public static IServiceCollection AddDatabaseConfig(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection");
            if (string.IsNullOrEmpty(connectionString)) throw new Exception("Connection string 'DefaultConnection' not found.");

            services.AddDbContext<SistemaTarefasContext>(options =>
                options.UseSqlServer(connectionString)
            );

            return services;
        }
    }
}
