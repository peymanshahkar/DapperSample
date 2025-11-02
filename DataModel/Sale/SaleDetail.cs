using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DarianTablet.Shared.DataModel
{
    public class SaleDetail
    {
        public int RowIndex { get; set; }
        public long SaleMasterId { get; set; }
        public long SaleDetailId { get; set; }
        public int ProductId { get; set; }
        public string ProductTitle { get; set; }
        public string ProductCode { get; set; }
        public int Quantity { get; set; }
        public long Fee { get; set; }
        public long TotalPrice { get; set; }
    }
}
