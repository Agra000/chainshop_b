namespace chainshop_b.Model.Dto.Response
{
    public class OrderSummaryItemResponse
    {
        public string name { get; set; } = null!;
        public string? image { get; set; }
    }

    public class GetOrderResponse
    {
        public Guid Id { get; set; }
        public string orderCode { get; set; } = null!;
        public string status { get; set; } = null!;
        public double totalIdr { get; set; }
        public string paymentMethod { get; set; } = null!;
        public string? buyerName { get; set; }
        public string? shopName { get; set; }
        public int itemCount { get; set; }
        public string? firstItemImage { get; set; }
        public string? trackingNumber { get; set; }
        public string createdAt { get; set; } = null!;
        // tanggal saat order selesai / di-refund / dibatalkan (pertama kali masuk history)
        public string? archivedAt { get; set; }
        public int refundCount { get; set; }
        // order completed + dana escrow sudah dilepas ke seller -> buyer boleh memberi rating
        public bool isReviewable { get; set; }
        // jumlah baris barang yang belum diberi rating
        public int unreviewedCount { get; set; }
        // ringkasan produk di dalam order (untuk thumbnail & pencarian nama produk)
        public List<OrderSummaryItemResponse> items { get; set; } = new();
    }
}
