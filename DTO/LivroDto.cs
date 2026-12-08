
namespace backendbiblioteca.DTO;

public class LivroDto
{
    public int IdLivro { get; set; }
    public string Titulo { get; set; }
    public string Autor { get; set; }
    public string Editora { get; set; }
    public int? AnoPublicacao { get; set; }
    public string Isbn { get; set; }
    public int QuantidadeTotal { get; set; }
    public int QuantidadeDisponivel { get; set; }

    public LivroDto(
        int idLivro,
        string titulo,
        string autor,
        string editora,
        int? anoPublicacao,
        string isbn,
        int quantidadeTotal,
        int quantidadeDisponivel)
    {
        IdLivro = idLivro;
        Titulo = titulo;
        Autor = autor;
        Editora = editora;
        AnoPublicacao = anoPublicacao;
        Isbn = isbn;
        QuantidadeTotal = quantidadeTotal;
        QuantidadeDisponivel = quantidadeDisponivel;
    }
}
