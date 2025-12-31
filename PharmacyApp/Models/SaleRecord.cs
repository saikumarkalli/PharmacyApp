namespace PharmacyApp.Models
{
    public class SaleRecord
    {
        public int MedicineId { get; set; }
        public int QuantitySold { get; set; }
        public DateTime SoldOn { get; set; }
    }
}
