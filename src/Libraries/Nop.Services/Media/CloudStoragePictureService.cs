using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using Amazon.S3;
using Amazon.S3.Model;
using Amazon.S3.Transfer;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using Nop.Core;
using Nop.Core.Configuration;
using Nop.Core.Domain.Catalog;
using Nop.Core.Domain.Media;
using Nop.Core.Infrastructure;
using Nop.Data;
using Nop.Services.Catalog;
using Nop.Services.Seo;

namespace Nop.Services.Media
{
    public class CloudStoragePictureService : IPictureService
    {
        // This example shows how to use Amazon Simple Storage Service (Amazon S3)
        // to create a new Amazon S3 bucket. The examples uses AWS SDK for .NET 3.5 and
        // .NET 5.0.

        private readonly IAmazonS3 _s3Client;
        private readonly string _buketName;
        private readonly IRepository<Picture> _pictureRepository;
        private readonly INopFileProvider _fileProvider;
        private readonly MediaSettings _mediaSettings;
        private readonly IRepository<ProductPicture> _productPictureRepository;
        private readonly IProductAttributeParser _productAttributeParser;
        private readonly IUrlRecordService _urlRecordService;
        private readonly CloudStorage _cloudStorage;

        public CloudStoragePictureService(IRepository<Picture> pictureRepository, MediaSettings mediaSettings, IRepository<ProductPicture> productPictureRepository, IProductAttributeParser productAttributeParser, INopFileProvider fileProvider, IUrlRecordService urlRecordService)
        {
            _pictureRepository = pictureRepository;

            var appSettings = Singleton<AppSettings>.Instance;
            _cloudStorage = appSettings.Get<CloudStorage>();
            _buketName = _cloudStorage.Buket;

            var awsCredentials = new Amazon.Runtime.BasicAWSCredentials(_cloudStorage.AccessKey, _cloudStorage.SecretKey);
            var config = new AmazonS3Config { ServiceURL = _cloudStorage.EndPoint };


            _s3Client = new AmazonS3Client(awsCredentials, config);
            _mediaSettings = mediaSettings;
            _productPictureRepository = productPictureRepository;
            _productAttributeParser = productAttributeParser;
            _fileProvider = fileProvider;
            _urlRecordService = urlRecordService;
        }

        public Task<byte[]> ConvertSvgToPngAsync(string filePath)
        {
            throw new NotImplementedException();
        }

        public async Task DeletePictureAsync(Picture picture)
        {
            if (picture == null)
                throw new ArgumentNullException(nameof(picture));


            //delete from cloud system
            if (string.IsNullOrEmpty(picture.VirtualPath))
                await DeleteFromCloud(picture.VirtualPath);

            //delete from database
            await _pictureRepository.DeleteAsync(picture);

        }

        public Task<string> GetDefaultPictureUrlAsync(int targetSize = 0, PictureType defaultPictureType = PictureType.Entity, string storeLocation = null)
        {
            //Todo:return defualt storage image address
            var defualtAddress = $"{_cloudStorage.EndPoint}/{_cloudStorage.Buket}/no-media.png";

            return Task.FromResult(defualtAddress);

        }

        public Task<string> GetFileExtensionFromMimeTypeAsync(string mimeType)
        {
            throw new NotImplementedException();
        }

        public Task<PictureBinary> GetPictureBinaryByPictureIdAsync(int pictureId)
        {
            throw new NotImplementedException();
        }

        public async Task<Picture> GetPictureByIdAsync(int pictureId)
        {
            return await _pictureRepository.GetByIdAsync(pictureId, cache => default);
        }

        public string GetPictureContentTypeByFileExtension(string fileExtension)
        {
            throw new NotImplementedException();
        }

        public Task<IPagedList<Picture>> GetPicturesAsync(string virtualPath = "", int pageIndex = 0, int pageSize = int.MaxValue)
        {
            throw new NotImplementedException();
        }

        public async Task<IList<Picture>> GetPicturesByProductIdAsync(int productId, int recordsToReturn = 0)
        {
            if (productId == 0)
                return new List<Picture>();

            var query = from p in _pictureRepository.Table
                        join pp in _productPictureRepository.Table on p.Id equals pp.PictureId
                        orderby pp.DisplayOrder, pp.Id
                        where pp.ProductId == productId
                        select p;

            if (recordsToReturn > 0)
                query = query.Take(recordsToReturn);

            var pics = await query.ToListAsync();

            return pics;
        }

        public async Task<string> GetPictureSeNameAsync(string name)
        {
            return await _urlRecordService.GetSeNameAsync(name, true, false);
        }

        public async Task<string> GetPictureUrlAsync(int pictureId, int targetSize = 0, bool showDefaultPicture = true, string storeLocation = null, PictureType defaultPictureType = PictureType.Entity)
        {
            var picture = _pictureRepository.Table.Where(p => p.Id == pictureId).FirstOrDefault();

            if (picture == null || string.IsNullOrEmpty(picture.VirtualPath))
                return showDefaultPicture ? (await GetDefaultPictureUrlAsync(targetSize, defaultPictureType, storeLocation)) : string.Empty;
            else
            {
                return _cloudStorage.EndPoint + "/" + picture.VirtualPath;
            }
        }

        public async Task<(string Url, Picture Picture)> GetPictureUrlAsync(Picture picture, int targetSize = 0, bool showDefaultPicture = true, string storeLocation = null, PictureType defaultPictureType = PictureType.Entity)
        {
            if (picture == null || string.IsNullOrEmpty(picture.VirtualPath))
                return showDefaultPicture ? (await GetDefaultPictureUrlAsync(targetSize, defaultPictureType, storeLocation), null) : (string.Empty, (Picture)null);
            else
            {
                return (_cloudStorage.EndPoint + "/" + picture.VirtualPath, picture);
            }
        }

        public async Task<Picture> GetProductPictureAsync(Product product, string attributesXml)
        {
            if (product == null)
                throw new ArgumentNullException(nameof(product));

            //first, try to get product attribute combination picture
            var combination = await _productAttributeParser.FindProductAttributeCombinationAsync(product, attributesXml);
            var combinationPicture = await GetPictureByIdAsync(combination?.PictureId ?? 0);
            if (combinationPicture != null)
                return combinationPicture;

            //then, let's see whether we have attribute values with pictures
            var attributePicture = await (await _productAttributeParser.ParseProductAttributeValuesAsync(attributesXml))
                .SelectAwait(async attributeValue => await GetPictureByIdAsync(attributeValue?.PictureId ?? 0))
                .FirstOrDefaultAsync(picture => picture != null);
            if (attributePicture != null)
                return attributePicture;

            //now let's load the default product picture
            var productPicture = (await GetPicturesByProductIdAsync(product.Id, 1)).FirstOrDefault();
            if (productPicture != null)
                return productPicture;

            //finally, let's check whether this product has some parent "grouped" product
            if (product.VisibleIndividually || product.ParentGroupedProductId <= 0)
                return null;

            var parentGroupedProductPicture = (await GetPicturesByProductIdAsync(product.ParentGroupedProductId, 1)).FirstOrDefault();
            return parentGroupedProductPicture;
        }

        public Task<string> GetThumbLocalPathAsync(Picture picture, int targetSize = 0, bool showDefaultPicture = true)
        {
            if(picture.VirtualPath == null)
                return Task.FromResult(string.Empty);
            else
                return Task.FromResult(picture.VirtualPath);
        }

        public Task<Picture> InsertPictureAsync(byte[] pictureBinary, string mimeType, string seoFilename, string altAttribute = null, string titleAttribute = null, bool isNew = true, bool validateBinary = true)
        {
            throw new NotImplementedException();
        }

        public async Task<Picture> InsertPictureAsync(IFormFile formFile, string directory = "")
        {
            var imgExt = new List<string>
            {
                ".bmp",
                ".gif",
                ".webp",
                ".jpeg",
                ".jpg",
                ".jpe",
                ".jfif",
                ".pjpeg",
                ".pjp",
                ".png",
                ".tiff",
                ".tif",
                ".svg"
            } as IReadOnlyCollection<string>;

            var fileName = formFile.FileName;
            //if (string.IsNullOrEmpty(fileName) && !string.IsNullOrEmpty(defaultFileName))
            //    fileName = defaultFileName;

            //remove path (passed in IE)
            fileName = _fileProvider.GetFileName(fileName);

            var contentType = formFile.ContentType;

            var fileExtension = _fileProvider.GetFileExtension(fileName);
            if (!string.IsNullOrEmpty(fileExtension))
                fileExtension = fileExtension.ToLowerInvariant();

            if (imgExt.All(ext => !ext.Equals(fileExtension, StringComparison.CurrentCultureIgnoreCase)))
                return null;

            //https://mimetype.io/all-types/
            if (string.IsNullOrEmpty(contentType))
                contentType = GetPictureContentTypeByFileExtension(fileExtension);

            if (contentType == MimeTypes.ImageSvg && !_mediaSettings.AllowSVGUploads)
                return null;



            var picture = await InsertPictureCloudAsync(formFile, directory);



            return picture;
        }

        public Task<bool> IsStoreInDbAsync()
        {
            return Task.FromResult<bool>(false);
        }

        public Task<byte[]> LoadPictureBinaryAsync(Picture picture)
        {
            return Task.FromResult<byte[]>(Array.Empty<byte>());
        }

        public async Task SetIsStoreInDbAsync(bool isStoreInDb)
        {
            await Task.CompletedTask;

        }

        public async Task<Picture> SetSeoFilenameAsync(int pictureId, string seoFilename)
        {
            var picture = await GetPictureByIdAsync(pictureId);
            if (picture == null)
                throw new ArgumentException("No picture found with the specified id");

            //update if it has been changed
            if (seoFilename != picture.SeoFilename)
            {
                //update picture
                picture = await UpdatePictureAsync(picture.Id,
                    await LoadPictureBinaryAsync(picture),
                    picture.MimeType,
                    seoFilename,
                    picture.AltAttribute,
                    picture.TitleAttribute,
                    true,
                    false);
            }

            return picture;
        }

        public async Task<Picture> UpdatePictureAsync(int pictureId, byte[] pictureBinary, string mimeType, string seoFilename, string altAttribute = null, string titleAttribute = null, bool isNew = true, bool validateBinary = true)
        {
            ///TODO:UPDATE
            return await _pictureRepository.Table.Where(p => p.Id == pictureId).FirstOrDefaultAsync();
        }

        public async Task<Picture> UpdatePictureAsync(Picture picture)
        {
            ///TODO:UPDATE
            return await _pictureRepository.Table.Where(p => p.Id == picture.Id).FirstOrDefaultAsync();
        }



        public Task<byte[]> ValidatePictureAsync(byte[] pictureBinary, string mimeType, string fileName)
        {
            throw new NotImplementedException();
        }

        public async Task<Dictionary<int, string>> GetPicturesUrlsAsync(List<int> Ids)
        {
            return await _pictureRepository.Table
                .Where(p => Ids.Contains(p.Id))
                .ToDictionaryAsync(p => p.Id, p => _cloudStorage.EndPoint + "/" + p.VirtualPath);
        }

        #region Utitlities
        public async Task<string> UploadFileStream(IFormFile file, string fileName, string directory = "")
        {


            try
            {

                if (string.IsNullOrEmpty(directory))
                    fileName = $"{fileName}";
                else
                    fileName = $"{directory}/{fileName}";


                using (var newMemoryStream = new MemoryStream())
                {

                    file.CopyTo(newMemoryStream);
                    var putRequest = new PutObjectRequest
                    {
                        InputStream = newMemoryStream,
                        Key = fileName,
                        BucketName = _buketName,
                        CannedACL = S3CannedACL.PublicRead
                    };

                    putRequest.Metadata.Add("x-amz-meta-title", "someTitle");
                    await _s3Client.PutObjectAsync(putRequest);



                    return $"{_buketName}/{fileName}";
                }

            }
            catch (AmazonS3Exception e)
            {
                throw new Exception($"Error: {e.Message}");

                Console.WriteLine($"Error: {e.Message}");
            }
        }
        public async Task DeleteFromCloud(string objectName)
        {
            try
            {
                // Create the request
                DeleteObjectsRequest request = new()
                {
                    BucketName = _buketName,
                    Objects = new List<KeyVersion> { new KeyVersion() { Key = objectName, VersionId = null } }
                };

                // Submit the request
                DeleteObjectsResponse response = await _s3Client.DeleteObjectsAsync(request);


                Console.WriteLine($"Object {objectName} successfully deleted from {_buketName} bucket");
            }
            catch (AmazonS3Exception amazonS3Exception)
            {
                Console.WriteLine("An AmazonS3Exception was thrown. Exception: " + amazonS3Exception.ToString());
            }
            catch (Exception e)
            {
                Console.WriteLine("Exception: " + e.ToString());
            }

        }
        public virtual async Task<Picture> InsertPictureCloudAsync(IFormFile form, string directory = "")
        {
            try
            {
                var fileName = form.FileName;
                fileName = CommonHelper.EnsureNotNull(fileName);
                fileName = CommonHelper.EnsureMaximumLength(fileName, 20, Path.GetExtension(form.FileName));
                var seoFilename = CommonHelper.EnsureMaximumLength(fileName, 100);

                var virtualPath = await UploadFileStream(form, fileName, directory);

                var picture = new Picture
                {
                    MimeType = fileName,
                    SeoFilename = seoFilename,
                    AltAttribute = "",
                    TitleAttribute = "",
                    IsNew = true,
                    VirtualPath = virtualPath,

                };
                await _pictureRepository.InsertAsync(picture);


                return picture;
            }
            catch (Exception ex)
            {

                throw;
            }



        }


        #endregion
    }
}
