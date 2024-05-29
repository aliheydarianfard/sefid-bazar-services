using Nop.API.DTOs.Catalog;

namespace Nop.API.DTOs.Category
{
    public class CategoryProductsDTO
    {
        public IList<CategoryDTO> Categories { get; set; }
        public IList<ProductDTO> Products { get; set; }

    }
}
