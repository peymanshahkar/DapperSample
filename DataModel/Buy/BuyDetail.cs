using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DarianTablet.Shared.DataModel
{
	public class BuyDetail
	{
		public long BuyDetailId { get; set; }           // IDENTITY(1,1) NOT NULL
		public long BuyMasterId { get; set; }           // NOT NULL

		[Required(ErrorMessage ="لطفا یک کالا را انتخاب کنید")]
		public int ProductId { get; set; }              // NOT NULL
		[NotMapped]
		public string ProductName { get; set; }
		public decimal Quantity { get; set; }           // NOT NULL (decimal(15, 3))
		public decimal QuantityInPacket { get; set; }   // NOT NULL (decimal(10, 3))
		public decimal QuantityComplimentary { get; set; } // NOT NULL (decimal(10, 3))
		public decimal? FeeBuy { get; set; }            // NULL (decimal(21, 9))
		public long FeeSale { get; set; }               // NOT NULL
		public long TotalPrice { get; set; }            // NOT NULL
		public decimal DiscountPercent { get; set; }    // NOT NULL (decimal(5, 2))
		public long DiscountPrice { get; set; }         // NOT NULL
		public long TotalPriceAfterDiscount { get; set; } // NOT NULL
		public decimal TaxPercent { get; set; }         // NOT NULL (decimal(5, 2))
		public long TaxPrice { get; set; }              // NOT NULL
		public long FinalPrice { get; set; }            // NOT NULL
		public DateTime? ExpirationDate { get; set; }   // NULL (date)
		public string BatchNumber { get; set; }         // NULL (nvarchar(20))
		public int RepositoryId { get; set; }           // NOT NULL


		public void Calc()
		{
			QuantityInPacket = 1;

			if (FeeBuy == null)
				FeeBuy = 0;
			TotalPrice = Convert.ToInt64(Quantity * FeeBuy.Value);

			if (TotalPrice > 0 && DiscountPercent > 0)
			{
				DiscountPrice = Convert.ToInt64((DiscountPercent / 100) * TotalPrice);
			}
			else if (TotalPrice > 0 && DiscountPercent == 0 && DiscountPrice > 0)
			{
				DiscountPercent = (DiscountPrice / TotalPrice) * 100;
			}


			TotalPriceAfterDiscount = TotalPrice - DiscountPrice;

			if (TotalPriceAfterDiscount > 0 && TaxPercent > 0)
			{
				TaxPrice = Convert.ToInt64((TaxPercent / 100) * TotalPriceAfterDiscount);
			}


			FinalPrice = TotalPriceAfterDiscount + TaxPrice;

		}
	}




}
