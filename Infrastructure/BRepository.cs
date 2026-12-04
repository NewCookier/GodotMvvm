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
    public class BRepository: IBRepository
    {
        private readonly IDbContextFactory<AppDbContext> _factory;
        public BRepository(IDbContextFactory<AppDbContext> factory) => _factory = factory;

        public async Task<List<BEntity>> GetByAIdAsync(int aId)
        {
            await using var db = await _factory.CreateDbContextAsync();
            return await db.BTable.AsNoTracking()
                .Where(b => b.AId == aId).OrderBy(b => b.Id).ToListAsync();
        }

        public async Task<BEntity> AddAsync(int aId, string title)
        {
            await using var db = await _factory.CreateDbContextAsync();
            var e = new BEntity { AId = aId, Title = title };
            db.BTable.Add(e);
            await db.SaveChangesAsync();
            return e;
        }
    }
}
