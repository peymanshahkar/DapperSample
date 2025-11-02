using DarianTablet.Shared.DataModel;
using DarianTablet.Shared.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DarianTablet.Shared.Repository.Buy.Interface
{
    public interface IBuyMasterRepository
    {
        Task<long> InsertBuyMaster(BuyMaster buyMaster);
        Task<int> UpdateBuyMaster(BuyMaster buyMaster);
        Task<int> DeleteBuyMaster(long buyMasterId);
        Task<BuyMaster> GetBuyMaster(long buyMasterId);
        Task<List<BuyMasterDto>> GetBuyMastersAsync();
        Task<int> GetFactorCode();
        Task<bool> CreateInvVoucher(BuyMaster buymaster);
        Task<bool> DeletePrevInvvoucher(long buymasterId);
    }

}
