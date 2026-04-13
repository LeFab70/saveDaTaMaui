using System.Collections.ObjectModel;
using SaveDataApp.Models;
using SaveDataApp.Services;

namespace SaveDataApp.Pages;

public partial class UsersPage : ContentPage
{
	private readonly AppDatabase _db;
	private readonly PasswordVault _vault;

	public ObservableCollection<UserEntity> Users { get; } = new();

	public UsersPage(AppDatabase db, PasswordVault vault)
	{
		InitializeComponent();
		_db = db;
		_vault = vault;
		BindingContext = this;
	}

	protected override async void OnAppearing()
	{
		base.OnAppearing();
		await ReloadAsync();
	}

	private async Task ReloadAsync()
	{
		Users.Clear();
		foreach (var u in await _db.GetUsersAsync())
			Users.Add(u);
	}

	private async void OnAddClicked(object? sender, EventArgs e)
	{
		await Shell.Current.Navigation.PushAsync(new UserEditPage(_db, _vault));
	}

	private async void OnEditClicked(object? sender, EventArgs e)
	{
		if (sender is not Button { BindingContext: UserEntity user })
			return;

		await Shell.Current.Navigation.PushAsync(new UserEditPage(_db, _vault, user.Id));
	}

	private async void OnDeleteClicked(object? sender, EventArgs e)
	{
		if (sender is not Button { BindingContext: UserEntity user })
			return;

		var ok = await DisplayAlert("Delete", $"Delete user '{user.Name}'?", "Yes", "No");
		if (!ok)
			return;

		await _db.DeleteUserAsync(user);
		await _vault.RemovePasswordAsync(user.Id);
		await ReloadAsync();
	}
}

