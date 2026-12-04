using Core;
using Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ViewModels;

namespace DependencyInjection
{
    public static class ServiceRegistration
    {
        public static IServiceCollection AddAppServices(this IServiceCollection sc, string dbPath)
        {
            // 数据层
            sc.AddDbContextFactory<AppDbContext>(o => o.UseSqlite($"Data Source={dbPath}"));
            sc.AddSingleton<IARepository, ARepository>();
            sc.AddSingleton<IBRepository, BRepository>();
            sc.AddSingleton<ICRepository, CRepository>();

            // ViewModel
            sc.AddTransient<AViewModel>();
            sc.AddTransient<BViewModel>();
            sc.AddTransient<CViewModel>();

            return sc;
        }
    }
}
