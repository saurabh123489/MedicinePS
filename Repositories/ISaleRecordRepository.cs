using MedicineApi.Models;

namespace MedicineApi.Repositories
{
    public interface ISaleRecordRepository
    {
        IEnumerable<SaleRecord> GetAll();
        SaleRecord? GetById(Guid id);
        void Add(SaleRecord saleRecord);
        void Delete(Guid id);
    }
}
