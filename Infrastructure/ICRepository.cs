using Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure
{
    public interface ICRepository
    {
        Task<List<CEntity>> GetByAIdAsync(int aId);
        Task<CEntity> AddAsync(int aId, string content);
    }
}
