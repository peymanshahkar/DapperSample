using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using DarianTablet.Shared.Dto;

namespace DarianTablet.Shared.DataModel
{
    public class Product
    {
        [NotMapped]
        public bool enabledCalc { get; set; } = false;
        public int ProductId { get; set; }

        [Required(ErrorMessage = "کد کالا الزامی است")]
        public string Code { get; set; }

        [Required(ErrorMessage = "عنوان کالا الزامی است")]
        public string Title { get; set; }
        public string Description { get; set; }
        public string TechnicalSpecification { get; set; }


        [Range(1, 100000, ErrorMessage = "انتخاب گروه کالا اجباری است")]
        public int ProductGroupId { get; set; }
        public string GroupCode { get; set; }
        public string GroupTitle { get; set; }
        public string Barcode { get; set; }
        public int UnitId { get; set; }
        public string UnitCode { get; set; }
        public string UnitTitle { get; set; }
        public string TitleLatin { get; set; }
        public string GenericCode { get; set; }
        public int? ProductTypeId { get; set; }
        public string TypeTitle { get; set; }
        public string TypeCode { get; set; }
        [Range(0, double.MaxValue, ErrorMessage = "مبلغ خرید باید یک عدد معتبر باشد")]
        public long FeeBuy { get; set; }
        [Range(100, double.MaxValue, ErrorMessage = "مبلغ فروش باید یک عدد معتبر باشد")]
        public long FeeSale { get; set; }
        public bool IsActive { get; set; } = true;
        public bool IsTechnicalPrescription { get; set; }
        public bool IsTechnicalOTC { get; set; }
        public int ProductShapeId { get; set; }
        public string ProductShapeCode { get; set; }
        public string ProductShapeTitle { get; set; }


        [Range(1, 100000, ErrorMessage = "انتخاب برند اجباری است")]
        public int ProductBrandId { get; set; }
        public string ProductBrandCode { get; set; }
        public string ProductBrandTitle { get; set; }
        public decimal ProductBalance { get; set; }


		[NotMapped]
		public decimal ProductBalanceShow
		{
			get
			{
				if (UnitId != 3)
				{
					return Convert.ToInt16(Math.Round(ProductBalance,0).ToString());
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
        [NotMapped]
        public long FeeSaleAfterDiscount
        {
            get
            {
                return _FeeSaleAfterDiscount;
            }
        }

        private int _DiscountPercent;
        [NotMapped]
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

        private bool IsDiscountAmountHasChange = false;
        private bool IsDiscountPercentHasChange = false;

        [NotMapped]
        public bool IsActiveOnlineSale { get; set; }

        //Online Price And Balance
        private int _AddOnlineSalePricePercent;
        /// <summary>
        /// درصد افزایش قیمت فروش آنلاین
        /// </summary>
        [NotMapped]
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

		[NotMapped]
        public long OnlineSalePrice { get; set; }

        private long _OnlineDiscountPrice;
        /// <summary>
        /// مبلغ تخفیف فروش آنلاین
        /// </summary>
        [NotMapped]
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
        /// <summary>
        /// درصد تخفیف فروش آنلاین
        /// </summary>
        [NotMapped]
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
        [NotMapped]
        public long OnlineSalePriceAfterDiscount
        {
            get
            {
                return _OnlineSalePriceAfterDiscount;
            }
        }


        private bool IsOnlineDiscountAmountHasChange = false;
        private bool IsOnlineDiscountPercentHasChange = false;
        public  void CalcOnline()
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


        public int CreateUserId { get; set; }
        public DateTime @UpdateDate { get; set; }

		public int UpdateUserId { get; set; }


        public ProductPriceAndBalanceDto ConvertToProductPriceAndBalanceDto()
        {
            var Dto = new ProductPriceAndBalanceDto
            {
                Barcode=this.Barcode,
                ProductId=this.ProductId,
                AddOnlineSalePricePercent=0,
                DiscountFeeSale=this.DiscountFeeSale,
                DiscountPercent=this.DiscountPercent,
                FeeBuy=this.FeeBuy,
                FeeSale=this.FeeSale,
                IsActiveOnlineSale=this.IsActiveOnlineSale,
                OnlineDiscountPercent=this.OnlineDiscountPercent,
                OnlineDiscountPrice=this.OnlineDiscountPrice,
                OnlineSalePrice=this.OnlineSalePrice,
                ProductBalance=this.ProductBalance,
                Title=this.Title,
                UnitId=this.UnitId
            };

            return Dto;
        }


    }


    public class ProductBrand
    {
        public short ProductBrandId { get; set; }       // IDENTITY(1,1) NOT NULL
        public string Code { get; set; }                // NULL (nvarchar(20))
        public string Title { get; set; }               // NULL (nvarchar(100))
        public string Description { get; set; }         // NULL (nvarchar(200))
    }


    public class ProductBarcode
    {
        public int ProductBarcodeId { get; set; }     // IDENTITY(1,1) NOT NULL
        public int ProductId { get; set; }            // NOT NULL
        public string Barcode { get; set; }           // NOT NULL (varchar(50))
        public bool IsActive { get; set; }            // NOT NULL (bit)
        public int? TozinCode { get; set; }           // NULL (int)
    }

    public class ProductGroup
    {
        public int ProductGroupId { get; set; }         // IDENTITY(1,1) NOT NULL
        public string Code { get; set; }                // NOT NULL (nvarchar(20))
        public string Title { get; set; }               // NOT NULL (nvarchar(50))
        public string TitleLatin { get; set; }          // NULL (nvarchar(50))
        public int? ParentId { get; set; }              // NULL (int)
        public string TreeItemMapping { get; set; }     // NULL (nvarchar(100))
        public string Description { get; set; }         // NULL (nvarchar(200))
        public int? GroupLevelId { get; set; }          // NULL (int)
        public bool IsStoreProduct { get; set; }        // NOT NULL (bit)
    }


}
