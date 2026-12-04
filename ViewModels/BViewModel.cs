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
    public partial class BViewModel : ObservableObject, INavigationAware
    {
        private readonly IBRepository _repo;
        private readonly INavigationService _nav;
        private int _aId;

        public BViewModel(IBRepository repo, INavigationService nav)
        {
            _repo = repo;
            _nav = nav;
        }

        public ObservableCollection<BEntity> Items { get; } = new();

        [ObservableProperty] private string _header = "";
        [ObservableProperty] private string _newTitle = "";

        public async Task OnNavigatedToAsync(object? parameter)
        {
            if (parameter is not BPageParam p)
                throw new ArgumentException("B 页面需要 BPageParam 参数");

            _aId = p.AId;
            Header = $"B 页面（来自 A：{p.AName}）";

            Items.Clear();
            foreach (var b in await _repo.GetByAIdAsync(_aId)) Items.Add(b);
        }

        [RelayCommand]
        private async Task AddAsync()
        {
            if (string.IsNullOrWhiteSpace(NewTitle)) return;
            Items.Add(await _repo.AddAsync(_aId, NewTitle.Trim()));
            NewTitle = "";
        }

        [RelayCommand]
        private void Back() => _nav.GoBack();
    }
}
