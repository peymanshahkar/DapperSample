using DarianTablet.Shared.DataModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DarianTablet.Shared.Repository.Repository.Interface
{
	public interface IRepositoryDetailRepository
	{
		Task<List<RepositoryDetail>> GetAllAsync();
		Task<List<RepositoryDetail>> GetAllByBuyMasterId(long BuyMasterId);
		Task<RepositoryDetail> GetByIdAsync(long id);
		Task<int> AddAsync(RepositoryDetail repositoryDetail);
		Task<int> UpdateAsync(RepositoryDetail repositoryDetail);
		Task<int> DeleteAsync(long id);
	}

}
