using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Core;
using Infrastructure;
using Models.Entity;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;
using static Models.NavParams;

namespace ViewModels
{
    public partial class CViewModel : ObservableObject, INavigationAware
    {
        private readonly ICRepository _repo;
        private readonly INavigationService _nav;
        private int _aId;

        public CViewModel(ICRepository repo, INavigationService nav)
        {
            _repo = repo;
            _nav = nav;
        }

        public ObservableCollection<CEntity> Items { get; } = new();

        [ObservableProperty] private string _header = "";
        [ObservableProperty] private string _newContent = "";

        public async Task OnNavigatedToAsync(object? parameter)
        {
            if (parameter is not CPageParam p)
                throw new ArgumentException("B 页面需要 CPageParam 参数");

            _aId = p.AId;
            Header = $"C 页面（来自 A：{p.AName}）";

            Items.Clear();
            foreach (var b in await _repo.GetByAIdAsync(_aId)) Items.Add(b);
        }

        [RelayCommand]
        private async Task AddAsync()
        {
            if (string.IsNullOrWhiteSpace(NewContent)) return;
            Items.Add(await _repo.AddAsync(_aId, NewContent.Trim()));
            NewContent = "";
        }

        [RelayCommand]
        private void Back() => _nav.GoBack();
    }
}
