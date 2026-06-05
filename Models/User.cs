namespace AmirsShop.Models;

public class User
{
    public int Id { get; set; }

    public string Username { get; set; }

    public string PasswordHash { get; set; }

    public string Role { get; set; } = "User";

    public decimal Balance { get; set; }
}
//Намеренная проблема

//Пароль пока хранится как обычная строка.

//Это понадобится для демонстрации CWE-256