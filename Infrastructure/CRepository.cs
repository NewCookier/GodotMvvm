using Core;
using Microsoft.EntityFrameworkCore;
using Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure
{
    public class CRepository:ICRepository
    {
        private readonly IDbContextFactory<AppDbContext> _factory;
        public CRepository(IDbContextFactory<AppDbContext> factory) => _factory = factory;

        public async Task<List<CEntity>> GetByAIdAsync(int aId)
        {
            await using var db = await _factory.CreateDbContextAsync();
            return await db.CTable.AsNoTracking()
                .Where(b => b.AId == aId).OrderBy(b => b.Id).ToListAsync();
        }

        public async Task<CEntity> AddAsync(int aId, string title)
        {
            await using var db = await _factory.CreateDbContextAsync();
            var e = new CEntity { AId = aId, Content = title };
            db.CTable.Add(e);
            await db.SaveChangesAsync();
            return e;
        }
    }
}
