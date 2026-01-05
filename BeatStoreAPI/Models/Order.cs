namespace BeatStoreAPI.Models
{
    public class Order
    {
        public int Id { get; set; }
        public decimal TotalAmount { get; set; }
        public string PaymentStatus { get; set; }
        public string PaymentProvider { get; set; }
        public string PaymentID { get; set; }
    }
}
