using PharmacyApp.Models;
using PharmacyApp.Utilities;

namespace PharmacyApp.Repositorys.Medicines
{
    public class MedicinesRepo : IMedicinesRepo
    {
        private readonly string _medicineData = "Repositorys/Medicines/medicines.json";
        public MedicinesRepo() { }

        public List<MedicineModel> GetAll()
        {
            return JsonHelper.ReadFile<MedicineModel>(_medicineData);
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
