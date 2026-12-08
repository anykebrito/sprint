using backendbiblioteca.DTO;
using backendbiblioteca.Model;
using backendbiblioteca.Repositories;

namespace backendbiblioteca.Services;

public class LivroServices
{
    private readonly LivroRepository _repository;

    public LivroServices(LivroRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<LivroDto>> ListarAtivosAsync()
    {
        List<LivroDto> livros =
            await _repository.ListarAtivosAsync();

        List<LivroDto> livrosDto =
            new List<LivroDto>();

        foreach (LivroDto livro in livros)
        {
            LivroDto livroDto =
                new LivroDto(
                    livro.IdLivro,
                    livro.Titulo,
                    livro.Autor,
                    livro.Editora,
                    livro.AnoPublicacao,
                    livro.Isbn,
                    livro.QuantidadeTotal,
                    livro.QuantidadeDisponivel
                );

            livrosDto.Add(livroDto);
        }

        return livrosDto;
    }
}