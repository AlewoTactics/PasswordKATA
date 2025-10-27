using FluentAssertions;
using Xunit;

namespace ValidacionContrasena;

public class ValidacionContrasenaTest
{
    [Fact]
    public void Si_ContrasenaTieneMenosDe8Caracteres_Debe_RetornarFalse()
    {
        bool contrasenaValida = ValidarContrasena("X"); 
        contrasenaValida.Should().Be(false);
    }

    private bool ValidarContrasena(string s)
    {
        throw new NotImplementedException();
    }
}