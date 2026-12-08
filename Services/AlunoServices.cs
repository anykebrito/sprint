using backendbiblioteca.DTO;
using backendbiblioteca.Repositories;
using backendbiblioteca.Controllers;

namespace backendbiblioteca.Services;

public class AlunoService
{
    private readonly AlunoRepository _repository;

    public AlunoService(AlunoRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<AlunoDto>> ListarAtivosAsync()
    {
        List<AlunoDto> alunos =
            await _repository.ListarAtivosAsync();

        List<AlunoDto> alunosDto =
            new List<AlunoDto>();

        foreach (AlunoDto aluno in alunos)
        {
            AlunoDto alunoDto =
                new AlunoDto(
                    aluno.IdAluno,
                    aluno.Matricula,
                    aluno.Nome,
                    aluno.DataNascimento,
                    aluno.Email,
                    aluno.Telefone
                );

            alunosDto.Add(alunoDto);
        }

        return alunosDto;
    }
}