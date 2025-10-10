
using Domain;

using Infrastructure.Repositories;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;

using Domain.Entities;
using Infrastructure.Mapping;


namespace Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddProjectServices(this IServiceCollection services, IConfiguration configuration)
        {
            //AutoMapper
            services.AddAutoMapper(cfg => { cfg.AddProfile<MappingProfile>(); });

            //DbContext
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

            //Repositories
            
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            //Use Cases
            

            return services;
        }
    }
}
