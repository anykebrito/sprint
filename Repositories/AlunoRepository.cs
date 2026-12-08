
using backendbiblioteca.Data;
using Npgsql;
using backendbiblioteca.Model;
using backendbiblioteca.Services;
using backendbiblioteca.DTO;

namespace backendbiblioteca.Repositories;

public class AlunoRepository
{
    private readonly ConexaoBanco _conexaobanco;

    public AlunoRepository(ConexaoBanco conexaoBanco)
    {
        _conexaobanco = conexaoBanco;
    }

    public async Task<List<AlunoDto>> ListarAtivosAsync()
    {
        List<AlunoDto> alunos = new List<AlunoDto>();

        await using NpgsqlConnection conexao =
            await _conexaobanco.CriarConexaoAsync();

        const string sql = """
            SELECT
            id_aluno,
            matricula,
            nome,
            data_nascimento,
            email,
            telefone
            FROM aluno
            ORDER BY nome, id_aluno;
            """;

        await using NpgsqlCommand comando =
            new NpgsqlCommand(sql, conexao);

        await using NpgsqlDataReader leitor =
            await comando.ExecuteReaderAsync();

        while (await leitor.ReadAsync())
        {
            int idAluno = leitor.GetInt32(0);
            string matricula = leitor.GetString(1);
            string nome = leitor.GetString(2);
            DateOnly? dataNascimento = null;
            string email = leitor.GetString(4);
            string? telefone = null;

            if (!leitor.IsDBNull(3))
            {
                dataNascimento = leitor.GetFieldValue<DateOnly>(3);
            }

            if (!leitor.IsDBNull(5))
            {
                telefone = leitor.GetString(5);
            }

            AlunoDto aluno = new AlunoDto(
                idAluno,
                matricula,
                nome,
                dataNascimento,
                email,
                telefone
            );

            alunos.Add(aluno);
        }

        return alunos;
    }
}