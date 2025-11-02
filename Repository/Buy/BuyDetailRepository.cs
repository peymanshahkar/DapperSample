using Dapper;
using DarianTablet.Shared.DataModel;
using DarianTablet.Shared.Repository.Buy.Interface;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DarianTablet.Shared.Repository.Buy
{
    public class BuyDetailRepository : IBuyDetailRepository
    {
        private readonly IDbConnection _dbConnection;
		private string sqlconnectionString;

		public BuyDetailRepository(IDbConnection dbConnection)
        {
            _dbConnection = dbConnection;
			sqlconnectionString = dbConnection.ConnectionString;

		}
		private IDbConnection GetConnection()
		{
			return new SqlConnection(sqlconnectionString);
		}
		public async Task<long> InsertBuyDetail(BuyDetail buyDetail)
        {
            using (var connection = GetConnection())
            {
                var parameters = new DynamicParameters();
                parameters.Add("@BuyMasterId", buyDetail.BuyMasterId);
                parameters.Add("@ProductId", buyDetail.ProductId);
                parameters.Add("@Quantity", buyDetail.Quantity);
                parameters.Add("@QuantityInPacket", buyDetail.QuantityInPacket);
                parameters.Add("@QuantityComplimentary", buyDetail.QuantityComplimentary);
                parameters.Add("@FeeBuy", buyDetail.FeeBuy);
                parameters.Add("@FeeSale", buyDetail.FeeSale);
                parameters.Add("@TotalPrice", buyDetail.TotalPrice);
                parameters.Add("@DiscountPercent", buyDetail.DiscountPercent);
                parameters.Add("@DiscountPrice", buyDetail.DiscountPrice);
                parameters.Add("@TotalPriceAfterDiscount", buyDetail.TotalPriceAfterDiscount);
                parameters.Add("@TaxPercent", buyDetail.TaxPercent);
                parameters.Add("@TaxPrice", buyDetail.TaxPrice);
                parameters.Add("@FinalPrice", buyDetail.FinalPrice);
                parameters.Add("@ExpirationDate", buyDetail.ExpirationDate);
                parameters.Add("@BatchNumber", buyDetail.BatchNumber);
                parameters.Add("@RepositoryId", buyDetail.RepositoryId);

                try
                {
                    return await connection.ExecuteScalarAsync<long>("sp_InsertBuyDetail", parameters, commandType: CommandType.StoredProcedure);
                }
                catch
                {
                    return 0;
                }
            }
        }

        public async Task<int> UpdateBuyDetail(BuyDetail buyDetail)
        {
            using (var connection = GetConnection())
            {
                var parameters = new DynamicParameters();
                parameters.Add("@BuyDetailId", buyDetail.BuyDetailId);
                parameters.Add("@BuyMasterId", buyDetail.BuyMasterId);
                parameters.Add("@ProductId", buyDetail.ProductId);
                parameters.Add("@Quantity", buyDetail.Quantity);
                parameters.Add("@QuantityInPacket", buyDetail.QuantityInPacket);
                parameters.Add("@QuantityComplimentary", buyDetail.QuantityComplimentary);
                parameters.Add("@FeeBuy", buyDetail.FeeBuy);
                parameters.Add("@FeeSale", buyDetail.FeeSale);
                parameters.Add("@TotalPrice", buyDetail.TotalPrice);
                parameters.Add("@DiscountPercent", buyDetail.DiscountPercent);
                parameters.Add("@DiscountPrice", buyDetail.DiscountPrice);
                parameters.Add("@TotalPriceAfterDiscount", buyDetail.TotalPriceAfterDiscount);
                parameters.Add("@TaxPercent", buyDetail.TaxPercent);
                parameters.Add("@TaxPrice", buyDetail.TaxPrice);
                parameters.Add("@FinalPrice", buyDetail.FinalPrice);
                parameters.Add("@ExpirationDate", buyDetail.ExpirationDate);
                parameters.Add("@BatchNumber", buyDetail.BatchNumber);
                parameters.Add("@RepositoryId", buyDetail.RepositoryId);

                try
                {
                    return await connection.ExecuteAsync("sp_UpdateBuyDetail", parameters, commandType: CommandType.StoredProcedure);
                }catch
                {
                    return 0;
                }
            }
        }

        public async Task<int> DeleteBuyDetail(long buyDetailId)
        {
            using (var connection = GetConnection())
            {
                var parameters = new DynamicParameters();
                parameters.Add("@BuyDetailId", buyDetailId);
                try
                {
                    return await connection.ExecuteAsync("sp_DeleteBuyDetail", parameters, commandType: CommandType.StoredProcedure);
                }
                catch
                {
                    return 0;
                }
            }
        }

        public async Task<BuyDetail> GetBuyDetail(long buyDetailId)
        {
            using (var connection = GetConnection())
            {
                var parameters = new DynamicParameters();
                parameters.Add("@BuyDetailId", buyDetailId);
                return await connection.QueryFirstOrDefaultAsync<BuyDetail>("sp_GetBuyDetail", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<IEnumerable<BuyDetail>> GetBuyDetailsByBuyMasterId(long buyMasterId)
        {
            using (var connection = GetConnection())
            {
                var parameters = new DynamicParameters();
                parameters.Add("@BuyMasterId", buyMasterId);
                return await connection.QueryAsync<BuyDetail>("sp_GetBuyDetailsByBuyMasterId", parameters, commandType: CommandType.StoredProcedure);
            }
        }
    }

}
