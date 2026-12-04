using Core;
using Godot;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GodotApp
{
    public class GodotNavigationService : INavigationService
    {
        private readonly IServiceProvider _sp;
        private readonly Dictionary<Type, string> _routes = new();
        private readonly Stack<(Type VmType, object? Param)> _history = new();
        private (Type VmType, object? Param)? _current;

        public GodotNavigationService(IServiceProvider sp) => _sp = sp;

        public void Register<TViewModel>(string scenePath) where TViewModel : class
            => _routes[typeof(TViewModel)] = scenePath;

        public void NavigateTo<TViewModel>(object? parameter = null) where TViewModel : class
        {
            if (_current is { } cur) _history.Push(cur);
            Show(typeof(TViewModel), parameter);
        }

        public void GoBack()
        {
            if (_history.Count == 0) return;
            var (type, param) = _history.Pop();
            Show(type, param);
        }

        private void Show(Type vmType, object? parameter)
        {
            _current = (vmType, parameter);

            var scene = GD.Load<PackedScene>(_routes[vmType]);
            var node = scene.Instantiate();

            var vm = _sp.GetRequiredService(vmType);
            if (node is IView view) view.SetViewModel(vm);   // 必须在 AddChild 之前，_Ready 里才能用

            var tree = (SceneTree)Engine.GetMainLoop();
            var old = tree.CurrentScene;
            tree.Root.AddChild(node);
            tree.CurrentScene = node;
            old?.QueueFree();

            if (vm is INavigationAware aware) _ = RunAsync(aware, parameter);
        }

        private static async Task RunAsync(INavigationAware aware, object? parameter)
        {
            try { await aware.OnNavigatedToAsync(parameter); }
            catch (Exception e) { GD.PushError(e.ToString()); }
        }
    }
}
