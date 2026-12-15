namespace TaskFlow.Domain.Entities;

public class Category
{
    public int Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime UpdatedAtUtc { get; private set; }

    private Category()
    {
    }

    public Category(string name)
    {
        Name = ValidateName(name);
        CreatedAtUtc = DateTime.UtcNow;
        UpdatedAtUtc = CreatedAtUtc;
    }

    public void Rename(string name)
    {
        Name = ValidateName(name);
        UpdatedAtUtc = DateTime.UtcNow;
    }

    private static string ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("O nome da categoria é obrigatório.", nameof(name));
        }

        var trimmedName = name.Trim();

        if (trimmedName.Length > 60)
        {
            throw new ArgumentException("O nome da categoria deve ter no máximo 60 caracteres.", nameof(name));
        }

        return trimmedName;
    }
}