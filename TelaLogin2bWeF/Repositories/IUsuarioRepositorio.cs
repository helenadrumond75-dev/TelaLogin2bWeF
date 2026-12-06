using TelaLogin2bWeF.Models;

namespace TelaLogin2bWeF.Repositories
{
    public interface IUsuarioRepositorio
    {
        Task<bool> Cadastrar(UsuarioModel usuario, string senha);

        Task<UsuarioModel?> BuscarPorEmail(string email);
    }
}
