using SaveDataApp.Services;

namespace SaveDataApp.Pages;

public partial class SettingsPage : ContentPage
{
	private readonly AppPreferences _prefs;

	public SettingsPage(AppPreferences prefs)
	{
		InitializeComponent();
		_prefs = prefs;
	}

	protected override void OnAppearing()
	{
		base.OnAppearing();

		LanguagePicker.ItemsSource ??= new List<string> { "fr", "en", "es" };

		var lang = _prefs.Language;
		LanguagePicker.SelectedItem = lang;
		CurrentLabel.Text = $"Current saved language: {lang}";
	}

	private async void OnSaveClicked(object? sender, EventArgs e)
	{
		var lang = (LanguagePicker.SelectedItem as string) ?? "fr";
		_prefs.Language = lang;
		CurrentLabel.Text = $"Current saved language: {lang}";
		await DisplayAlert("Preferences", "Language saved (non secure).", "OK");
	}
}

