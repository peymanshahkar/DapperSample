using Dapper;
using DarianTablet.Shared.DataModel;
using DarianTablet.Shared.Dto;
using DarianTablet.Shared.Repository.Buy.Interface;
using DarianTablet.Shared.Repository.Repository;
using Microsoft.Data.SqlClient;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DarianTablet.Shared.Repository.Buy
{
	public class BuyMasterRepository : IBuyMasterRepository
	{
		private readonly IDbConnection _dbConnection;
		private string sqlconnectionString;
		public BuyMasterRepository(IDbConnection dbConnection)
		{
			_dbConnection = dbConnection;
			sqlconnectionString = dbConnection.ConnectionString;

		}
		private IDbConnection GetConnection()
		{
			return new SqlConnection(sqlconnectionString);
		}
		public async Task<long> InsertBuyMaster(BuyMaster buyMaster)
		{

			using (var connection = GetConnection())
			{

				var parameters = new DynamicParameters();
				parameters.Add("@FactorCode", buyMaster.FactorCode);
				parameters.Add("@FactorDate", buyMaster.FactorDate);
				parameters.Add("@ProducerId", buyMaster.ProducerId);
				parameters.Add("@ProducerFactorCode", buyMaster.ProducerFactorCode);
				parameters.Add("@ProducerFactorDate", buyMaster.ProducerFactorDate);
				parameters.Add("@BuyTypeId", buyMaster.BuyTypeId);
				parameters.Add("@Description", buyMaster.Description);
				parameters.Add("@ProductItemCount", buyMaster.ProductItemCount);
				parameters.Add("@TotalPrice", buyMaster.TotalPrice);
				parameters.Add("@TotalDiscountPrice", buyMaster.TotalDiscountPrice);
				parameters.Add("@FactorDiscountPercent", buyMaster.FactorDiscountPercent);
				parameters.Add("@FactorDiscountPrice", buyMaster.FactorDiscountPrice);
				parameters.Add("@TotalPriceAfterDiscount", buyMaster.TotalPriceAfterDiscount);
				parameters.Add("@TotalTaxPrice", buyMaster.TotalTaxPrice);
				parameters.Add("@FinalPrice", buyMaster.FinalPrice);
				parameters.Add("@CreateDate", buyMaster.CreateDate);
				parameters.Add("@CreateUserId", buyMaster.CreateUserId);
				parameters.Add("@UpdateDate", buyMaster.UpdateDate);
				parameters.Add("@UpdateUserId", buyMaster.UpdateUserId);
				parameters.Add("@IsRemoved", buyMaster.IsRemoved);
				parameters.Add("@IsSettlement", buyMaster.IsSettlement);
				parameters.Add("@FinancialYearId", buyMaster.FinancialYearId);
				parameters.Add("@VoucherTypeId", buyMaster.VoucherTypeId);
				parameters.Add("@SettlementDate", buyMaster.SettlementDate);
				parameters.Add("@RefMasterId", buyMaster.RefMasterId);
				parameters.Add("@RefVoucherTypeId", buyMaster.RefVoucherTypeId);
				parameters.Add("@SettlementDateEstimate", buyMaster.SettlementDateEstimate);
				parameters.Add("@ComplimentaryPrice", buyMaster.ComplimentaryPrice);

				try
				{
					return await connection.ExecuteScalarAsync<long>("sp_InsertBuyMaster", parameters, commandType: CommandType.StoredProcedure);
				}
				catch
				{
					return 0;
				}
			}
		}

		public async Task<int> UpdateBuyMaster(BuyMaster buyMaster)
		{
			using (var connection = GetConnection())
			{
				var parameters = new DynamicParameters();
				parameters.Add("@BuyMasterId", buyMaster.BuyMasterId);
				parameters.Add("@FactorCode", buyMaster.FactorCode);
				parameters.Add("@FactorDate", buyMaster.FactorDate);
				parameters.Add("@ProducerId", buyMaster.ProducerId);
				parameters.Add("@ProducerFactorCode", buyMaster.ProducerFactorCode);
				parameters.Add("@ProducerFactorDate", buyMaster.ProducerFactorDate);
				parameters.Add("@BuyTypeId", buyMaster.BuyTypeId);
				parameters.Add("@Description", buyMaster.Description);
				parameters.Add("@ProductItemCount", buyMaster.ProductItemCount);
				parameters.Add("@TotalPrice", buyMaster.TotalPrice);
				parameters.Add("@TotalDiscountPrice", buyMaster.TotalDiscountPrice);
				parameters.Add("@FactorDiscountPercent", buyMaster.FactorDiscountPercent);
				parameters.Add("@FactorDiscountPrice", buyMaster.FactorDiscountPrice);
				parameters.Add("@TotalPriceAfterDiscount", buyMaster.TotalPriceAfterDiscount);
				parameters.Add("@TotalTaxPrice", buyMaster.TotalTaxPrice);
				parameters.Add("@FinalPrice", buyMaster.FinalPrice);
				parameters.Add("@CreateDate", buyMaster.CreateDate);
				parameters.Add("@CreateUserId", buyMaster.CreateUserId);
				parameters.Add("@UpdateDate", buyMaster.UpdateDate);
				parameters.Add("@UpdateUserId", buyMaster.UpdateUserId);
				parameters.Add("@IsRemoved", buyMaster.IsRemoved);
				parameters.Add("@IsSettlement", buyMaster.IsSettlement);
				parameters.Add("@FinancialYearId", buyMaster.FinancialYearId);
				parameters.Add("@VoucherTypeId", buyMaster.VoucherTypeId);
				parameters.Add("@SettlementDate", buyMaster.SettlementDate);
				parameters.Add("@RefMasterId", buyMaster.RefMasterId);
				parameters.Add("@RefVoucherTypeId", buyMaster.RefVoucherTypeId);
				parameters.Add("@SettlementDateEstimate", buyMaster.SettlementDateEstimate);
				parameters.Add("@ComplimentaryPrice", buyMaster.ComplimentaryPrice);

				try
				{
					return await connection.ExecuteAsync("sp_UpdateBuyMaster", parameters, commandType: CommandType.StoredProcedure);
				}
				catch
				{
					return 0;
				}
			}
		}

		public async Task<int> DeleteBuyMaster(long buyMasterId)
		{
			using (var connection = GetConnection())
			{
				var parameters = new DynamicParameters();
				parameters.Add("@BuyMasterId", buyMasterId);
				try
				{
					return await connection.ExecuteAsync("sp_DeleteBuyMaster", parameters, commandType: CommandType.StoredProcedure);
				}
				catch
				{
					return 0;
				}
			}
		}

		public async Task<BuyMaster> GetBuyMaster(long buyMasterId)
		{
			string query = $@"Select B.*,
                                    ISNULL(P.Title,'')+' '+ISNULL(P.FirstName,'')+' '+ISNULL(P.LastName,'') AS ProducerName
                              From Buy.BuyMaster B
                             LEFT JOIN cmn.People P ON P.PeopleId = B.ProducerId
                             Where BuyMasterID={buyMasterId}";
			using (var connection = GetConnection())
			{
				//var parameters = new DynamicParameters();
				//parameters.Add("@BuyMasterId", buyMasterId);
				try
				{
					return await connection.QueryFirstOrDefaultAsync<BuyMaster>(query);
				}
				catch
				{
					return new BuyMaster();
				}
			}
		}

		public async Task<List<BuyMasterDto>> GetBuyMastersAsync()
		{
			using (var connection = GetConnection())
			{
				var query = @" SELECT Top(20)
                                       B.BuyMasterId,
                                       B.FactorCode,
                                       B.FactorDate,
                                       B.ProducerId,
                                       ISNULL(P.Title,'')+' '+ISNULL(P.FirstName,'')+' '+ISNULL(P.LastName,'') AS ProducerName,
                                       B.BuyTypeId,
                                       Bt.Title AS BuyTypeTitle,
                                       B.ProducerFactorCode,
                                       B.FinalPrice
                                FROM buy.BuyMaster B
                                LEFT JOIN buy.BuyType Bt ON Bt.BuyTypeId = B.BuyTypeId
                                LEFT JOIN cmn.People P ON P.PeopleId = B.ProducerId
                                ORDER BY B.BuyMasterId DESC";

				return (await connection.QueryAsync<BuyMasterDto>(query)).ToList();
			}
		}

		public async Task<int> GetFactorCode()
		{
			using (var connection = GetConnection())
			{
				string query = @"Select ISNULL(MAX(FactorCode),0)+1 
                                From buy.BuyMaster
                                Where VoucherTypeId=1701";
				return await connection.ExecuteScalarAsync<int>(query);
			}
		}

		public async Task<bool> CreateInvVoucher(BuyMaster buymaster)
		{


			await DecreaseProductBalance(buymaster);

			bool result = await DeletePrevInvvoucher(buymaster.BuyMasterId);
			if (result == false)
				return result;

			using (var connection = GetConnection())
			{
				string query = $@"	
									Declare @RefVoucherNumber INT;
									SELECT @RefVoucherNumber = ISNULL(MAX(VoucherNumber), 0) + 1
										FROM rep.RepositoryMaster
									WHERE VoucherTypeId = 1502;

									Declare @RefRepositoryMasterId bigint=NULL;

									DECLARE @TempTableRef TABLE (RepositoryMasterId bigINT);


									INSERT INTO rep.RepositoryMaster
									(
										VoucherNumber,
										VoucherDate,
										RepositoryId,
										Description,
										ProductItemCount,
										IsRemoved,
										FinancialYearId,
										VoucherStateId,
										VoucherTypeId,
										CreateDate,
										CreateUserId,
										UpdateDate,
										UpdateUserId,
										RefMasterId,
										RefVoucherTypeId,
										PeopleId
									)
									OUTPUT INSERTED.RepositoryMasterId INTO @TempTableRef
									SELECT VoucherNumber = @RefVoucherNumber,
										   VoucherDate = SYSDATETIME(),
										   RepositoryId = 1,
										   DESCRIPTION = N'فاکتور خرید ',
										   ProductItemCount = (select count(1) From buy.BuyDetail Where BuyMasterId={buymaster.BuyMasterId}),
										   IsRemoved = 0,
										   FinancialYearId = 1,
										   VoucherStateId = 1,
										   VoucherTypeId = 1502,
										   CreateDate = SYSDATETIME(),
										   CreateUserId = {buymaster.CreateUserId},
										   UpdateDate = SYSDATETIME(),
										   UpdateUserId = NULL,
										   RefMasterId = {buymaster.BuyMasterId},
										   RefVoucherTypeId = 1701,
										   PeopleID=NULL;


									   Select @RefRepositoryMasterId=RepositoryMasterId From @TempTableRef;
									   

										 INSERT INTO rep.RepositoryDetail
											(
											RepositoryMasterId,
											ProductId,
											Quantity,
											QuantityInPacket,
											UnitId,
											QuantityList,
											 Fee,
											 ConfirmType
											)
								      SELECT @RefRepositoryMasterId,
											sd.ProductId,
											ABS(sd.Quantity)+ABS(sd.QuantityComplimentary) ,
											1 AS QuantityInPacket ,
											P.UnitId AS UnitId ,
											NULL AS QuantityList,
											0 AS Fee,
											1 As ConfirmType
									  From buy.BuyDetail sd
									  Left Join Rep.Product P On P.ProductId=sd.ProductId
									  Where sd.BuyMasterId={buymaster.BuyMasterId}  ";
				try
				{

					await connection.ExecuteAsync(query);

					await UpdateProductsBalance(buymaster);

					return true;
				}
				catch
				{
					return false;
				}
			}
		}

		public async Task<bool> DeletePrevInvvoucher(long buymasterId)
		{




			string query = $@"Update rep.RepositoryMaster
                                Set IsRemoved=1
                                Where RefMasterId={buymasterId} And RefVoucherTypeId=1701  ;

                                Update rep.RepositoryMaster
                                Set IsRemoved=1
                                Where RefVoucherTypeId=1500
                                And RefMasterId IN (Select RepositoryMasterId From rep.RepositoryMaster Where RefMasterId={buymasterId} And RefVoucherTypeId=1701); ";

			using (var connection = GetConnection())
			{
				try
				{
					await connection.ExecuteAsync(query);

					
					return true;
				}
				catch
				{
					return false;
				}
			}
		}

		private async Task UpdateProductsBalance(BuyMaster buymaster)
		{
			foreach (var item in buymaster.BuyDetailS)
			{
				string sqlcommandtextProduct = $@"	Declare @InStoreBalance decimal=0;
													Declare @Barcode Nvarchar(40);
										Select @InStoreBalance=ProductBalance From rep.Product  where ProductId={item.ProductId};

										Select @Barcode=Barcode From rep.Product  where ProductId={item.ProductId};
										
										declare @SumOfBalance decimal;

										set @SumOfBalance=(@InStoreBalance+{item.Quantity+item.QuantityComplimentary});
										
											--آپدیت تعداد آنلاین
										UPDATE SnappExpress.ProductIntegeration
											Set Stock=@SumOfBalance,
												Price={item.FeeSale},
												IsSyncStock=0,
												TryCountStock=0,
												IsSyncPriceAndDiscountProduct=0,
												TryCountPriceAndDiscountProduct=0
											Where Barcode=@Barcode;
										
											--آپدیت کالا		  
										   UPDATE rep.Product  
											 SET 
												ProductBalance = @SumOfBalance,
												FeeSale={item.FeeSale}
										   WHERE ProductId = {item.ProductId};  


										   ----
											Update [rep].[ProductBalance]
											  Set
													Balance=@SumOfBalance,
													UpdateDate=GETDATE()
											Where ProductId = {item.ProductId} And RepositoryId=1; ";


				using (var connection = GetConnection())
				{
					await connection.ExecuteAsync(sqlcommandtextProduct);
				}
			}
		}

		private async Task DecreaseProductBalance(BuyMaster buymaster)
		{

			RepositoryDetailRepository RepDetailRepository=new RepositoryDetailRepository(_dbConnection);
			var respositoryDetailes=await RepDetailRepository.GetAllByBuyMasterId(buymaster.BuyMasterId);



			foreach (var item in respositoryDetailes)
			{
				string sqlcommandtextProduct = $@"
											
								IF Exists( select * From  Rep.RepositoryMaster Where RefMasterId={buymaster.BuyMasterId} And RefVoucherTypeId=1701)
									BEGIN

									   Declare @InStoreBalance decimal=0;
								    	Declare @Barcode Nvarchar(40);
										Select @InStoreBalance=ProductBalance From rep.Product  where ProductId={item.ProductId};

										Select @Barcode=Barcode From rep.Product  where ProductId={item.ProductId};
										
										declare @SumOfBalance decimal;

										set @SumOfBalance=(@InStoreBalance-{item.Quantity});

											--آپدیت کالا		  
										   UPDATE rep.Product  
											 SET 
												ProductBalance = @SumOfBalance
										   WHERE ProductId = {item.ProductId};  


										   ----
											Update [rep].[ProductBalance]
											  Set
													Balance=@SumOfBalance,
													UpdateDate=GETDATE()
											Where ProductId = {item.ProductId} And RepositoryId=1; 

									END     ";


				using (var connection = GetConnection())
				{
					await connection.ExecuteAsync(sqlcommandtextProduct);
				}
			}
		}

	}

}
