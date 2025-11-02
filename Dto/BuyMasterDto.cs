using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DarianTablet.Shared.Services;

namespace DarianTablet.Shared.Dto
{
    public class BuyMasterDto
    {
        public int BuyMasterId { get; set; }
        public string FactorCode { get; set; }
        public DateTime FactorDate { get; set; }
        public string FactorDatePersian
        {
            get
            {
                return FactorDate.GetPersianDateTimeInTrueFormat();
            }
        }
        public int ProducerId { get; set; }
        public string ProducerName { get; set; }
        public int BuyTypeId { get; set; }
        public string BuyTypeTitle { get; set; }
        public string ProducerFactorCode { get; set; }
        public decimal FinalPrice { get; set; }
    }

}
