using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DarianTablet.Shared.Dto
{
    public class ProductSearchRequest
    {
        public string Barcode { get; set; }
        public string ProductName   { get; set; }
    }
}
