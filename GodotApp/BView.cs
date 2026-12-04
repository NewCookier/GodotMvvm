using Godot;
using Microsoft.EntityFrameworkCore.Metadata;
using System;
using System.Collections.Specialized;
using System.ComponentModel;
using ViewModels;

public partial class BView : Control, GodotApp.IView
{
	private BViewModel _vm = null!;
	private Label _header = null!;
	private LineEdit _titleEdit = null!;
	private Button _addButton = null!;
	private Button _backButton = null!;
	private ItemList _list = null!;

	public void SetViewModel(object vm) => _vm = (BViewModel)vm;

	public override void _Ready()
	{
		_header = GetNode<Label>("%HeaderLabel");
		_titleEdit = GetNode<LineEdit>("%TitleEdit");
		_addButton = GetNode<Button>("%AddButton");
		_backButton = GetNode<Button>("%BackButton");
		_list = GetNode<ItemList>("%ItemList");

		_titleEdit.TextChanged += OnTitleChanged;
		_addButton.Pressed += OnAddPressed;
		_backButton.Pressed += OnBackPressed;

		_vm.PropertyChanged += OnVmPropertyChanged;
		_vm.Items.CollectionChanged += OnItemsChanged;

		_header.Text = _vm.Header;
		RefreshList();
	}

	public override void _ExitTree()
	{
		_vm.PropertyChanged -= OnVmPropertyChanged;
		_vm.Items.CollectionChanged -= OnItemsChanged;
	}

	private void OnTitleChanged(string text) => _vm.NewTitle = text;
	private void OnAddPressed() => _vm.AddCommand.Execute(null);
	private void OnBackPressed() => _vm.BackCommand.Execute(null);

	private void OnVmPropertyChanged(object? s, PropertyChangedEventArgs e)
	{
		switch (e.PropertyName)
		{
			case nameof(BViewModel.Header):
				_header.Text = _vm.Header;
				break;
			case nameof(BViewModel.NewTitle):
				if (_titleEdit.Text != _vm.NewTitle) _titleEdit.Text = _vm.NewTitle;
				break;
		}
	}

	private void OnItemsChanged(object? s, NotifyCollectionChangedEventArgs e) => RefreshList();

	private void RefreshList()
	{
		_list.Clear();
		foreach (var b in _vm.Items) _list.AddItem($"{b.Id}: {b.Title}");
	}
}
