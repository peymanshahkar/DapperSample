using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DarianTablet.Shared.DataModel
{
    public class RepositoryDetail
    {
        public long RepositoryDetailId { get; set; }    // IDENTITY(1,1) NOT NULL
        public long RepositoryMasterId { get; set; }    // NOT NULL
        public int ProductId { get; set; }              // NOT NULL
        public decimal Quantity { get; set; }           // NOT NULL
        public decimal QuantityInPacket { get; set; }   // NOT NULL
        public short UnitId { get; set; }               // NOT NULL
        public string QuantityList { get; set; }        // NULL
        public string Description { get; set; }         // NULL
        public long? Fee { get; set; }                  // NULL (Nullable)
        public short? ConfirmType { get; set; }         // NULL (Nullable)
    }

}
