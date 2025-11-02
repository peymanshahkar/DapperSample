using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DarianTablet.Shared.Services;

namespace DarianTablet.Shared.DataModel
{
    public class BuyMaster
    {
        public BuyMaster() 
        {
            FactorDate = DateTime.Now;
		}
        public long BuyMasterId { get; set; }           // IDENTITY(1,1) NOT NULL
        public int FactorCode { get; set; }             // NOT NULL
        public DateTime FactorDate { get; set; }        // NOT NULL (datetime2(3))
        public string FactorPersianDate 
        {
            get
            {
                return FactorDate.GetPersianDateTimeInTrueFormat().Substring(0,10);
            }
            set
            {
                if (value == null)
                {
                    FactorDate = DateTime.Now;
                }
                else
                {
                    FactorDate = value.PersianToMiladiDate();
                }
            }
        }
		[Required(ErrorMessage = "انتخاب تامین کننده الزامی است")]
		public int ProducerId { get; set; }             // NOT NULL
        public string ProducerName { get; set; }
        public string ProducerFactorCode { get; set; }  // NOT NULL (nvarchar(20))
        public DateTime? ProducerFactorDate { get; set; } // NULL (date)
        public byte BuyTypeId { get; set; }             // NOT NULL (tinyint)
        public string Description { get; set; }         // NULL (nvarchar(200))
        public int ProductItemCount { get; set; }       // NOT NULL
        public long TotalPrice { get; set; }            // NOT NULL
        public long TotalDiscountPrice { get; set; }    // NOT NULL


        private decimal _FactorDiscountPercent;

		public decimal FactorDiscountPercent 
        {
            get
            {
                return _FactorDiscountPercent;
            }
            set
            {
                _FactorDiscountPercent = value;

                Calc();
            }

        } // NOT NULL (decimal(5, 2))
        
        public void Calc()
        {
            TotalPrice = 0;
            TotalTaxPrice = 0;
            TotalDiscountPrice = 0;
            FinalPrice = 0;
            foreach (var item in BuyDetailS)
            {
                TotalPrice += item.TotalPrice;
                TotalTaxPrice += item.TaxPrice;
                TotalDiscountPrice+= item.DiscountPrice;
                FinalPrice += item.FinalPrice;
            }
            

        

            if (FactorDiscountPercent > 0 && TotalPrice>0)
            {
                FactorDiscountPrice = Convert.ToInt64(TotalPriceAfterDiscount * (FactorDiscountPercent / 100));
            }
			TotalPriceAfterDiscount = FinalPrice  - FactorDiscountPrice;

            FinalPrice = TotalPriceAfterDiscount;
		}


        public long FactorDiscountPrice { get; set; }   // NOT NULL
        public long TotalPriceAfterDiscount { get; set; } // NOT NULL
        public long TotalTaxPrice { get; set; }         // NOT NULL
        public long FinalPrice { get; set; }            // NOT NULL
        public DateTime CreateDate { get; set; }        // NOT NULL (datetime2(3))
        public int CreateUserId { get; set; }           // NOT NULL
        public DateTime? UpdateDate { get; set; }       // NULL (datetime2(3))
        public int? UpdateUserId { get; set; }          // NULL
        public bool IsRemoved { get; set; }             // NOT NULL (bit)
        public bool IsSettlement { get; set; }          // NOT NULL (bit)
        public short FinancialYearId { get; set; }      // NOT NULL (smallint)
        public short VoucherTypeId { get; set; }        // NOT NULL (smallint)
        public DateTime? SettlementDate { get; set; }   // NULL (datetime2(3))
        public long? RefMasterId { get; set; }          // NULL (bigint)
        public short? RefVoucherTypeId { get; set; }    // NULL (smallint)
        public DateTime? SettlementDateEstimate { get; set; } // NULL (datetime2(3))
        public long? ComplimentaryPrice { get; set; }   // NULL (bigint)

        private List<BuyDetail> _buyDetailes;
        public List<BuyDetail> BuyDetailS
        {
            get
            {
                if(_buyDetailes==null)
                {
                    _buyDetailes = new List<BuyDetail>();
                }
                return _buyDetailes;
            }
            set
            {
                _buyDetailes = value;
            }
        }
    }

}
