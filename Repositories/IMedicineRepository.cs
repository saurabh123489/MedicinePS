using MedicineApi.Models;

namespace MedicineApi.Repositories
{
    public interface IMedicineRepository
    {
        IEnumerable<Medicine> GetAll();
        Medicine? GetByName(string name);
        void Add(Medicine medicine);
        void Update(Medicine medicine);
        void Delete(string name);
    }
}
