using PharmacyApp.Models;
using PharmacyApp.Repositorys.Medicines;

namespace PharmacyApp.Services.MedicineService
{
    public class MedicineService : IMedicineService
    {
        private readonly IMedicinesRepo _medicinesRepo;

        public MedicineService(IMedicinesRepo medicinesRepo)
        {
            _medicinesRepo = medicinesRepo;
        }

        public List<MedicineModel> GetAll()
        {
            return _medicinesRepo.GetAll();
        }

        public MedicineModel? GetById(int id)
        {
            return _medicinesRepo.GetAll().FirstOrDefault(m => m.Id == id);
        }

        public List<MedicineModel> SearchByName(string name)
        {
            return _medicinesRepo.GetAll()
                .Where(m => m.FullName.Contains(name, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public void Add(MedicineModel medicine)
        {
            _medicinesRepo.Add(medicine);
        }

        public void Update(List<MedicineModel> medicines)
        {
            _medicinesRepo.Update(medicines);
        }


    }
}
