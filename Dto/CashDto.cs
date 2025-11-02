using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DarianTablet.Shared.Dto
{
    public class CashDto
    {
        public short CashId { get; set; }       // IDENTITY(1,1) NOT NULL
        public string CashTitle { get; set; }   // NOT NULL (nvarchar(40))
        public string CashCode { get; set; }    // NOT NULL (varchar(20))
    }

}
