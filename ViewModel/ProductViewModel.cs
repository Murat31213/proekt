namespace mur.ViewModels
{
    public class ProductViewModel
    {
        public int ProductId { get; set; }
        public string Article { get; set; }
        public string ProductName { get; set; }
        public string CategoryName { get; set; }
        public string Description { get; set; }
        public string ManufacturerName { get; set; }
        public string SupplierName { get; set; }
        public decimal Price { get; set; }
        public string Unit { get; set; }
        public int StockQuantity { get; set; }
        public int? Discount { get; set; }

        public bool HasDiscount => Discount.HasValue && Discount > 0;
        public decimal FinalPrice => HasDiscount ? Price - (Price * Discount.Value / 100m) : Price;
        public bool IsOutOfStock => StockQuantity <= 0;
        public bool IsHighDiscount => Discount.HasValue && Discount > 15;
    }
}