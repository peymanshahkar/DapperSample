using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DarianTablet.Shared.DataModel
{
    public  class SaleMaster
    {
        public SaleMaster()
        {
            Details = new List<SaleDetail>();
        }

        //public ViewStateEnum UIState { get; set; }

        public long Id { get; set; }
        public int FactorCode { get; set; }
        public string FactorDatePersian { get; set; }
        public long TechnicalPrice { get; set; }
        public short VoucherTypeId { get; set; }
        public string VoucherTypeTitle { get; set; }
        public long TotalPrice { get; set; }
        public long GrossPrice { get; set; }
        public int ItemsCount { get; set; }
        public long? RefMasterId { get; set; }
        public short? RefVoucherTypeId { get; set; }
        public string Description { get; set; }
        public int? PeopeId { get; set; }
        public string PeopleTitle { get; set; }
        public bool IsRemoved { get; set; }
        public bool IsSettlement { get; set; }
        public int InsuranceTypeId { get; set; }
        public int? RefFactorCode { get; set; }
        public string RefFactorDatePersian { get; set; }
        public int SaleTypeId { get; set; }

        public bool? ShowPrint { get; set; }

        public List<SaleDetail> Details { get; set; }
    }
}
