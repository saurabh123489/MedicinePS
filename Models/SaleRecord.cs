namespace MedicineApi.Models
{
    public class SaleRecord
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string MedicineName { get; set; }
        public int QuantitySold { get; set; }
        public DateTime SaleDate { get; set; }
        public decimal SalePrice { get; set; }
    }
}
