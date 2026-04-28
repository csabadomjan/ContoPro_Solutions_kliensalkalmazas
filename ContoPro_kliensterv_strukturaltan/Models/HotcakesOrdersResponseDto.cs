namespace ContoPro_kliensterv_strukturaltan.Models
{
    public sealed class HotcakesOrdersResponseDto
    {
        public List<HotcakesOrderSummaryDto> Content { get; set; } = new();
    }

    public sealed class HotcakesOrderSummaryDto
    {
        public string Bvin { get; set; } = string.Empty;
    }
}