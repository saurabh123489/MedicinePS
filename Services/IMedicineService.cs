using MedicineApi.Models;

namespace MedicineApi.Services
{
    public interface IMedicineService
    {
        IEnumerable<Medicine> GetAllMedicines();
        Medicine? GetMedicineByName(string name);
        void AddMedicine(Medicine medicine);
        void UpdateMedicine(Medicine medicine);
        void DeleteMedicine(string name);
    }
}
