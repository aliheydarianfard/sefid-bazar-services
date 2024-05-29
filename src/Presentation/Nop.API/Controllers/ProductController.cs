using System.Net;
using Irony.Parsing;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using Nop.API.DTOs.Catalog;
using Nop.API.DTOs.Category;
using Nop.API.DTOs.Product;
using Nop.Core;
using Nop.Core.Configuration;
using Nop.Core.Domain.Vendors;
using Nop.Core.Infrastructure;
using Nop.Services.Catalog;
using Nop.Services.Customers;
using Nop.Services.ExportImport;
using Nop.Services.Media;
using Nop.Services.Security;

namespace Nop.API.Controllers
{
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    [ApiController]

    public class ProductController : ControllerBase
    {
        #region Fields
        private readonly ICategoryService _categoryService;
        private readonly IProductService _productService;
        private readonly IPictureService _pictureService;
        private readonly IPermissionService _permissionService;
        private readonly IImportManager _importManager;
        private readonly ICustomerService _customerService;
        private readonly ICurrentCustomer _currentCustomer;
        #endregion
        public ProductController(ICategoryService categoryService, IProductService productService, IPictureService pictureService, IPermissionService permissionService, IImportManager importManager, ICustomerService customerService, ICurrentCustomer currentCustomer)
        {
            _categoryService = categoryService;
            _productService = productService;
            _pictureService = pictureService;
            _permissionService = permissionService;
            _importManager = importManager;
            _customerService = customerService;
            _currentCustomer = currentCustomer;
        }

        #region Methods
        [HttpGet("GetProduct")]
        [MapToApiVersion("1.0")]

        public async Task<IActionResult> GetProduct([FromQuery] int Id)
        {
            var product = await _productService.GetProductByIdAsync(Id);
            var pictures = await _pictureService.GetPicturesByProductIdAsync(product.Id);
            var reviews = await _productService.GetAllProductReviewsAsync(productId: product.Id);
            var productCategory = await _categoryService.GetCategoryProductsAsync(new[] { product.Id });
            var appSettings = Singleton<AppSettings>.Instance;
            var data = new SingleProductDTO
            {
                Id = product.Id,
                Name = product.Name,
                ShortDescription = product.ShortDescription,
                Price = product.Price.ToString("N0"),
                OldPrice = product.OldPrice.ToString("N0"),
                HasDiscount = product.OldPrice > product.Price,
                DiscountPercent = product.OldPrice > product.Price ? (((product.OldPrice - product.Price) / product.OldPrice) * 100).ToString("N0") + "%" : "0%",
                FullDescription = product.FullDescription,
                CategoryName = productCategory.Where(p => p.Key == product.Id).FirstOrDefault().Value,
                Pictures = pictures.Select(p => appSettings.Get<CloudStorage>().EndPoint + "/" + p.VirtualPath).ToList(),
                Rating = product.ApprovedRatingSum,
                Reviews = reviews,
                Quantity = product.StockQuantity
            };
            return Ok(
               new ResponseBase<SingleProductDTO>
               {
                   Succeeded = true,
                   Data = data,
                   Code = HttpStatusCode.OK,
               }
               );

        }
        [HttpPost("UpdateProductsFromJsonFile")]
        [MapToApiVersion("1.0")]
        [Authorize]
        public async Task<IActionResult> UpdateProductsFromJsonFile(IFormFile jsonFile)
        {
            try
            {

                var customer = await _customerService.GetCustomerByGuidAsync(new Guid(_currentCustomer.Guid));

                if (await _customerService.isAdmin(customer.Id))
                {


                    if (jsonFile != null && jsonFile.Length > 0)
                    {
                     var products=   await _importManager.UpdateProductsFromJsonFile(jsonFile.OpenReadStream());
                        return Ok(products);
                    }
                    else
                    {
                        return BadRequest();
                    }
                }
                else
                {
                    return Forbid();
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }





        }
        [HttpPost("AddProductsFromJsonFile")]
        [MapToApiVersion("1.0")]
        [Authorize]
        public async Task<IActionResult> AddProductsFromJsonFile(IFormFile jsonFile)
        {
            try
            {

                var customer = await _customerService.GetCustomerByGuidAsync(new Guid(_currentCustomer.Guid));

                if (await _customerService.isAdmin(customer.Id))
                {


                    if (jsonFile != null && jsonFile.Length > 0)
                    {
                        var a = await _importManager.AddProductsFromJsonFile(jsonFile.OpenReadStream());
                        return Ok(a);
                    }
                    else
                    {
                        return BadRequest();
                    }
                }
                else
                {
                    return Forbid();
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }





        }

        [HttpGet("GetProductByManufacture")]
        [MapToApiVersion("1.0")]
        public async Task<IActionResult> GetProductByManufacture([FromQuery] int id, string name, int pageSize = 15, int pageIndex = 0, string? sortKey = "", bool justAvailableProduct = false)
        {
            // Get categories

            var categories = await _categoryService.GetAllCategoriesByManufacture(id);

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
            var products = await _productService.GetProductsWithCategoryIds(categoryDTOs.Select(p => p.Id).ToList(), pageSize, pageIndex, sortKey, justAvailableProduct, name.ToLower() == "all", id);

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
        #endregion



    }
}
