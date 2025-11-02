using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DarianTablet.Shared.DataModel
{
    public class ProductBalance
    {
        public int ProductId { get; set; }           // NOT NULL
        public int RepositoryId { get; set; }        // NOT NULL
        public decimal Balance { get; set; }         // NOT NULL
        public DateTime UpdateDate { get; set; }     // NOT NULL (datetime2(3))
    }

}
