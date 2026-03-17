namespace BackendAPI.Model
{
    public class OrderResponse
    {
        public int Id { get; set; }
        public string OrderNumber { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string UserEmail { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public decimal TotalAmount { get; set; }
        public string Currency { get; set; } = "DKK";
        public string Status { get; set; } = string.Empty;
        public string ShippingCity { get; set; } = string.Empty;
    }
}
