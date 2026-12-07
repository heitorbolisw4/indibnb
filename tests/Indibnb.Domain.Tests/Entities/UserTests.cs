using api.Domain.Entities;
using api.Domain.Exceptions;

namespace Indibnb.Domain.Tests.Entities;

public class UserTests
{
    [Fact]
    public void Criar_ComDadosValidos_PreenchePropriedades()
    {
        var user = User.Criar("luciane", "hash123");

        Assert.Equal(0, user.Id);
        Assert.Equal("luciane", user.Login);
        Assert.Equal("hash123", user.PasswordHash);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Criar_SemLogin_LancaDomainException(string? login)
    {
        Assert.Throws<DomainException>(() => User.Criar(login!, "hash123"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Criar_SemHashDaSenha_LancaDomainException(string? hash)
    {
        Assert.Throws<DomainException>(() => User.Criar("luciane", hash!));
    }
}
