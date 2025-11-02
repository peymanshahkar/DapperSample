using DarianTablet.Shared.DataModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DarianTablet.Shared.Repository.Buy.Interface
{
    public interface IBuyDetailRepository
    {
        Task<long> InsertBuyDetail(BuyDetail buyDetail);
        Task<int> UpdateBuyDetail(BuyDetail buyDetail);
        Task<int> DeleteBuyDetail(long buyDetailId);
        Task<BuyDetail> GetBuyDetail(long buyDetailId);
        Task<IEnumerable<BuyDetail>> GetBuyDetailsByBuyMasterId(long buyMasterId);
    }

}
