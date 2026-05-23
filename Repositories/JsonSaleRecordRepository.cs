using MedicineApi.Models;
using Newtonsoft.Json;

namespace MedicineApi.Repositories
{
    public class JsonSaleRecordRepository : ISaleRecordRepository
    {
        private readonly string _filePath = "salerecords.json";
        private readonly ILogger<JsonSaleRecordRepository> _logger;

        public JsonSaleRecordRepository(ILogger<JsonSaleRecordRepository> logger)
        {
            _logger = logger;
        }

        public IEnumerable<SaleRecord> GetAll()
        {
            try
            {
                _logger.LogInformation("Reading all sale records from JSON file.");
                if (!File.Exists(_filePath))
                    return new List<SaleRecord>();
                var json = File.ReadAllText(_filePath);
                return JsonConvert.DeserializeObject<List<SaleRecord>>(json) ?? new List<SaleRecord>();
            }
            catch (IOException ex)
            {
                _logger.LogError(ex, "IO error while reading sale records data.");
                throw new ApplicationException("Error reading sale records data.", ex);
            }
            catch (JsonException ex)
            {
                _logger.LogWarning(ex, "JSON parsing error in sale records data.");
                throw new ApplicationException("Error parsing sale records data.", ex);
            }
        }

        public SaleRecord? GetById(Guid id)
        {
            return GetAll().FirstOrDefault(s => s.Id == id);
        }

        public void Add(SaleRecord saleRecord)
        {
            var records = GetAll().ToList();
            records.Add(saleRecord);
            SaveAll(records);
        }

        public void Delete(Guid id)
        {
            var records = GetAll().ToList();
            records.RemoveAll(s => s.Id == id);
            SaveAll(records);
        }

        private void SaveAll(List<SaleRecord> records)
        {
            try
            {
                var json = JsonConvert.SerializeObject(records, Formatting.Indented);
                File.WriteAllText(_filePath, json);
                _logger.LogInformation("Sale records data saved to JSON file.");
            }
            catch (IOException ex)
            {
                _logger.LogError(ex, "IO error while saving sale records data.");
                throw new ApplicationException("Error saving sale records data.", ex);
            }
        }
    }
}
