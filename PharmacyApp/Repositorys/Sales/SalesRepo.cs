using PharmacyApp.Models;
using PharmacyApp.Utilities;

namespace PharmacyApp.Repositorys.Sales
{
    public class SalesRepo : ISalesRepo
    {
        private readonly string _saleData = "Repositorys/Sales/sales.json";
        public List<SaleRecord> GetAllSales()
        {
            var sales = JsonHelper.ReadFile<SaleRecord>(_saleData) ?? new List<SaleRecord>();
            return sales.OrderByDescending(s => s.SoldOn).ToList();
        }

        public void AddSale(SaleRecord saleRecord)
        {
            var sales = GetAllSales();
            sales.Add(saleRecord);
            JsonHelper.WriteFile(_saleData, sales);
        }
    }
}
