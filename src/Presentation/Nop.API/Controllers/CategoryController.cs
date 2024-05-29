using System.Net;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using Nop.API.DTOs.Catalog;
using Nop.API.DTOs.Category;
using Nop.Services.Catalog;
using Nop.Services.Media;
using NUglify.Helpers;

namespace Nop.API.Controllers
{
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    [ApiController]

    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _categoryService;
        private readonly IProductService _productService;
        private readonly IPictureService _pictureService;

        public CategoryController(ICategoryService categoryService, IProductService productService, IPictureService pictureService)
        {
            _categoryService = categoryService;
            _productService = productService;
            _pictureService = pictureService;
        }

        [HttpGet("GetCategoryWithProducts")]
        [MapToApiVersion("1.0")]
        public async Task<IActionResult> GetCategoryWithProducts([FromQuery] string name, int pageSize = 15, int pageIndex = 0, string? sortKey = "", bool justAvailableProduct = false)
        {
            // Get categories
            // byname for seo
            var categories = name.ToLower() != "all" ? await _categoryService.GetAllCategoriesByParentCategoryNameAsync(name) : await _categoryService.GetAllCategoriesAsync();

            // Get picture URLs
            var pictureUrls = await _pictureService.GetPicturesUrlsAsync(categories.Where(p => p.PictureId != 0).Select(p => p.PictureId).ToList());

            // Map categories to DTOs
            var categoryDTOs = categories
                .Where(p => p.IncludeInTopMenu)
                .Select(category =>
                {
                    return new CategoryDTO
                    {
                        Id = category.Id,
                        Name = category.Name,
                        DisplayOnHome = category.ShowOnHomepage,
                        ParentCategoryId = category.ParentCategoryId,
                        DisplayOrder = category.DisplayOrder,
                        Picture = pictureUrls.FirstOrDefault(p => p.Key == category.PictureId).Value,
                    };
                });

            // Get products
            var products = await _productService.GetProductsWithCategoryIds(categoryDTOs.Select(p => p.Id).ToList(), pageSize, pageIndex, sortKey, justAvailableProduct, name.ToLower() == "all");

            // Get product images
            var productIds = products.Select(p => p.Id).ToArray();
            var productImages = await _productService.GetProductsImagesIdsAsync(productIds);
            var productCategory = await _categoryService.GetCategoryProductsAsync(productIds);

            List<int> pictureIds = productImages
     .Where(kvp => kvp.Value != null && kvp.Value.Length > 0)
     .Select(kvp => kvp.Value[0])
     .ToList();

            var productvirtualPath = await _pictureService.GetPicturesUrlsAsync(pictureIds);

            // Map products to DTOs
            var productDtos = products.Select(product =>
            {
                var categoryName = productCategory.FirstOrDefault(p => p.Key == product.Id).Value;
                var pictureUrl = "";


                var pictureKey = productImages.FirstOrDefault(p => p.Key == product.Id);
                if (pictureKey.Value != null)
                {

                    var pictureEntry = productvirtualPath.FirstOrDefault(x => x.Key == pictureKey.Value.FirstOrDefault());
                    pictureUrl = pictureEntry.Value;
                }

                return new ProductDTO
                {
                    Id = product.Id,
                    Name = product.Name,
                    CategoryName = categoryName,
                    ApprovedRatingSum = product.ApprovedRatingSum,
                    ShortDescription = product.ShortDescription,
                    OldPrice = product.OldPrice.ToString("N0"),
                    Price = product.Price.ToString("N0"),
                    HasDiscount = product.OldPrice > product.Price,
                    DiscountPercent = (product.OldPrice > product.Price) ? (((product.OldPrice - product.Price) / product.OldPrice) * 100).ToString("N0") + "%" : "0%",
                    PictureUrl = pictureUrl,
                    Quantity = product.StockQuantity
                };
            });

            // Create response data
            var data = new CategoryProductsDTO
            {
                Categories = categoryDTOs.ToList(),
                Products = productDtos.ToList()
            };

            // Create and return the response
            var response = new PageResponseBase<CategoryProductsDTO>
            {
                TotalCount = products.TotalCount,
                PageIndex = products.PageIndex,
                PageSize = products.PageSize,
                TotalPage = products.TotalPages,
                Succeeded = true,
                Data = data,
                Code = HttpStatusCode.OK,
            };

            return Ok(response);
        }



    }
}