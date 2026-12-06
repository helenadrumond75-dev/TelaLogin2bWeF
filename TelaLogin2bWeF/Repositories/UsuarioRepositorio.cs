using Microsoft.AspNetCore.Identity;
using MySql.Data.MySqlClient;
using TelaLogin2bWeF.Models;

namespace TelaLogin2bWeF.Repositories

{
    public class UsuarioRepositorio : IUsuarioRepositorio
    {
        private readonly string _connectionString;
        private readonly PasswordHasher<UsuarioModel> _passwordHasher;

        public UsuarioRepositorio(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection") ?? string.Empty;
            _passwordHasher = new PasswordHasher<UsuarioModel>();
        }

        public async Task<bool> Cadastrar(UsuarioModel usuario, string senha)
        {
            try
            {
                usuario.SenhaHash = _passwordHasher.HashPassword(usuario, senha);

                using var conexao = new MySqlConnection(_connectionString);
                await conexao.OpenAsync();

                var query = "INSERT INTO usuarios (Nome, Email, SenhaHash, DataCriacao) VALUES (@Nome, @Email, @SenhaHash, @DataCriacao)";
                using var comando = new MySqlCommand(query, conexao);

                comando.Parameters.AddWithValue("@Nome", usuario.Nome);
                comando.Parameters.AddWithValue("@Email", usuario.Email);
                comando.Parameters.AddWithValue("@SenhaHash", usuario.SenhaHash);
                comando.Parameters.AddWithValue("@DataCriacao", DateTime.UtcNow);

                var linhasAfetadas = await comando.ExecuteNonQueryAsync();
                return linhasAfetadas > 0;

            }
            catch (Exception ex)
            {
                throw new Exception($"Erro detalhado no MySql: {ex.Message}");

            }
        }

        public async Task<UsuarioModel?> BuscarPorEmail(string email)
        {
            using var conexao = new MySqlConnection(_connectionString);
            await conexao.OpenAsync();

            var query = "SELECT Id, Nome, Email, SenhaHash FROM usuarios WHERE Email = @Email";
            using var comando = new MySqlCommand(query, conexao);
            comando.Parameters.AddWithValue("@Email", email);

            using var reader = await comando.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new UsuarioModel
                {
                    Id = Convert.ToInt32(reader["Id"]),
                    Nome = reader["Nome"].ToString() ?? string.Empty,
                    Email = reader["Email"].ToString() ?? string.Empty,
                    SenhaHash = reader["SenhaHash"].ToString() ?? string.Empty,

                };
            }



            return null;

        }

    }

}
    







                
           
        
   

