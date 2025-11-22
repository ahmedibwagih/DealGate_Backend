using Core;
using Core.Entities;
using Core.Repositories;
using Core.Repositories.Base;
using Core.UnitOfWork;
using Infrastructure.Data;
using Infrastructure.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Text.Json;

namespace Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructureDI(this IServiceCollection services, AppSettings settings)
        {
            services.AddDbContext<DBContext>(
                m => m.UseSqlServer(settings.ConnectionStrings.Db,x=>x.UseNetTopologySuite()));

            //services.AddDbContextFactory<DBContext>(
            //    m => m.UseSqlServer(settings.ConnectionStrings.Db, x => x.UseNetTopologySuite()));

            services.Configure<IdentityOptions>(option => {
                option.Password.RequiredLength = 6;
                option.Password.RequireUppercase = true;
                option.Password.RequireLowercase = true;
                option.Password.RequireDigit = true;
                option.Password.RequireNonAlphanumeric = true;
                option.User.RequireUniqueEmail = false;
            }
            );


            services.AddScoped<IUnitOfWork, UnitOfWork.UnitOfWork>();

            services.AddScoped(typeof(IPasswordHasher<>), typeof(PasswordHasher<>));


            services.AddScoped(typeof(IRepository<>), typeof(BaseRepository<>));

            //##StartRepo##//
services.AddScoped(typeof(ICustomersRepository), typeof(CustomersRepository));

services.AddScoped(typeof(IDeliveryTimesRepository), typeof(DeliveryTimesRepository));

services.AddScoped(typeof(IOfferProductsRepository), typeof(OfferProductsRepository));

services.AddScoped(typeof(IOfferRegionsRepository), typeof(OfferRegionsRepository));

services.AddScoped(typeof(IOffersRepository), typeof(OffersRepository));

services.AddScoped(typeof(IOrderItemsRepository), typeof(OrderItemsRepository));

services.AddScoped(typeof(IOrdersRepository), typeof(OrdersRepository));

services.AddScoped(typeof(IProductsRepository), typeof(ProductsRepository));

services.AddScoped(typeof(IRegionsRepository), typeof(RegionsRepository));
//##EndRepo##//

            return services;
        }
    }
}
