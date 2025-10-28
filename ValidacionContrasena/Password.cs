namespace ValidacionPassword;

public class Password(string password)
{
    private string _password = password;

    public bool EsPasswordValida()
    {
        return   TieneAlmenosUnaNumero() && TieneAlmenosUnaMinuscula() && TieneAlmenosUnaMayuscula() && TieneMasDe8Caracteres();
    }

    private bool TieneAlmenosUnaMayuscula() => _password.Any(char.IsUpper);
    private bool TieneAlmenosUnaMinuscula() => _password.Any(char.IsLower);
    private bool TieneAlmenosUnaNumero() => _password.Any(char.IsNumber);

    private bool TieneMasDe8Caracteres() => _password.Length > 8;
    
    
}