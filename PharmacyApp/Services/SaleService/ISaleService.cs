using PharmacyApp.Models;

namespace PharmacyApp.Services.SaleService
{
    public interface ISaleService
    {
        void RecordSale(int medicineId, int quantity);
        List<SaleRecord> GetSales();
    }
}
