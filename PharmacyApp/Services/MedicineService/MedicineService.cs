using PharmacyApp.Models;
using PharmacyApp.Utilities;
using System.Text.Json;

namespace PharmacyApp.Services.MedicineService
{
    public class MedicineService : IMedicineService
    {
        private readonly string _medicineData = "Repositorys/medicines.json";

        public MedicineService()
        {
        }

        public List<MedicineModel> GetAll()
        {
            return JsonHelper.ReadFile<MedicineModel>(_medicineData);            
        }

        public MedicineModel? GetById(int id)
        {
            return GetAll().FirstOrDefault(m => m.Id == id);
        }

        public List<MedicineModel> SearchByName(string name)
        {
            return GetAll()
                .Where(m => m.FullName.Contains(name, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public void Add(MedicineModel medicine)
        {
            var medicines = GetAll();
            medicine.Id = medicines.Count == 0 ? 1 : medicines.Max(m => m.Id) + 1;
            medicines.Add(medicine);
            JsonHelper.WriteFile(_medicineData, medicines);
        }

        public void Update(List<MedicineModel> medicines)
        {
            JsonHelper.WriteFile(_medicineData, medicines);
        }


    }
}
