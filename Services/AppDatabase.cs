using SQLite;

namespace SaveDataApp.Services;

public sealed class AppDatabase
{
	private readonly SemaphoreSlim _mutex = new(1, 1);
	private SQLiteAsyncConnection? _db;

	private SQLiteAsyncConnection Db =>
		_db ?? throw new InvalidOperationException("Database not initialized. Call InitializeAsync first.");

	public async Task InitializeAsync()
	{

		// Cette méthode initialise la base de données en créant une connexion SQLite asynchrone. 
		//Elle vérifie d'abord si la connexion est déjà établie pour éviter les initialisations redondantes. Si la connexion n'est pas encore créée, elle utilise un mutex pour garantir que l'initialisation est thread-safe, empêchant ainsi les conditions de concurrence. Ensuite, elle crée la table UserEntity si elle n'existe pas déjà.
		if (_db is not null)
			return;

		await _mutex.WaitAsync();
		try
		{
			if (_db is not null)
				return;

			var dbPath = Path.Combine(FileSystem.AppDataDirectory, "savedata.db3");
			_db = new SQLiteAsyncConnection(dbPath, SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create | SQLiteOpenFlags.SharedCache);

			await _db.CreateTableAsync<Models.UserEntity>();
		}
		finally
		{
			_mutex.Release();
		}
	}

	public async Task<List<Models.UserEntity>> GetUsersAsync()
	{
		await InitializeAsync();
		return await Db.Table<Models.UserEntity>().OrderByDescending(u => u.Id).ToListAsync();
	}

	public async Task<Models.UserEntity?> GetUserAsync(int id)
	{
		await InitializeAsync();
		return await Db.Table<Models.UserEntity>().Where(u => u.Id == id).FirstOrDefaultAsync();
	}

	public async Task<int> SaveUserAsync(Models.UserEntity user)
	{
		await InitializeAsync();
		if (user.Id == 0)
		{
			if (user.CreatedAt == default)
				user.CreatedAt = DateTimeOffset.UtcNow;

			return await Db.InsertAsync(user);
		}

		return await Db.UpdateAsync(user);
	}

	public async Task<int> DeleteUserAsync(Models.UserEntity user)
	{
		await InitializeAsync();
		return await Db.DeleteAsync(user);
	}
}

