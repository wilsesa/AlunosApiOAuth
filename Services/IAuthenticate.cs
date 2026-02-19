using Microsoft.Extensions.WebEncoders.Testing;

namespace AlunosApiOAuth.Services
{
    public interface IAuthenticate
    {
        Task<bool> Authenticate(string email, string password);
        Task<bool> RegisterUser(string email, string password);
        Task Logout();
    }
}

//NÃO APAGAR UTILIZAR ESSE USUARIO PARA LOGAR
//usurio: teste@gmail.com
//senha:  Teste#2026