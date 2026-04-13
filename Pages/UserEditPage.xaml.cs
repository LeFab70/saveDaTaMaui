using SaveDataApp.Models;
using SaveDataApp.Services;

namespace SaveDataApp.Pages;

public partial class UserEditPage : ContentPage
{
	private readonly AppDatabase _db;
	private readonly PasswordVault _vault;
	private readonly int? _userId;

	public UserEditPage(AppDatabase db, PasswordVault vault, int? userId = null)
	{
		InitializeComponent();
		_db = db;
		_vault = vault;
		_userId = userId;
	}

	protected override async void OnAppearing()
	{
		base.OnAppearing();

		if (_userId is null)
		{
			Title = "Add user";
			InfoLabel.Text = "This user will be stored in SQLite. Password is stored separately in SecureStorage.";
			return;
		}

		Title = "Edit user";
		var user = await _db.GetUserAsync(_userId.Value);
		if (user is null)
		{
			await DisplayAlert("Not found", "User not found.", "OK");
			await Shell.Current.Navigation.PopAsync();
			return;
		}

		NameEntry.Text = user.Name;
		InfoLabel.Text = $"UserId={user.Id} (SQLite) | password stored in SecureStorage";
	}

	private async void OnSaveClicked(object? sender, EventArgs e)
	{
		var name = (NameEntry.Text ?? string.Empty).Trim();
		if (string.IsNullOrWhiteSpace(name))
		{
			await DisplayAlert("Validation", "Name is required.", "OK");
			return;
		}

		UserEntity user;
		if (_userId is null)
		{
			user = new UserEntity { Name = name };
			await _db.SaveUserAsync(user);
			InfoLabel.Text = $"Created user with Id={user.Id}";
		}
		else
		{
			user = await _db.GetUserAsync(_userId.Value) ?? new UserEntity { Id = _userId.Value };
			user.Name = name;
			await _db.SaveUserAsync(user);
		}

		var password = PasswordEntry.Text ?? string.Empty;
		if (!string.IsNullOrEmpty(password))
			await _vault.SavePasswordAsync(user.Id, password);

		await Shell.Current.Navigation.PopAsync();
	}

	private async void OnLoadPasswordClicked(object? sender, EventArgs e)
	{
		if (_userId is null)
		{
			await DisplayAlert("Info", "Save the user first to have an Id.", "OK");
			return;
		}

		var pw = await _vault.GetPasswordAsync(_userId.Value);
		if (pw is null)
		{
			await DisplayAlert("SecureStorage", "No password found (or device blocked SecureStorage).", "OK");
			return;
		}

		PasswordEntry.Text = pw;
	}

	private async void OnClearPasswordClicked(object? sender, EventArgs e)
	{
		if (_userId is null)
		{
			PasswordEntry.Text = string.Empty;
			return;
		}

		await _vault.RemovePasswordAsync(_userId.Value);
		PasswordEntry.Text = string.Empty;
		await DisplayAlert("SecureStorage", "Saved password removed.", "OK");
	}
}

