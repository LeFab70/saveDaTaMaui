namespace SaveDataApp.Services;

public sealed class PasswordVault
{
	private static string KeyForUser(int userId) => $"user:{userId}:password";

	public Task SavePasswordAsync(int userId, string password)
	{
		//SecureStorage est une classe statique qui fournit des méthodes pour stocker et récupérer des données de manière sécurisée.
		// Elle est généralement utilisée pour stocker des informations sensibles telles que des mots de passe, des jetons d'authentification ou d'autres types de données confidentielles. La méthode SetAsync permet de stocker une valeur associée à une clé spécifique de manière asynchrone, tandis que la méthode GetAsync permet de récupérer une valeur associée à une clé spécifique de manière asynchrone.
		return SecureStorage.Default.SetAsync(KeyForUser(userId), password);
	}

	public async Task<string?> GetPasswordAsync(int userId)
	{
		try
		{
			return await SecureStorage.Default.GetAsync(KeyForUser(userId));
		}
		catch
		{
			
			return null;
		}
	}

	public Task RemovePasswordAsync(int userId)
	{
		SecureStorage.Default.Remove(KeyForUser(userId));
		return Task.CompletedTask;
	}
}

