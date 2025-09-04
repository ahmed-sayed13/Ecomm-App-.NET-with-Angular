using Ecomm.Core.Interfaces;
using Ecomm.Core.Services;
using Ecomm.Infrasttucture.Data;
using Ecomm.Infrasttucture.Repositras;
using Ecomm.Infrasttucture.Repositras.Service;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecomm.Infrasttucture
{
    public static class infrastructure_Registeration 
    {
        public static IServiceCollection Infrastructureconfiguration(this IServiceCollection services, IConfiguration configuration)
        {
            //services.AddDbContext<ApplicationDbContext>(options =>
            //    options.UseSqlServer(
            //        configuration.GetConnectionString("DefaultConnection"),
            //        b => b.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName)));
            services.AddScoped(typeof(IGenericRepositray<>), typeof(GenericRepositray<>));
            //services.AddScoped<ICategroyRepositray, CategroyRepositray>();
            //services.AddScoped<IProductRepositray, ProductRepositray>();
            //services.AddScoped<IPhotoRepositray, PhotoRepositray>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddSingleton<IImageManagementService, ImageManagementService>();
            services.AddSingleton<IFileProvider>(
                   new PhysicalFileProvider(Path.Combine(Directory.GetCurrentDirectory(), "wwwroot")));

            services.AddDbContext<ApplicationDbContext>(Options =>
             Options.UseSqlServer(
                configuration.GetConnectionString("EcommDatabase")));
            return services;
        }
    }
}
