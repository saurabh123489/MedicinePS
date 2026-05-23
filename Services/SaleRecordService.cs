using MedicineApi.Models;
using MedicineApi.Repositories;

namespace MedicineApi.Services
{
    public interface ISaleRecordService
    {
        IEnumerable<SaleRecord> GetAllSaleRecords();
        SaleRecord? GetSaleRecordById(Guid id);
        void AddSaleRecord(SaleRecord saleRecord);
        void DeleteSaleRecord(Guid id);
    }

    public class SaleRecordService : ISaleRecordService
    {
        private readonly ISaleRecordRepository _repository;
        private readonly ILogger<SaleRecordService> _logger;

        public SaleRecordService(ISaleRecordRepository repository, ILogger<SaleRecordService> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public IEnumerable<SaleRecord> GetAllSaleRecords()
        {
            _logger.LogInformation("Fetching all sale records.");
            return _repository.GetAll();
        }

        public SaleRecord? GetSaleRecordById(Guid id)
        {
            _logger.LogInformation($"Fetching sale record by id: {id}");
            return _repository.GetById(id);
        }

        public void AddSaleRecord(SaleRecord saleRecord)
        {
            _logger.LogInformation($"Adding new sale record for medicine: {saleRecord.MedicineName}");
            _repository.Add(saleRecord);
        }

        public void DeleteSaleRecord(Guid id)
        {
            _logger.LogInformation($"Deleting sale record: {id}");
            _repository.Delete(id);
        }
    }
}
