
using Godot;
using Microsoft.EntityFrameworkCore.Metadata;
using System;
using System.Collections.Specialized;
using System.ComponentModel;
using ViewModels;

public partial class AView : Control, GodotApp.IView
{
	private AViewModel _vm = null!;
	private LineEdit _nameEdit = null!;
	private Button _addButton = null!;
	private Button _toBButton = null!;
	private Button _toCButton = null!;
	private ItemList _list = null!;

	public void SetViewModel(object vm) => _vm = (AViewModel)vm;

	public override void _Ready()
	{
		_nameEdit = GetNode<LineEdit>("%NameEdit");
		_addButton = GetNode<Button>("%AddButton");
		_toBButton = GetNode<Button>("%ToBButton");
		_toCButton = GetNode<Button>("%ToCButton");
		_list = GetNode<ItemList>("%ItemList");

		// View → ViewModel
		_nameEdit.TextChanged += OnNameChanged;
		_addButton.Pressed += OnAddPressed;
		_toBButton.Pressed += OnToBPressed;
		_toCButton.Pressed += OnToCPressed;
		_list.ItemSelected += OnItemSelected;

		// ViewModel → View
		_vm.PropertyChanged += OnVmPropertyChanged;
		_vm.Items.CollectionChanged += OnItemsChanged;

		RefreshList();
		UpdateButtons();
	}

	public override void _ExitTree()
	{
		_vm.PropertyChanged -= OnVmPropertyChanged;
		_vm.Items.CollectionChanged -= OnItemsChanged;
	}

	private void OnNameChanged(string text) => _vm.NewName = text;
	private void OnAddPressed() => _vm.AddCommand.Execute(null);
	private void OnToBPressed() => _vm.GoToBCommand.Execute(null);
	private void OnToCPressed() => _vm.GoToCCommand.Execute(null);
	private void OnItemSelected(long index) => _vm.SelectedItem = _vm.Items[(int)index];

	private void OnVmPropertyChanged(object? s, PropertyChangedEventArgs e)
	{
		switch (e.PropertyName)
		{
			case nameof(AViewModel.NewName):
				if (_nameEdit.Text != _vm.NewName) _nameEdit.Text = _vm.NewName;
				break;
			case nameof(AViewModel.SelectedItem):
				UpdateButtons();
				break;
		}
	}

	private void OnItemsChanged(object? s, NotifyCollectionChangedEventArgs e) => RefreshList();

	private void RefreshList()
	{
		_list.Clear();
		foreach (var a in _vm.Items) _list.AddItem($"{a.Id}: {a.Name}");
	}

	private void UpdateButtons()
	{
		_toBButton.Disabled = !_vm.GoToBCommand.CanExecute(null);
		_toCButton.Disabled = !_vm.GoToCCommand.CanExecute(null);
	}
}
