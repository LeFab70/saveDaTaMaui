namespace SaveDataApp.Services;

//une sealed class est une classe qui ne peut pas être héritée. Cela signifie que vous ne pouvez pas créer de sous-classes à partir d'une classe scellée. En utilisant le mot-clé "sealed", vous indiquez que la classe est finale et ne peut pas être étendue. Cela peut être utile pour des raisons de sécurité, de performance ou pour éviter des modifications non souhaitées dans la hiérarchie des classes.
public sealed class AppPreferences
{
	private const string LanguageKey = "language";

	public string Language
	{
		//preferences est une classe statique qui fournit des méthodes pour stocker et récupérer des données de préférence de manière persistante. 
		//Elle est généralement utilisée pour stocker des paramètres d'application, des préférences utilisateur ou d'autres types de données qui doivent être conservés entre les sessions de l'application. La méthode Get permet de récupérer une valeur associée à une clé spécifique, tandis que la méthode Set permet de stocker une valeur associée à une clé.
		get => Preferences.Default.Get(LanguageKey, "fr");
		set => Preferences.Default.Set(LanguageKey, value);
	}
}

