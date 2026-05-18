namespace ContoPro_kliensterv_strukturaltan.Models
{
    public sealed class HotcakesOrderDetailsResponseDto
    {
        public HotcakesOrderDetailsDto? Content { get; set; }
    }

    public sealed class HotcakesOrderDetailsDto
    {
        public string Bvin { get; set; } = string.Empty;
        public string UserEmail { get; set; } = string.Empty;
        public HotcakesAddressDto? BillingAddress { get; set; }
        public List<HotcakesOrderItemDto> Items { get; set; } = new();

        //public float GrandTotal { get; set; }
    }

    public sealed class HotcakesAddressDto
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Company { get; set; } = string.Empty;
    }

    public sealed class HotcakesOrderItemDto
    {
        public string ProductId { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public string ProductSku { get; set; } = string.Empty;
        public int Quantity { get; set; }
    }
}