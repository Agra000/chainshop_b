namespace chainshop_b.Model.Dto.Request
{
    public class CheckoutRequest
    {
        public Guid AddressId { get; set; }
        public string PaymentMethod { get; set; } = "crypto";
        public double TotalPrice { get; set; }

        // Opsional: jika diisi, checkout langsung produk ini tanpa melalui TrCartItems
        public Guid? ProductId { get; set; }
        public int? Quantity { get; set; }
    }
}
