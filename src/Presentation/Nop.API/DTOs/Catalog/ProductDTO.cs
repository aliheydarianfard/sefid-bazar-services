namespace Nop.API.DTOs.Catalog
{
    public class ProductDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string CategoryName { get; set; }
        public string ShortDescription { get; set; }
        public string Price { get; set; }
        public string OldPrice { get; set; }
        public string DiscountPercent { get; set; }
        public bool HasDiscount { get; set; }
        public double ApprovedRatingSum { get; set; }
        public string PictureUrl { get; set; }
        public int Quantity { get; set; }

    }
}
