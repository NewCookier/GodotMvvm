using Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    public interface IARepository
    {
        Task<List<AEntity>> GetAllAsync();
        Task<AEntity> AddAsync(string name);
    }
}
