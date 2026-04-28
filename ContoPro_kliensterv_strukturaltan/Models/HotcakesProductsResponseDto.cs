namespace ContoPro_kliensterv_strukturaltan.Models
{
    public sealed class HotcakesProductsResponseDto
    {
        public HotcakesProductsContentDto? Content { get; set; }
    }

    public sealed class HotcakesProductsContentDto
    {
        public List<HotcakesProductDto> Products { get; set; } = new();
    }

    public sealed class HotcakesProductDto
    {
        public string Bvin { get; set; } = string.Empty;
        public string Sku { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public string ProductTypeId { get; set; } = string.Empty;
        public decimal SitePrice { get; set; }
    }
}