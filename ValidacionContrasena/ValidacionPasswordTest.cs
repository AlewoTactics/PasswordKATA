using FluentAssertions;
using Xunit;

namespace ValidacionPassword;

public class ValidacionPasswordTest
{
    [Fact]
    public void Si_PasswordTieneMenosDe8Caracteres_Debe_RetornarFalse()
    {
        bool passWordValido = ValidarContrasena("X"); 
        passWordValido.Should().Be(false);
    }

    private bool ValidarContrasena(string passWord)
    {
        return passWord.Length > 8;
    }
}