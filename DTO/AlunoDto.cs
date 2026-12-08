
namespace backendbiblioteca.DTO;

public class AlunoDto
{
    public int IdAluno { get; set; }
    public string Matricula { get; set; }
    public string Nome { get; set; }
    public DateOnly? DataNascimento { get; set; }
    public string Email { get; set; }
    public string? Telefone { get; set; }

    public AlunoDto(
        int idAluno,
        string matricula,
        string nome,
        DateOnly? dataNascimento,
        string email,
        string? telefone)
    {
        IdAluno = idAluno;
        Matricula = matricula;
        Nome = nome;
        DataNascimento = dataNascimento;
        Email = email;
        Telefone = telefone;
    }

    public AlunoDto(
        string matricula,
        string nome,
        DateOnly? dataNascimento,
        string email,
        string? telefone)

    {
        Matricula = matricula;
        Nome = nome;
        DataNascimento = dataNascimento;
        Email = email;
        Telefone = telefone;
    }
}
