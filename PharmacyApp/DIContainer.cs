using PharmacyApp.Repositorys.Medicines;
using PharmacyApp.Repositorys.Sales;
using PharmacyApp.Services.MedicineService;
using PharmacyApp.Services.SaleService;

namespace PharmacyApp
{
    public static class DIContainer
    {
        public static void RegisterServices(this IServiceCollection services)
        {
            // Register Services
            services.AddTransient<IMedicineService, MedicineService>();
            services.AddTransient<ISaleService, SaleService>();

            // Register Repositories
            services.AddTransient<IMedicinesRepo, MedicinesRepo>();
            services.AddTransient<ISalesRepo, SalesRepo>();
        }
    }
}
