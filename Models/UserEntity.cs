using SQLite;

namespace SaveDataApp.Models;

public sealed class UserEntity
{
	[PrimaryKey, AutoIncrement]
	public int Id { get; set; }

	[MaxLength(100), NotNull, Unique]
	public string Name { get; set; } = string.Empty;

	public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}

