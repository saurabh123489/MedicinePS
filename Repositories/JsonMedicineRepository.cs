using MedicineApi.Models;
using Newtonsoft.Json;

namespace MedicineApi.Repositories
{
    public class JsonMedicineRepository : IMedicineRepository
    {
        private readonly string _filePath = "medicines.json";
        private readonly ILogger<JsonMedicineRepository> _logger;

        public JsonMedicineRepository(ILogger<JsonMedicineRepository> logger)
        {
            _logger = logger;
        }

        public IEnumerable<Medicine> GetAll()
        {
            try
            {
                _logger.LogInformation("Attempting to read all medicines from JSON file.");
                if (!File.Exists(_filePath))
                    return new List<Medicine>();
                var json = File.ReadAllText(_filePath);
                return JsonConvert.DeserializeObject<List<Medicine>>(json) ?? new List<Medicine>();
            }
            catch (IOException ex)
            {
                _logger.LogError(ex, "IO error while reading medicines data.");
                throw new ApplicationException("Error reading medicines data.", ex);
            }
            catch (JsonException ex)
            {
                _logger.LogWarning(ex, "JSON parsing error in medicines data.");
                throw new ApplicationException("Error parsing medicines data.", ex);
            }
        }

        public Medicine? GetByName(string name)
        {
            return GetAll().FirstOrDefault(m => m.FullName.Equals(name, StringComparison.OrdinalIgnoreCase));
        }

        public void Add(Medicine medicine)
        {
            var medicines = GetAll().ToList();
            medicines.Add(medicine);
            SaveAll(medicines);
        }

        public void Update(Medicine medicine)
        {
            var medicines = GetAll().ToList();
            var index = medicines.FindIndex(m => m.FullName.Equals(medicine.FullName, StringComparison.OrdinalIgnoreCase));
            if (index >= 0)
            {
                medicines[index] = medicine;
                SaveAll(medicines);
            }
        }

        public void Delete(string name)
        {
            var medicines = GetAll().ToList();
            medicines.RemoveAll(m => m.FullName.Equals(name, StringComparison.OrdinalIgnoreCase));
            SaveAll(medicines);
        }

        private void SaveAll(List<Medicine> medicines)
        {
            try
            {
                var json = JsonConvert.SerializeObject(medicines, Formatting.Indented);
                File.WriteAllText(_filePath, json);
                _logger.LogInformation("Medicines data saved to JSON file.");
            }
            catch (IOException ex)
            {
                _logger.LogError(ex, "IO error while saving medicines data.");
                throw new ApplicationException("Error saving medicines data.", ex);
            }
        }
    }
}
