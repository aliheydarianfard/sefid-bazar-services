namespace Nop.API.DTOs.Catalog
{
    using Nop.Core.Domain.Media;
    public class CategoryDTO
    {
        public int Id{ get; set; }
        public string Name { get; set; }
        public bool DisplayOnHome { get; set; }
        public int ParentCategoryId { get; set; }
        public int DisplayOrder { get; set; }
        public string Picture { get; set; }
    }
}
