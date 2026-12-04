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
    public class ARepository: IARepository
    {
        private readonly IDbContextFactory<AppDbContext> _factory;
        public ARepository(IDbContextFactory<AppDbContext> factory) => _factory = factory;

        public async Task<List<AEntity>> GetAllAsync()
        {
            await using var db = await _factory.CreateDbContextAsync();
            return await db.ATable.AsNoTracking().OrderBy(a => a.Id).ToListAsync();
        }

        public async Task<AEntity> AddAsync(string name)
        {
            await using var db = await _factory.CreateDbContextAsync();
            var e = new AEntity { Name = name };
            db.ATable.Add(e);
            await db.SaveChangesAsync();
            return e;
        }
    }
}
