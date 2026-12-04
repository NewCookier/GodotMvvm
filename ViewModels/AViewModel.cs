using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Core;
using Infrastructure;
using Models.Entity;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Models.NavParams;

namespace ViewModels
{
    public partial class AViewModel : ObservableObject, INavigationAware
    {
        private readonly IARepository _repo;
        private readonly INavigationService _nav;

        public AViewModel(IARepository repo, INavigationService nav)
        {
            _repo = repo;
            _nav = nav;
        }

        public ObservableCollection<AEntity> Items { get; } = new();

        [ObservableProperty] private string _newName = "";

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(GoToBCommand))]
        [NotifyCanExecuteChangedFor(nameof(GoToCCommand))]
        private AEntity? _selectedItem;

        public Task OnNavigatedToAsync(object? parameter) => LoadAsync();

        [RelayCommand]
        private async Task LoadAsync()
        {
            Items.Clear();
            foreach (var a in await _repo.GetAllAsync()) Items.Add(a);
        }

        [RelayCommand]
        private async Task AddAsync()
        {
            if (string.IsNullOrWhiteSpace(NewName)) return;
            Items.Add(await _repo.AddAsync(NewName.Trim()));
            NewName = "";
        }

        [RelayCommand(CanExecute = nameof(HasSelection))]
        private void GoToB() => _nav.NavigateTo<BViewModel>(new BPageParam(SelectedItem!.Id, SelectedItem.Name));

        [RelayCommand(CanExecute = nameof(HasSelection))]
        private void GoToC() => _nav.NavigateTo<CViewModel>(new CPageParam(SelectedItem!.Id, SelectedItem.Name));

        private bool HasSelection() => SelectedItem is not null;
    }
}
