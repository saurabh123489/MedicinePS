using MedicineApi.Models;
using MedicineApi.Repositories;

namespace MedicineApi.Services
{
    public class MedicineService : IMedicineService
    {
        private readonly IMedicineRepository _repository;
        private readonly ILogger<MedicineService> _logger;

        public MedicineService(IMedicineRepository repository, ILogger<MedicineService> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public IEnumerable<Medicine> GetAllMedicines()
        {
            _logger.LogInformation("Fetching all medicines.");
            return _repository.GetAll();
        }

        public Medicine? GetMedicineByName(string name)
        {
            _logger.LogInformation($"Fetching medicine by name: {name}");
            return _repository.GetByName(name);
        }

        public void AddMedicine(Medicine medicine)
        {
            _logger.LogInformation($"Adding new medicine: {medicine.FullName}");
            _repository.Add(medicine);
        }

        public void UpdateMedicine(Medicine medicine)
        {
            _logger.LogInformation($"Updating medicine: {medicine.FullName}");
            _repository.Update(medicine);
        }

        public void DeleteMedicine(string name)
        {
            _logger.LogInformation($"Deleting medicine: {name}");
            _repository.Delete(name);
        }
    }
}
