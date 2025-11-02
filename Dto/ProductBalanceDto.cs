using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DarianTablet.Shared.Dto
{
	public class ProductPriceAndBalanceDto
	{

		public bool enabledCalc { get; set; }

		public int ProductId { get; set; }
		public string Title { get; set; }
		public string Barcode { get; set; }
		public decimal ProductBalance { get; set; }

		public int UnitId { get; set; }
		[NotMapped]
		public decimal ProductBalanceShow
		{
			get
			{
				if (UnitId != 3)
				{
					return Convert.ToInt16(Math.Round(ProductBalance, 0).ToString());
				}
				else
				{
					return ProductBalance;
				}
			}
			set
			{
				ProductBalance = Convert.ToDecimal(value);
			}
		}

		public long FeeBuy { get; set; }
		public long FeeSale { get; set; }

		public bool IsActiveOnlineSale { get; set; } = true;

		private long _DiscountFeeSale;
		public long DiscountFeeSale
		{
			get
			{
				return _DiscountFeeSale;
			}
			set
			{
				if (_DiscountFeeSale >= FeeSale)
				{
					_DiscountFeeSale = 0;

				}
				else
				{
					_DiscountFeeSale = value;
					IsDiscountAmountHasChange = true;
					IsDiscountPercentHasChange = false;
				}
				CalcDiscount();
			}
		}

		private long _FeeSaleAfterDiscount;
		public long FeeSaleAfterDiscount
		{
			get
			{
				return _FeeSaleAfterDiscount;
			}
		}

		private int _DiscountPercent;
		public int DiscountPercent
		{
			get
			{
				return (short)_DiscountPercent;
			}
			set
			{
				if (value >= 100)
				{
					_DiscountPercent = 0;
				}
				else
				{
					_DiscountPercent = value;
					IsDiscountAmountHasChange = false;
					IsDiscountPercentHasChange = true;
				}
				CalcDiscount();
			}
		}

		private bool IsDiscountAmountHasChange = false;
		private bool IsDiscountPercentHasChange = false;



		//Online Price And Balance
		private int _AddOnlineSalePricePercent;
		/// <summary>
		/// درصد افزایش قیمت فروش آنلاین
		/// </summary>
		public int AddOnlineSalePricePercent
		{
			get
			{
				return _AddOnlineSalePricePercent;
			}
			set
			{
				_AddOnlineSalePricePercent = value;

				OnlineSalePrice = Convert.ToInt64(((decimal)FeeSale * ((decimal)value / (decimal)100) + (decimal)FeeSale));
			}
		}

		public long OnlineSalePrice { get; set; }

		private long _OnlineDiscountPrice;
		public long OnlineDiscountPrice
		{
			get
			{
				return _OnlineDiscountPrice;
			}
			set
			{
				if (value >= OnlineSalePrice)
				{
					_OnlineDiscountPrice = 0;
				}
				else
				{
					_OnlineDiscountPrice = value;
					IsOnlineDiscountPercentHasChange = false;
					IsOnlineDiscountAmountHasChange = true;
				}
				CalcOnline();
			}
		}

		private int _OnlineDiscountPercent;
		public int OnlineDiscountPercent
		{
			get
			{
				return _OnlineDiscountPercent;
			}
			set
			{
				if (value >= 100)
				{
					_OnlineDiscountPercent = 0;
				}
				else
				{
					_OnlineDiscountPercent = value;
					IsOnlineDiscountPercentHasChange = true;
					IsOnlineDiscountAmountHasChange = false;
				}
				CalcOnline();
			}
		}

		private long _OnlineSalePriceAfterDiscount;

		/// <summary>
		/// قیمت آنلاین پس از تخفیف
		/// </summary>
		public long OnlineSalePriceAfterDiscount
		{
			get
			{
				return _OnlineSalePriceAfterDiscount;
			}
		}



		//private bool IsFeeSaleHasChange = false;

		public void CalcDiscount()
		{
			if (enabledCalc)
			{
				if (IsDiscountAmountHasChange)
				{
					_FeeSaleAfterDiscount = FeeSale - DiscountFeeSale;
					_DiscountPercent = Convert.ToInt32(((decimal)DiscountFeeSale / (decimal)FeeSale) * 100);
				}
				else if (IsDiscountPercentHasChange)
				{
					_DiscountFeeSale = Convert.ToInt64(((decimal)DiscountPercent / (decimal)100) * (decimal)FeeSale);
					_FeeSaleAfterDiscount = FeeSale - _DiscountFeeSale;
				}
			}
		}

		private bool IsOnlineDiscountAmountHasChange = false;
		private bool IsOnlineDiscountPercentHasChange = false;
		public void CalcOnline()
		{
			if (enabledCalc)
			{
				if (IsOnlineDiscountAmountHasChange)
				{
					_OnlineSalePriceAfterDiscount = OnlineSalePrice - OnlineDiscountPrice;
					_OnlineDiscountPercent = Convert.ToInt32(((decimal)OnlineDiscountPrice / (decimal)OnlineSalePrice) * (decimal)100);
				}
				else if (IsOnlineDiscountPercentHasChange)
				{
					_OnlineDiscountPrice = Convert.ToInt64(((decimal)OnlineDiscountPercent / (decimal)100) * (decimal)OnlineSalePrice);
					_OnlineSalePriceAfterDiscount = OnlineSalePrice - OnlineDiscountPrice;
				}
			}
		}


		public ProductIntegerationDto ConvertToProductIntegerationDto()
		{
			var Dto = new ProductIntegerationDto
			{
				Barcode = this.Barcode,
				IsActiveOnlineSale = this.IsActiveOnlineSale,
				Discount = this.OnlineDiscountPrice / 10,
				Price = this.OnlineSalePrice / 10,
				Stock = this.ProductBalance
			};

			return Dto;
		}

	}



	public class ProductIntegerationDto
	{
		public string Barcode { get; set; }
		public long Price { get; set; }
		public long Discount { get; set; }
		public decimal Stock { get; set; }
		public bool IsActiveOnlineSale { get; set; }
	}

}
