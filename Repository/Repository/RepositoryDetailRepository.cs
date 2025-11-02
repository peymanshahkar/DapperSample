using DarianTablet.Shared.DataModel;
using DarianTablet.Shared.Repository.Repository.Interface;
using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;

namespace DarianTablet.Shared.Repository.Repository
{
	public class RepositoryDetailRepository : IRepositoryDetailRepository
	{
		private readonly IDbConnection _dbConnection;
		private string sqlconnectionString;

		public RepositoryDetailRepository(IDbConnection dbConnection)
		{
			_dbConnection = dbConnection;
			sqlconnectionString = dbConnection.ConnectionString;
		}
		private IDbConnection GetConnection()
		{
			return new SqlConnection(sqlconnectionString);
		}
		public async Task<List<RepositoryDetail>> GetAllAsync()
		{
			using (var connection = GetConnection())
			{
				var sql = "SELECT * FROM RepositoryDetail";
				var result = await connection.QueryAsync<RepositoryDetail>(sql);
				return result.ToList();
			}
		}
		public async Task<List<RepositoryDetail>> GetAllByBuyMasterId(long BuyMasterId)
		{
			using (var connection = GetConnection())
			{
				var sql = $@"Select * 
							From rep.RepositoryDetail
							Where 
							RepositoryMasterId =(Select RepositoryMasterId From rep.RepositoryMaster
													Where RefMasterId={BuyMasterId} 
													And RefVoucherTypeId=1701 And IsRemoved=0)";

				var result = await connection.QueryAsync<RepositoryDetail>(sql);
				return result.ToList();
			}
		}

		public async Task<RepositoryDetail> GetByIdAsync(long id)
		{
			using (var connection = GetConnection())
			{
				var sql = "SELECT * FROM RepositoryDetail WHERE RepositoryDetailId = @Id";
				return await connection.QueryFirstOrDefaultAsync<RepositoryDetail>(sql, new { Id = id });
			}
		}

		public async Task<int> AddAsync(RepositoryDetail repositoryDetail)
		{
			using (var connection = GetConnection())
			{
				var sql = @"
							INSERT INTO RepositoryDetail (RepositoryMasterId, ProductId, Quantity, QuantityInPacket, UnitId, QuantityList, Description, Fee, ConfirmType)
							VALUES (@RepositoryMasterId, @ProductId, @Quantity, @QuantityInPacket, @UnitId, @QuantityList, @Description, @Fee, @ConfirmType)";
				return await connection.ExecuteAsync(sql, repositoryDetail);
			}
		}

		public async Task<int> UpdateAsync(RepositoryDetail repositoryDetail)
		{
			using (var connection = GetConnection())
			{
				var sql = @"
							UPDATE RepositoryDetail
							SET RepositoryMasterId = @RepositoryMasterId,
								ProductId = @ProductId,
								Quantity = @Quantity,
								QuantityInPacket = @QuantityInPacket,
								UnitId = @UnitId,
								QuantityList = @QuantityList,
								Description = @Description,
								Fee = @Fee,
								ConfirmType = @ConfirmType
							WHERE RepositoryDetailId = @RepositoryDetailId";
				return await connection.ExecuteAsync(sql, repositoryDetail);
			}
		}

		public async Task<int> DeleteAsync(long id)
		{
			using (var connection = GetConnection())
			{
				var sql = "DELETE FROM RepositoryDetail WHERE RepositoryDetailId = @Id";
				return await connection.ExecuteAsync(sql, new { Id = id });
			}
		}

	
	}

}
