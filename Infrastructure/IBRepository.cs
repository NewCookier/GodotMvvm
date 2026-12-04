using Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure
{
    public interface IBRepository
    {
        Task<List<BEntity>> GetByAIdAsync(int aId);
        Task<BEntity> AddAsync(int aId, string title);
    }
}
