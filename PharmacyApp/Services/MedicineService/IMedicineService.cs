using PharmacyApp.Models;

namespace PharmacyApp.Services.MedicineService
{
    public interface IMedicineService
    {
        List<MedicineModel> GetAll();
        MedicineModel? GetById(int id);
        List<MedicineModel> SearchByName(string name);
        void Add(MedicineModel medicine);
        void Update(List<MedicineModel> medicines);
    }
}
