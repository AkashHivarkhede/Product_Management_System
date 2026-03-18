using Microsoft.Extensions.DependencyInjection;

namespace Services
{
   public class RegisterDependencies
    {
        public static void Register(IServiceCollection services)
        {

            services.AddScoped<ICategoryRepository, CategoryRepository>();
            services.AddScoped<ICategoryServices, CategoryServices>();
            services.AddScoped<IProductRepository, ProductRepository>();
            services.AddScoped<IProductServeice, ProductService>();
            services.AddScoped<IUserService, UserServices>();
            services.AddScoped<IUserRepository ,  UserRepository>();
            services.AddScoped<IOrderRepository, OrderRepository>();
            services.AddScoped<IOrderService, OrderService>();
        }
    }
}
