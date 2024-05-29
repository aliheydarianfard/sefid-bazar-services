
namespace Nop.API.DTOs.Catalog
{
    public class HomePageDTO
    {
        public IList<CategoryDTO> Categories { get; set; }
        public IList<ProductDTO> Products{ get; set; }
    }
}
