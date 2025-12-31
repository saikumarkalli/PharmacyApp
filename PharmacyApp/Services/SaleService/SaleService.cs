using PharmacyApp.Models;
using PharmacyApp.Services.MedicineService;
using PharmacyApp.Utilities;

namespace PharmacyApp.Services.SaleService
{
    public class SaleService : ISaleService
    {
        private readonly string _saleData = "Repositorys/sales.json";
        private readonly IMedicineService _medicineService;
        public SaleService(IMedicineService medicineService)
        {
            _medicineService = medicineService;
        }

        public void RecordSale(int medicineId, int quantity)
        {
            var medicines = _medicineService.GetAll();
            var medicine = medicines.FirstOrDefault(m => m.Id == medicineId);

            if (medicine == null)
                throw new Exception("Medicine not found");

            if (medicine.Quantity < quantity)
                throw new Exception("Insufficient stock");

            // Reduce stock
            medicine.Quantity -= quantity;
            _medicineService.Update(medicines);

            
            var sales = JsonHelper.ReadFile<SaleRecord>(_saleData);
            sales.Add(new SaleRecord
            {
                MedicineId = medicineId,
                QuantitySold = quantity,
                SoldOn = DateTime.Now
            });

            // Insert sale record
            JsonHelper.WriteFile<SaleRecord>(_saleData, sales);
        }

        public List<SaleRecord> GetSales()
        {
            var sales = JsonHelper.ReadFile<SaleRecord>(_saleData) ?? new List<SaleRecord>();
            return sales.OrderByDescending(s => s.SoldOn).ToList();
        }



    }
}
