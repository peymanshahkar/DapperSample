using DarianTablet.Shared.DataModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DarianTablet.Shared.Dto;

namespace DarianTablet.Shared.Repository.Product.Interface
{
    public interface IProductRepository
    {
        Task<List<ProductBrandDto>> GetAllProductBrand();
        Task<List<ProductGroupDto>> GetAllProductGroup();
        Task<DataModel.Product> GetById(int id);
        Task<DataModel.Product> GetByBarcode(string Barcode);
        Task<List<DataModel.Product>> SearchProductsAsync(string productName, string barcode);
        Task<List<DataModel.Product>> GetAll();
        Task<List<DataModel.Product>> GetTop200();
        Task<int> Add(DataModel.Product product);
        Task<bool> Delete(int id);
        Task<bool> Update(DataModel.Product product);
        Task<bool> UpdateProductPriceAndBalance(ProductPriceAndBalanceDto productDto);
        Task<bool> DecreaseProductBalance(ProductPriceAndBalanceDto productDto);

		Task<bool> InsertProductIntegeration(ProductIntegerationDto productDto);
        Task<bool> UpdateProductIntegeration(ProductIntegerationDto productDto);
        Task<bool> EnableDisableOnlineSale(string Barcode, bool IsActive);
        Task<string> GetNewCode();
        Task<ProductIntegerationDto> GetProductIntegerationByBarcode(string barcode);

        //Task<ProductIntegerationDto> DecreaseProductBalance(ProductIntegerationDto productDto);


	}
}
