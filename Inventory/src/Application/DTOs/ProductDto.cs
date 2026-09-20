namespace Inventory.Application.DTOs
{
    internal class ProductDto
    {
        public int Id { get; set; }

        public string ProductName { get; set; }

        public string CreatedBy { get; set; }

        public DateTime CreaeCreatedOn { get; set; }

        public string ModifiedBy { get; set; }

        public DateTime ModifiedOn { get; set; }
    }
}
