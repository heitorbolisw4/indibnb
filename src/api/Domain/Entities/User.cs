using api.Domain.Exceptions;

namespace api.Domain.Entities;


public class User
{
    private User(int id, string login, string passwordHash)
    {
        Id = id;
        Login = login;
        PasswordHash = passwordHash;
    }

    public int Id { get; private set; }
    public string Login { get; private set; }
    public string PasswordHash { get; private set; }

    public static User Criar(string login, string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(login))
            throw new DomainException("Login é obrigatório.");
        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new DomainException("Hash da senha é obrigatório.");

        return new User(0, login, passwordHash);
    }
}
