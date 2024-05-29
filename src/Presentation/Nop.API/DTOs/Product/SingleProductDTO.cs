using Nop.Core.Domain.Catalog;

namespace Nop.API.DTOs.Product
{
    public class SingleProductDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string ShortDescription { get; set; }
        public string FullDescription { get; set; }
        public string CategoryName { get; set; }
        public string Price { get; set; }
        public string OldPrice { get; set; }
        public bool HasDiscount { get; set; }

        public string DiscountPercent { get; set; }

        public int CategoryId { get; set; }
        public decimal Rating { get; set; }
        public int Quantity { get; set; }
        public IList<string> Pictures { get; set; }
        public IDictionary<string, string> Attributes { get; set; }
        public IList<ProductReview> Reviews { get; set; }
    }
    public class ReviewDTO
    {
        public string CustomerName { get; set; }
        public string Title { get; set; }
        public string ReviewText { get; set; }
        public decimal Rating { get; set; }
        public DateTime CreateDate { get; set; }
    }
}
