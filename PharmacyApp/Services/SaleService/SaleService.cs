using PharmacyApp.Models;
using PharmacyApp.Repositorys.Sales;
using PharmacyApp.Services.MedicineService;

namespace PharmacyApp.Services.SaleService
{
    public class SaleService : ISaleService
    {
        private readonly IMedicineService _medicineService;
        private readonly ISalesRepo _salesRepo;
        public SaleService(IMedicineService medicineService, ISalesRepo salesRepo)
        {
            _medicineService = medicineService;
            _salesRepo = salesRepo;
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

            // Insert Sale Record
            _salesRepo.AddSale(new SaleRecord
            {
                MedicineId = medicine.Id,
                QuantitySold = quantity,
                SoldOn = DateTime.Now,
            });
        }

        public List<SaleRecord> GetSales()
        {
            return _salesRepo.GetAllSales();
        }



    }
}
