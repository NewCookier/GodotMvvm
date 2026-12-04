using Core;
using DependencyInjection;
using Godot;
using Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ViewModels;

namespace GodotApp
{
    public partial class App : Node
    {
        public static IServiceProvider Services { get; private set; } = null!;

        public override void _EnterTree()
        {
            var dbPath = System.IO.Path.Combine(OS.GetUserDataDir(), "app.db");

            var sc = new ServiceCollection();
            sc.AddAppServices(dbPath);                                    // 来自 DI 库

            // 依赖 Godot 的服务，只能在主项目注册
            sc.AddSingleton<GodotNavigationService>();
            sc.AddSingleton<INavigationService>(sp => sp.GetRequiredService<GodotNavigationService>());

            Services = sc.BuildServiceProvider();

            using (var db = Services.GetRequiredService<IDbContextFactory<AppDbContext>>().CreateDbContext())
                db.Database.EnsureCreated();

            var nav = Services.GetRequiredService<GodotNavigationService>();
            nav.Register<AViewModel>("res://AView.tscn");
            nav.Register<BViewModel>("res://BView.tscn");
            nav.Register<CViewModel>("res://CView.tscn");
        }

        public override void _Ready()
        {
            // 等主场景就绪后再跳转
            Callable.From(() =>
                Services.GetRequiredService<INavigationService>().NavigateTo<AViewModel>()
            ).CallDeferred();
        }
    }
}
