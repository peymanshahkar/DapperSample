using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DarianTablet.Shared.DataModel
{
    public class RepositoryMaster
    {
        public long RepositoryMasterId { get; set; }    
        public int VoucherNumber { get; set; }
        public DateTime VoucherDate { get; set; }
        public int RepositoryId { get; set; }
        public string Description { get; set; }
        public int ProductItemCount { get; set; }
        public bool IsRemoved { get; set; }
        public short FinancialYearId { get; set; }
        public short VoucherStateId { get; set; }
        public short VoucherTypeId { get; set; }
        public DateTime CreateDate { get; set; }
        public int CreateUserId { get; set; }
        public DateTime? UpdateDate { get; set; }
        public int? UpdateUserId { get; set; }
        public long? RefMasterId { get; set; }
        public short? RefVoucherTypeId { get; set; }
        public int? PeopleId { get; set; }



    }
}
