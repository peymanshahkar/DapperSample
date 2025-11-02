using DarianTablet.Shared.Dto;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DarianTablet.Shared.DataModel;
using Dapper;
using Microsoft.Data;
using Microsoft.Data.SqlClient;


namespace DarianTablet.Shared.Repository.Product
{
	public class ProductRepository : Interface.IProductRepository
	{
	    IDbConnection _dbConnection;
		private string connectionString;
		public ProductRepository(IDbConnection dbConnection)
		{
			_dbConnection = dbConnection;
			connectionString=dbConnection.ConnectionString;
		}
		public async Task<int> Add(DataModel.Product product)
		{
			using (IDbConnection connection = _dbConnection)
			{
				var parameters = new DynamicParameters();
				parameters.Add("@Code", product.Code);
				parameters.Add("@GenericCode", product.GenericCode);
				parameters.Add("@Title", product.Title);
				parameters.Add("@TitleLatin", product.TitleLatin);
				parameters.Add("@ProductGroupId", product.ProductGroupId);
				parameters.Add("@UnitId", product.UnitId);
				parameters.Add("@Barcode", product.Barcode);
				parameters.Add("@TechnicalSpecification", product.TechnicalSpecification);
				parameters.Add("@FeeSale", product.FeeSale);
				parameters.Add("@FeeBuy", product.FeeBuy);
				parameters.Add("@Description", product.Description);
				parameters.Add("@IsService", false);
				parameters.Add("@ProductTypeId", product.ProductTypeId);
				parameters.Add("@IsActive", true);
				parameters.Add("@IsTechnicalPrescription", product.IsTechnicalPrescription);
				parameters.Add("@IsTechnicalOTC", product.IsTechnicalOTC);
				parameters.Add("@CreateDate", DateTime.Now);
				parameters.Add("@CreateUserId", product.CreateUserId);
				//parameters.Add("@UpdateDate", product.UpdateDate);
				//parameters.Add("@UpdateUserId", product.UpdateUserId);
				parameters.Add("@ProductShapeId", product.ProductShapeId);
				//parameters.Add("@M_Id", product.M_Id);
				parameters.Add("@ProductBrandId", product.ProductBrandId);
				parameters.Add("@ProductBalance", product.ProductBalance);
				parameters.Add("@IsActiveBuy", true);
				//parameters.Add("@MinOrderPoint", product.MinOrderPoint);
				//parameters.Add("@MaxOrderPoint", product.MaxOrderPoint);
				//parameters.Add("@MinOrderPointInShelf", product.MinOrderPointInShelf);
				//parameters.Add("@MaxOrderPointInShelf", product.MaxOrderPointInShelf);
				parameters.Add("@DiscountFeeSale", product.DiscountFeeSale);
				parameters.Add("@ProductId", dbType: DbType.Int32, direction: ParameterDirection.Output);
				try
				{
					await connection.ExecuteAsync("sp_Product_Insert", parameters,
						commandType: CommandType.StoredProcedure);
				}
				catch (Exception ex)
				{
					return 0;
				}
				return parameters.Get<int>("@ProductId");


			}
		}

		public async Task<bool> Delete(int id)
		{
			using (IDbConnection connection = _dbConnection)
			{
				var parameters = new DynamicParameters();
				parameters.Add("@ProductId", id);

				var result = await connection.ExecuteAsync("sp_DeleteProduct", parameters, commandType: CommandType.StoredProcedure);
				return result > 0; // اگر حداقل یک ردیف حذف شده باشد  
			}
		}

		public async Task<List<DataModel.Product>> GetAll()
		{
			using (IDbConnection connection = _dbConnection)
			{
				var products = await connection.QueryAsync<DataModel.Product>("sp_GetAllProducts", commandType: CommandType.StoredProcedure);
				return products.ToList();
			}
		}

		public async Task<List<ProductBrandDto>> GetAllProductBrand()
		{
			using (IDbConnection connection = _dbConnection)
			{
				var productbrands = await connection.QueryAsync<ProductBrandDto>(
					"select ProductBrandId,Title From rep.ProductBrand ", commandType: CommandType.Text);
				return productbrands.ToList();
			}
		}

		public async Task<List<ProductGroupDto>> GetAllProductGroup()
		{
			using (IDbConnection connection = _dbConnection)
			{
				var productsgroups = await connection.QueryAsync<ProductGroupDto>(
					"Select ProductGroupId,Title From Rep.ProductGroup Where ParentId IS NULL", commandType: CommandType.Text);
				return productsgroups.ToList();
			}
		}

		public async Task<DataModel.Product> GetByBarcode(string barcode)
		{
			if (!string.IsNullOrEmpty(connectionString))
			{
				_dbConnection = new SqlConnection(connectionString);
			}
			using (IDbConnection connection = _dbConnection)
			{
				var parameters = new DynamicParameters();
				parameters.Add("@Barcode", barcode);

				var product = await connection.QuerySingleOrDefaultAsync<DataModel.Product>("sp_GetProductByBarcode", parameters, commandType: CommandType.StoredProcedure);
				return product;
			}
		}


		public async Task<ProductIntegerationDto> GetProductIntegerationByBarcode(string barcode)
		{
			if (!string.IsNullOrEmpty(connectionString))
			{
				_dbConnection = new SqlConnection(connectionString);
			}
			using (IDbConnection connection = _dbConnection)
			{
				var result = await connection.QuerySingleOrDefaultAsync<ProductIntegerationDto>(
					$"Select TOP(1) Barcode,Price,Discount,Stock From SnappExpress.ProductIntegeration Where barcode='{barcode}'", commandType: CommandType.Text);


				if (result !=null)
				{
					result.IsActiveOnlineSale = true;
					return result;
				}


				return new ProductIntegerationDto();
			}
		}

		public async Task<DataModel.Product> GetById(int id)
		{
			using (IDbConnection connection = _dbConnection)
			{
				var parameters = new DynamicParameters();
				parameters.Add("@ProductId", id);

				var product = await connection.QuerySingleOrDefaultAsync<DataModel.Product>("sp_GetProductById", parameters, commandType: CommandType.StoredProcedure);
				return product;
			}
		}

		public async Task<List<DataModel.Product>> SearchProductsAsync(string productName, string barcode)
		{
			using (var connection = _dbConnection)
			{
				var parameters = new
				{
					ProductName = productName,
					Barcode = barcode
				};
				var products = await connection.QueryAsync<DataModel.Product>("SP_SearchProducts", parameters,
					commandType: CommandType.StoredProcedure);
				return products.ToList();
			}
		}

		public async Task<List<DataModel.Product>> GetTop200()
		{
			using (IDbConnection connection = _dbConnection)
			{
				var products = await connection.QueryAsync<DataModel.Product>("sp_GetTopAllProducts", commandType: CommandType.StoredProcedure);
				return products.ToList();
			}
		}

		public async Task<bool> Update(DataModel.Product product)
		{

			if(!string.IsNullOrEmpty(connectionString))
			{
				_dbConnection=new SqlConnection(connectionString);
			}

			using (IDbConnection connection = _dbConnection)
			{
				var parameters = new DynamicParameters();
				parameters.Add("@ProductId", product.ProductId);
				parameters.Add("@Code", product.Code);
				parameters.Add("@GenericCode", product.GenericCode);
				parameters.Add("@Title", product.Title);
				parameters.Add("@TitleLatin", product.TitleLatin);
				parameters.Add("@ProductGroupId", product.ProductGroupId);
				parameters.Add("@UnitId", product.UnitId);
				parameters.Add("@Barcode", product.Barcode);
				parameters.Add("@TechnicalSpecification", product.TechnicalSpecification);
				parameters.Add("@FeeSale", product.FeeSale);
				parameters.Add("@FeeBuy", product.FeeBuy);
				parameters.Add("@Description", product.Description);
				parameters.Add("@ProductTypeId", product.ProductTypeId);
				parameters.Add("@IsActive", product.IsActive);
				parameters.Add("@UpdateDate", DateTime.Now);
				parameters.Add("@UpdateUserId", product.UpdateUserId);
				parameters.Add("@ProductBrandId", product.ProductBrandId);
				parameters.Add("@ProductBalance", product.ProductBalance);
				parameters.Add("@DiscountFeeSale", product.DiscountFeeSale);

				try
				{
					var result = await connection.ExecuteAsync("sp_Product_Update", parameters, commandType: CommandType.StoredProcedure);
					return true; // اگر حداقل یک ردیف به‌روزرسانی شده باشد  

				}
				catch (Exception ex)
				{
					return false;
				}
			}
		}

		public async Task<bool> UpdateProductPriceAndBalance(ProductPriceAndBalanceDto productDto)
		{
			try
			{
				if (!string.IsNullOrEmpty(connectionString))
				{
					_dbConnection = new SqlConnection(connectionString);
				}
				using (IDbConnection connection = _dbConnection)
				{
					var parameters = new DynamicParameters();
					parameters.Add("@ProductId", productDto.ProductId);
					parameters.Add("@Barcode", productDto.Barcode);
					parameters.Add("@ProductBalance", productDto.ProductBalance);
					parameters.Add("@FeeBuy", productDto.FeeBuy);
					parameters.Add("@FeeSale", productDto.FeeSale);
					parameters.Add("@DiscountFeeSale", productDto.DiscountFeeSale);
					parameters.Add("@OnlineSalePrice", productDto.OnlineSalePrice);
					parameters.Add("@OnlineDiscountPrice", productDto.OnlineDiscountPrice);
					parameters.Add("@OnlineDiscountPercent", productDto.OnlineDiscountPercent);
					parameters.Add("@OnlineSalePriceAfterDiscount", productDto.OnlineSalePriceAfterDiscount);

					try
					{
						// اجرای پروسیجر sp_UpdateProductPriceAndBalance  
						var result = await connection.ExecuteAsync("sp_UpdateProductPriceAndBalance", parameters, commandType: CommandType.StoredProcedure);

						return true; // اگر حداقل یک ردیف به‌روزرسانی شده باشد  
					}
					catch (Exception ex)
					{
						return false;
					}
				}
			}
			catch
			{
				return false;
			}
		}

		public async Task<bool> DecreaseProductBalance(ProductPriceAndBalanceDto productDto)
		{
			try
			{
				if (!string.IsNullOrEmpty(connectionString))
				{
					_dbConnection = new SqlConnection(connectionString);
				}

				using (IDbConnection connection = _dbConnection)
				{
					var parameters = new DynamicParameters();
					parameters.Add("@ProductId", productDto.ProductId);
					parameters.Add("@Barcode", productDto.Barcode);
					parameters.Add("@ProductBalance", productDto.ProductBalance);
					parameters.Add("@FeeBuy", productDto.FeeBuy);

					try
					{
					    await connection.ExecuteAsync("sp_DecreaseProductBalance", parameters, commandType: CommandType.StoredProcedure);
						return true; 
					}
					catch //(Exception ex)
					{
						return false;
					}
				}
			}
			catch
			{
				return false;
			}
		}


		public async Task<string> GetNewCode()
		{
			if (!string.IsNullOrEmpty(connectionString))
			{
				_dbConnection = new SqlConnection(connectionString);
			}
			using (IDbConnection connection = _dbConnection)
			{
				var result = await _dbConnection.ExecuteScalarAsync(@"Select Count(1)+1 As NewCode From Rep.Product");
				return result.ToString();
			}
		}

		public async Task<bool> InsertProductIntegeration(ProductIntegerationDto productDto)
		{
			try
			{
				if (!string.IsNullOrEmpty(connectionString))
				{
					_dbConnection = new SqlConnection(connectionString);
				}

				string sqlcommandText =
				$@"Exec Sp_ProductIntegeration_Insert '{productDto.Barcode}',{productDto.Price},{productDto.Discount},{productDto.Stock},{productDto.Stock},{productDto.Price},1,1 ;
                   Exec Sp_ProductIntegeration_Insert '{productDto.Barcode}',{productDto.Price},{productDto.Discount},{productDto.Stock},{productDto.Stock},{productDto.Price},1,2 ;
                   Exec Sp_ProductIntegeration_Insert '{productDto.Barcode}',{productDto.Price},{productDto.Discount},{productDto.Stock},{productDto.Stock},{productDto.Price},1,3 ;  ";
				using (IDbConnection connection = _dbConnection)
				{
					await connection.ExecuteAsync(sqlcommandText);
				}

				return true;
			}
			catch
			{
				return false;
			}
		}

		public async Task<bool> EnableDisableOnlineSale(string Barcode,bool IsActive)
		{
            try
            {
                if (!string.IsNullOrEmpty(connectionString))
                {
                    _dbConnection = new SqlConnection(connectionString);
                }

				string sqlcommandText = $@"Update SnappExpress.ProductIntegeration
											Set IsActive={IsActive}
											Where Barcode='{Barcode}' ";
                using (IDbConnection connection = _dbConnection)
                {
                    await connection.ExecuteAsync(sqlcommandText);
                }

                return true;
            }
            catch
            {
                return false;
            }
        }

		public async Task<bool> UpdateProductIntegeration(ProductIntegerationDto productDto)
		{
			try
			{
				if (!string.IsNullOrEmpty(connectionString))
				{
					_dbConnection = new SqlConnection(connectionString);
				}
				string sqlcommandText =
				$@" Exec Sp_ProductIntegeration_Update '{productDto.Barcode}',{productDto.Price},{productDto.Discount},{productDto.Stock},{productDto.Stock},{productDto.Price},{Convert.ToInt32(productDto.IsActiveOnlineSale)} ;";
				using (IDbConnection connection = _dbConnection)
				{
					await connection.ExecuteAsync(sqlcommandText);
				}

				return true;
			}
			catch
			{
				return false;
			}
		}
	}
}
