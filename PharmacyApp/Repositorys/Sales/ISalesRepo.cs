using PharmacyApp.Models;

namespace PharmacyApp.Repositorys.Sales
{
    public interface ISalesRepo
    {
        List<SaleRecord> GetAllSales();
        void AddSale(SaleRecord saleRecord);
    }
}
