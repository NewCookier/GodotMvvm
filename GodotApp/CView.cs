using Godot;
using Microsoft.EntityFrameworkCore.Metadata;
using System;
using System.Collections.Specialized;
using System.ComponentModel;
using ViewModels;

public partial class CView : Control, GodotApp.IView
{
	private CViewModel _vm = null!;
	private Label _header = null!;
	private LineEdit _contentEdit = null!;
	private Button _addButton = null!;
	private Button _backButton = null!;
	private ItemList _list = null!;

	public void SetViewModel(object vm) => _vm = (CViewModel)vm;

	public override void _Ready()
	{
		_header = GetNode<Label>("%HeaderLabel");
		_contentEdit = GetNode<LineEdit>("%TitleEdit");
		_addButton = GetNode<Button>("%AddButton");
		_backButton = GetNode<Button>("%BackButton");
		_list = GetNode<ItemList>("%ItemList");

		_contentEdit.TextChanged += OnTitleChanged;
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

	private void OnTitleChanged(string text) => _vm.NewContent = text;
	private void OnAddPressed() => _vm.AddCommand.Execute(null);
	private void OnBackPressed() => _vm.BackCommand.Execute(null);

	private void OnVmPropertyChanged(object? s, PropertyChangedEventArgs e)
	{
		switch (e.PropertyName)
		{
			case nameof(CViewModel.Header):
				_header.Text = _vm.Header;
				break;
			case nameof(CViewModel.NewContent):
				if (_contentEdit.Text != _vm.NewContent) _contentEdit.Text = _vm.NewContent;
				break;
		}
	}

	private void OnItemsChanged(object? s, NotifyCollectionChangedEventArgs e) => RefreshList();

	private void RefreshList()
	{
		_list.Clear();
		foreach (var b in _vm.Items) _list.AddItem($"{b.Id}: {b.Content}");
	}
}
