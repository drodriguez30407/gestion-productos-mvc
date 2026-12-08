namespace ProductDB.DTOs
{
    public class ProductCreationRequestDto
    {
        public string ProductName { get; set; }
        public string Description { get; set; }
        public decimal? Rating { get; set; }

        public decimal UnitPrice { get; set; }
        public int UnitsInStock { get; set; }

        public int? CategoryId { get; set; }
        public NewCategoryDto NewCategory { get; set; }

        public int? SupplierId { get; set; }
        public NewSupplierDto NewSupplier { get; set; }
    }

    public class NewCategoryDto
    {
        public string CategoryName { get; set; }
        public string Description { get; set; }
    }

    public class NewSupplierDto
    {
        public string SupplierName { get; set; }
        public string ContactName { get; set; }
        public string ContactTitle { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string Country { get; set; }
    }
}