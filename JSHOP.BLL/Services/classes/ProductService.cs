
using JSHOP.BLL.Common.Results;
using JSHOP.BLL.Services.Interfaces;
using JSHOP.DAL.Dto.Request;
using JSHOP.DAL.Dto.Response;
using JSHOP.DAL.Models;
using JSHOP.DAL.Repository;
using Mapster;
using System.Linq.Expressions;

namespace JSHOP.BLL.Services.classes
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;
        private readonly IFileService _fileService;

        public ProductService(
            IProductRepository productRepository,
            IFileService fileService)
        {
            _productRepository = productRepository;
            _fileService = fileService;
        }

        public async Task<Result<ProductResponse>> CreateProduct(ProductRequest request)
        {
            if (request.MainImage is null || request.MainImage.Length == 0)
            {
                return Result<ProductResponse>.Failure(
                    new Error(
                        "MAIN_IMAGE_REQUIRED",
                        "Main image is required."
                    )
                );
            }

            var uploadResult = await _fileService.UploadAsync(request.MainImage);

            if (!uploadResult.IsSuccess)
            {
                return Result<ProductResponse>.Failure(
                    new Error(
                        "MAIN_IMAGE_UPLOAD_FAILED",
                        "Failed to upload main image."
                    )
                );
            }

            var product = request.Adapt<Product>();

            product.MainImage = uploadResult.Data!;

            await _productRepository.CreateAsync(product);

            return Result<ProductResponse>.Success(
                product.Adapt<ProductResponse>()
            );
        }

        public async Task<Result<List<ProductResponse>>> GetAllProducts()
        {
            var products = await _productRepository.GetAllAsync(
                new string[]
                {
                    nameof(Product.Translations),
                    nameof(Product.Category)
                }
            );

            var response = products.Adapt<List<ProductResponse>>();

            return Result<List<ProductResponse>>.Success(response);
        }

        public async Task<Result<ProductResponse>> GetProduct(
            Expression<Func<Product, bool>> filter)
        {
            var product = await _productRepository.GetOne(
                filter,
                new[]
                {
                    nameof(Product.Translations),
                    nameof(Product.Category)
                }
            );

            if (product == null)
            {
                return Result<ProductResponse>.Failure(
                    new Error(
                        "PRODUCT_NOT_FOUND",
                        "The requested product was not found."
                    )
                );
            }

            var response = product.Adapt<ProductResponse>();

            return Result<ProductResponse>.Success(response);
        }

        public async Task<Result> DeleteProduct(int id)
        {
            var product = await _productRepository.GetOne(
                p => p.Id == id
            );

            if (product == null)
            {
                return Result.Failure(
                    new Error(
                        "PRODUCT_NOT_FOUND",
                        "The requested product was not found."
                    )
                );
            }

            var isDeleted = await _productRepository.DeleteAsync(product);

            if (!isDeleted)
            {
                return Result.Failure(
                    new Error(
                        "PRODUCT_DELETE_FAILED",
                        "The product could not be deleted."
                    )
                );
            }

            return Result.Success();
        }
    }
}
