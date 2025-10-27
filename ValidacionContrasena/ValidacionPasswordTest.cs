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
    
    [Fact]
    public void Si_PasswordNoContieneUnaLetraMayuscula_Debe_RetornarFalse()
    {
        bool passWordValido = ValidarContrasena("xxxxxxxxx"); 
        passWordValido.Should().Be(false);
    }
    

    private bool ValidarContrasena(string passWord)
    {
        if(!passWord.Any(char.IsUpper))
            return false;
        
        return passWord.Length > 8;
    }
}