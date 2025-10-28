using FluentAssertions;
using Xunit;

namespace ValidacionPassword;

public class ValidacionPasswordTest
{

    [Fact]
    public void Si_PasswordTieneMenosDe8Caracteres_Debe_RetornarFalse()
    {
        Password password = new Password("X");
        bool passWordValido = password.EsPasswordValida(); 
        passWordValido.Should().Be(false);
    }
    
    [Fact]
    public void Si_PasswordNoContieneUnaLetraMayuscula_Debe_RetornarFalse()
    {
        Password password = new Password("xxxxxxxxx");
        bool passWordValido = password.EsPasswordValida(); 
        passWordValido.Should().Be(false);
    }
    

    [Fact]
    public void Si_PasswordNoContieneUnaLetraMinuscula_Debe_RetornarFalse()
    {
        Password password = new Password("XXXXXXXXXXXX");
        bool passWordValido = password.EsPasswordValida(); 
        passWordValido.Should().Be(false);
    }
    
    [Fact]
    public void Si_PasswordNoContieneUnNumero_Debe_RetornarFalse()
    {
        Password password = new Password("XXXXXXXXXXXx");
        bool passWordValido = password.EsPasswordValida(); 
        passWordValido.Should().Be(false);
    }
    
    [Fact]
    public void Si_PasswordNoContieneUnGuionBajo_Debe_RetornarFalse()
    {
        Password password = new Password("XXXXXXXXXXXx1");
        bool passWordValido = password.EsPasswordValida(); 
        passWordValido.Should().Be(false);
    }
}