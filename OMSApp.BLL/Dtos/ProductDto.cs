namespace OMSApp.BLL.Dtos
{
 public record ProductDto: BaseDto
    {
        public string Name { get; init; }
        public string Description { get; init; }
        public decimal Price { get; init; }
        public int StockQuantity { get; init; }
    }
}
