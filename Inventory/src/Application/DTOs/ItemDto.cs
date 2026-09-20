using System.Net.Http.Headers;

namespace Inventory.Application.DTOs
{
    internal class ItemDto
    {
        public int Id { get; set; }

        public int ProductId { get; set; }

        public int Quantity { get; set; }

        public ProductDto ProductDto { get; set; }
    }
}
