using PharmacyApp.Models;

namespace PharmacyApp.Repositorys.Medicines
{
    public interface IMedicinesRepo
    {
        List<MedicineModel> GetAll();
        void Add(MedicineModel medicine);
        void Update(List<MedicineModel> medicines);
    }
}
