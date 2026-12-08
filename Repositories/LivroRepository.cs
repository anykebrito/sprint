using backendbiblioteca.Data;
using backendbiblioteca.DTO;
using backendbiblioteca.Model;
using Npgsql;

namespace backendbiblioteca.Repositories;

public class LivroRepository
{
    private readonly ConexaoBanco _conexaoBanco;

    public LivroRepository(ConexaoBanco conexaoBanco)
    {
        _conexaoBanco = conexaoBanco;
    }

    public async Task<List<LivroDto>> ListarAtivosAsync()
    {
        List<LivroDto> Livros = new List<LivroDto>();

        await using NpgsqlConnection conexao =
            await _conexaoBanco.CriarConexaoAsync();

        const string sql = """
            SELECT
            id_livro,
            titulo,
            autor,
            editora,
            ano_publicacao,
            isbn,
            quantidade_total,
            quantidade_disponivel
            FROM livro
            ORDER BY titulo, id_livro;
            """;

        await using NpgsqlCommand comando =
            new NpgsqlCommand(sql, conexao);

        await using NpgsqlDataReader leitor =
            await comando.ExecuteReaderAsync();

        while (await leitor.ReadAsync())
        {
            int id_livro = leitor.GetInt32(0);
            string titulo = leitor.GetString(1);
            string autor = leitor.GetString(2);
            string editora = leitor.GetString(3);
            int? ano_publicacao = null;
            string isbn = leitor.GetString(5);
            int quantidade_total = leitor.GetInt32(6);
            int quantidade_disponivel = leitor.GetInt32(7);

            if (!leitor.IsDBNull(4))
            {
                ano_publicacao = leitor.GetInt32(4);
            }

            LivroDto livro = new LivroDto(
                id_livro,
                titulo,
                autor,
                editora,
                ano_publicacao,
                isbn,
                quantidade_total,
                quantidade_disponivel
            );

            Livros.Add(livro);
        }

        return Livros;
    }
}