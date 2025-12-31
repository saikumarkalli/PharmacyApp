using PharmacyApp.Services.MedicineService;
using PharmacyApp.Services.SaleService;

namespace PharmacyApp
{
    public static class DIContainer
    {
        public static void RegisterServices(this IServiceCollection services)
        {
            // Register MedicineService
            services.AddTransient<IMedicineService, MedicineService>();
            services.AddTransient<ISaleService, SaleService>();
        }
    }
}
