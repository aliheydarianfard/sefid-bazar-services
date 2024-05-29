using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Amazon.S3.Transfer;
using Amazon.S3;
using Microsoft.AspNetCore.Mvc;
using Nop.API.DTOs.Catalog;
using Nop.Core;
using Nop.Core.Domain.Catalog;
using Nop.Core.Domain.Customers;
using Nop.Core.Domain.Media;
using Nop.Core.Domain.Vendors;
using Nop.Core.Rss;
using Nop.Services.Catalog;
using Nop.Services.Common;
using Nop.Services.Localization;
using Nop.Services.Logging;
using Nop.Services.Media;
using Nop.Services.Security;
using Nop.Services.Seo;
using Nop.Services.Stores;
using Nop.Services.Vendors;
using Nop.Web.Framework;
using Nop.Web.Framework.Mvc;
using Nop.Web.Framework.Mvc.Filters;
using Nop.Web.Framework.Mvc.Routing;
using Amazon;
using Amazon.S3.Model;
using System.Reflection;
using DocumentFormat.OpenXml.EMMA;
using Nop.Services.Plugins;
using Nop.API.DTOs.Category;
using System.Net;
using Microsoft.AspNetCore.Authorization;
using System.Net.NetworkInformation;
using Nop.Core.Caching;
using Microsoft.Extensions.Azure;



namespace Nop.API.Controllers
{
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    [ApiController]

    public class CatalogController : ControllerBase
    {
        #region Fields
        private readonly IAclService _aclService;
        private readonly ICategoryService _categoryService;
        private readonly IProductService _productService;
        private readonly IStoreMappingService _storeMappingService;
        private readonly IPictureService _pictureService;
        private readonly IStaticCacheManager _staticCacheManager;
        private readonly IManufacturerService _manufacturerService;


        #endregion

        #region Ctor

        public CatalogController(
            IAclService aclService,
            ICategoryService categoryService,
            IProductService productService,
            IStoreMappingService storeMappingService,
            IPictureService pictureService,
            IStaticCacheManager staticCacheManager,
            IManufacturerService manufacturerService)
        {

            _aclService = aclService;
            _categoryService = categoryService;
            _productService = productService;
            _storeMappingService = storeMappingService;
            _pictureService = pictureService;
            _staticCacheManager = staticCacheManager;
            _manufacturerService = manufacturerService;
        }

        #endregion

        //        [HttpGet]
        //        [MapToApiVersion("1.0")]
        //        public async Task<IActionResult> Get()
        //        {
        //            // Fetching categories, pictures, and product counts in parallel
        //            var categoriesTask = _categoryService.GetAllCategoriesAsync();
        //            var picturesTask = _pictureService.GetPicturesUrlsAsync(categoriesTask.Result.Select(p => p.PictureId).ToList());
        //            var productCountsTask = _productService.GetNumberOfProductsInEachParentCategoryAsync(categoriesTask.Result.Select(p => p.Id).ToList());

        //            await Task.WhenAll(categoriesTask, picturesTask, productCountsTask);

        //            var categories = await categoriesTask;
        //            var pictureUrls = await picturesTask;
        //            var productsInCategory = await productCountsTask;

        //            // Fetching products displayed on homepage
        //            var productsTask = _productService.GetAllProductsDisplayedOnHomepageAsync();
        //            var productIds = productsTask.Result.Select(p => p.Id);
        //            var productImagesTask = _productService.GetProductsImagesIdsAsync(productIds.ToArray());
        //            var productCategoryTask = _categoryService.GetCategoryProductsAsync(productIds.ToArray());
        //            var pImg = await _productService.GetProductsImagesIdsAsync(productIds.ToArray());
        //            List<int> pictureIds = pImg
        //.Where(kvp => kvp.Value != null && kvp.Value.Length > 0)
        //.Select(kvp => kvp.Value[0])
        //.ToList();

        //            var productvirtualPathTask = _pictureService.GetPicturesUrlsAsync(pictureIds);
        //            await Task.WhenAll(productsTask, productImagesTask, productCategoryTask, productvirtualPathTask);

        //            var products = await productsTask;
        //            var productImages = await productImagesTask;
        //            var productCategory = await productCategoryTask;
        //            var productvirtualPath = await productvirtualPathTask;

        //            // Constructing CategoryDTO objects
        //            var categoryDTOs = categories
        //                .Where(p => p.IncludeInTopMenu)
        //                .OrderBy(p => p.DisplayOrder)
        //                .Select(category =>
        //                {
        //                    var pictureUrl = pictureUrls.FirstOrDefault(p => p.Key == category.PictureId).Value;
        //                    var productCount = productsInCategory.FirstOrDefault(p => p.Key == category.Id).Value;

        //                    return new CategoryDTO
        //                    {
        //                        Id = category.Id,
        //                        Name = category.Name,
        //                        DisplayOnHome = category.ShowOnHomepage,
        //                        ParentCategoryId = category.ParentCategoryId,
        //                        DisplayOrder = category.DisplayOrder,
        //                        Picture = pictureUrl,
        //                        ProductCount = productCount
        //                    };
        //                }).ToList();

        //            // Constructing ProductDTO objects
        //            var productDtos = await products
        //                .WhereAwait(async p => await _aclService.AuthorizeAsync(p) && await _storeMappingService.AuthorizeAsync(p))
        //                .Where(p => _productService.ProductIsAvailable(p) && p.OldPrice != 0 && p.VisibleIndividually && !p.Deleted)

        //                .OrderByDescending(p => ((p.OldPrice - p.Price) / p.OldPrice) * 100)
        //                .Take(15)
        //                .Select(product =>
        //                {
        //                    var categoryName = productCategory.FirstOrDefault(p => p.Key == product.Id).Value;
        //                    var pictureKey = productImages.FirstOrDefault(p => p.Key == product.Id);
        //                    var pictureUrl = pictureKey.Value != null ? productvirtualPath.FirstOrDefault(x => x.Key == pictureKey.Value.FirstOrDefault()).Value : "";

        //                    return new ProductDTO
        //                    {
        //                        Id = product.Id,
        //                        Name = product.Name,
        //                        CategoryName = categoryName,
        //                        ApprovedRatingSum = product.ApprovedRatingSum,
        //                        ShortDescription = product.ShortDescription,
        //                        OldPrice = product.OldPrice.ToString("N0"),
        //                        Price = product.Price.ToString("N0"),
        //                        HasDiscount = product.OldPrice > product.Price,
        //                        DiscountPercent = product.OldPrice > product.Price ? (((product.OldPrice - product.Price) / product.OldPrice) * 100).ToString("N0") + "%" : "0%",
        //                        PictureUrl = pictureUrl
        //                    };
        //                }).ToListAsync();

        //            // Constructing HomePageDTO object
        //            var data = new HomePageDTO
        //            {
        //                Categories = categoryDTOs,
        //                Products = productDtos
        //            };

        //            // Return the response
        //            return Ok(new ResponseBase<HomePageDTO>
        //            {
        //                Succeeded = true,
        //                Data = data,
        //                Code = HttpStatusCode.OK,
        //            });
        //        }
        [HttpGet("GetProducts")]
        [MapToApiVersion("1.0")]
        public async Task<IActionResult> GetProducts()
        {
            var data = await _staticCacheManager.GetAsync(new CacheKey("GetProducts"), async () =>
            {
                var products = await _productService.GetAllProductsDisplayedOnHomepageAsync();
                var productIds = products.Select(p => p.Id);
                var productImages = await _productService.GetProductsImagesIdsAsync(productIds.ToArray());
                var pImg = await _productService.GetProductsImagesIdsAsync(productIds.ToArray());
                var categories = await _categoryService.GetAllCategoriesAsync();
                var productCategory = await _categoryService.GetCategoryProductsAsync(productIds.ToArray());

                List<int> pictureIds = pImg
                        .Where(kvp => kvp.Value != null && kvp.Value.Length > 0)
                       .Select(kvp => kvp.Value[0])
                       .ToList();

                var productvirtualPath = await _pictureService.GetPicturesUrlsAsync(pictureIds);

                var productDtos = await products
                   .WhereAwait(async p => await _aclService.AuthorizeAsync(p) && await _storeMappingService.AuthorizeAsync(p))
                   .Where(p => _productService.ProductIsAvailable(p) && p.OldPrice != 0 && p.VisibleIndividually && !p.Deleted)

                   .OrderByDescending(p => ((p.OldPrice - p.Price) / p.OldPrice) * 100)
                   .Take(15)
                   .Select(product =>
                   {
                       var categoryName = productCategory.FirstOrDefault(p => p.Key == product.Id).Value;
                       var pictureKey = productImages.FirstOrDefault(p => p.Key == product.Id);
                       var pictureUrl = pictureKey.Value != null ? productvirtualPath.FirstOrDefault(x => x.Key == pictureKey.Value.FirstOrDefault()).Value : "";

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
                           DiscountPercent = product.OldPrice > product.Price ? (((product.OldPrice - product.Price) / product.OldPrice) * 100).ToString("N0") + "%" : "0%",
                           PictureUrl = pictureUrl,
                           Quantity = product.StockQuantity
                       };
                   }).ToListAsync();
                return productDtos;
            });




            return Ok(new ResponseBase<List<ProductDTO>>
            {
                Data = data,
                Code = HttpStatusCode.OK,
                Succeeded = true,
            });

        }
        [HttpGet("GetBestSellingProducts")]
        [MapToApiVersion("1.0")]
        public async Task<IActionResult> GetBestSellingProducts()
        {
            var data = await _staticCacheManager.GetAsync(new CacheKey("GetBestSellingProducts"), async () =>
            {


                var products = await _productService.GetBestSellingProducts();
                var productIds = products.Select(p => p.Id);
                var productImages = await _productService.GetProductsImagesIdsAsync(productIds.ToArray());
                var pImg = await _productService.GetProductsImagesIdsAsync(productIds.ToArray());
                var categories = await _categoryService.GetAllCategoriesAsync();
                var productCategory = await _categoryService.GetCategoryProductsAsync(productIds.ToArray());

                List<int> pictureIds = pImg
                        .Where(kvp => kvp.Value != null && kvp.Value.Length > 0)
                       .Select(kvp => kvp.Value[0])
                       .ToList();

                var productvirtualPath = await _pictureService.GetPicturesUrlsAsync(pictureIds);

                var productDtos = await products
                   .Select(product =>
                   {
                       var categoryName = productCategory.FirstOrDefault(p => p.Key == product.Id).Value;
                       var pictureKey = productImages.FirstOrDefault(p => p.Key == product.Id);
                       var pictureUrl = pictureKey.Value != null ? productvirtualPath.FirstOrDefault(x => x.Key == pictureKey.Value.FirstOrDefault()).Value : "";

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
                           DiscountPercent = product.OldPrice > product.Price ? (((product.OldPrice - product.Price) / product.OldPrice) * 100).ToString("N0") + "%" : "0%",
                           PictureUrl = pictureUrl,
                           Quantity = product.StockQuantity
                       };
                   }).ToListAsync();
                return productDtos;


            });


            return Ok(new ResponseBase<List<ProductDTO>>
            {
                Data = data,
                Code = HttpStatusCode.OK,
                Succeeded = true,
            });

        }
        [HttpGet("GetCategories")]
        [MapToApiVersion("1.0")]
        public async Task<IActionResult> GetCategories()
        {
            var data = await _staticCacheManager.GetAsync(new CacheKey("GetCategories"), async () =>
            {

                var categories = await _categoryService.GetAllCategoriesAsync();
                var pictureUrls = await _pictureService.GetPicturesUrlsAsync(categories.Select(p => p.PictureId).ToList());
                var categoryDTOs = categories
                       .Where(p => p.IncludeInTopMenu)
                       .OrderBy(p => p.DisplayOrder)
                       .Select(category =>
                       {
                           var pictureUrl = pictureUrls.FirstOrDefault(p => p.Key == category.PictureId).Value;

                           return new CategoryDTO
                           {
                               Id = category.Id,
                               Name = category.Name,
                               DisplayOnHome = category.ShowOnHomepage,
                               ParentCategoryId = category.ParentCategoryId,
                               DisplayOrder = category.DisplayOrder,
                               Picture = pictureUrl,


                           };
                       }).ToList();
                return categoryDTOs;


            });



            return Ok(new ResponseBase<IList<CategoryDTO>>
            {
                Code = HttpStatusCode.OK,
                Data = data,
                Succeeded = true,
                Message = "",
            });
        }
        [HttpGet("GetManufacturers")]
        [MapToApiVersion("1.0")]
        public async Task<IActionResult> GetManufacturers()
        {
            var data = await _staticCacheManager.GetAsync(new CacheKey("GetManufacturers"), async () =>
            {
                var manufacturer = await _manufacturerService.GetAllManufacturersAsync();


                var pictureUrls = await _pictureService.GetPicturesUrlsAsync(manufacturer.Select(p => p.PictureId).ToList());

                var manufacturerDTOs = manufacturer
                        .Where(p => p.Published && !p.Deleted)
                       .OrderBy(p => p.DisplayOrder)
                       .Select(mnf =>
                       {
                           var pictureUrl = pictureUrls.FirstOrDefault(p => p.Key == mnf.PictureId).Value;

                           return new ManufacturerDTO
                           {
                               Id = mnf.Id,
                               Name = mnf.Name,
                               DisplayOrder = mnf.DisplayOrder,
                               PictureUrl = pictureUrl,


                           };
                       }).ToList();
                return manufacturerDTOs;


            });



            return Ok(new ResponseBase<IList<ManufacturerDTO>>
            {
                Code = HttpStatusCode.OK,
                Data = data,
                Succeeded = true,
                Message = "",
            });
        }
        [HttpGet("Search")]
        [MapToApiVersion("1.0")]
        public async Task<IActionResult> Search([FromQuery] string value)
        {
            var products = await _productService.SearchProductsAsync(value);
            var categories = await _categoryService.SearchCategoriesByNameAsync(value);

            var items = new List<SearchResultDTO>();

            items.AddRange(categories.Select(c => new SearchResultDTO
            {
                Id = c.Id,
                Name = c.Name,
                IsCategory = true
            }));

            items.AddRange(products.Select(p => new SearchResultDTO
            {
                Id = p.Id,
                Name = p.Name,
                IsCategory = false
            }));

            return Ok(new ResponseBase<List<SearchResultDTO>>
            {
                Code = HttpStatusCode.OK,
                Data = items,
                Succeeded = true
            });
        }



    }
}

