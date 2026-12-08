using System.ComponentModel.DataAnnotations;

namespace backendbiblioteca.Model;

public class Livro
{
    private int _idLivro;
    private string _titulo = string.Empty;
    private string _autor = string.Empty;
    private string _editora = string.Empty;
    private int? _anoPublicacao;
    private string _isbn = string.Empty;
    private int _quantidadeTotal;
    private int _quantidadeDisponivel;

    public int IdLivro
    {
        get
        {
            return _idLivro;
        }
        private set
        {
            if (value < 0)
            {
                throw new ArgumentException("ID inválido.");
            }

            _idLivro = value;
        }
    }

    public string Titulo
    {
        get
        {
            return _titulo;
        }
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Título obrigatório.");
            }

            if (value.Trim().Length > 100)
            {
                throw new ArgumentException(
                    "Título deve possuir no máximo 100 caracteres."
                );
            }

            _titulo = value.Trim();
        }
    }

    public string Autor
    {
        get
        {
            return _autor;
        }
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Autor obrigatório.");
            }

            if (value.Trim().Length > 100)
            {
                throw new ArgumentException(
                    "Autor deve possuir no máximo 100 caracteres."
                );
            }

            _autor = value.Trim();
        }
    }

    public string Editora
    {
        get
        {
            return _editora;
        }
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Editora obrigatório.");
            }

            if (value.Trim().Length > 100)
            {
                throw new ArgumentException(
                    "Editora deve possuir no máximo 100 caracteres."
                );
            }

            _editora = value.Trim();
        }
    }

    public int? AnoPublicacao
    {
        get
        {
            return _anoPublicacao;
        }
        private set
        {
            if (value > DateTime.Today.Year)
            {
                throw new ArgumentException(
                    "Ano de publicação não pode ser futura."
                );
            }

            _anoPublicacao = value;
        }
    }

    public string Isbn
    {
        get
        {
            return _isbn;
        }
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("ISBN inválido.");
            }

            _isbn = value;
        }
    }

    public int QuantidadeTotal
    {
        get
        {
            return _quantidadeTotal;
        }
        private set
        {
            if (value < 0)
            {
                throw new ArgumentException("Quantidade inválida.");
            }

            _quantidadeTotal = value;
        }
    }

    public int QuantidadeDisponivel
    {
        get
        {
            return _quantidadeDisponivel;
        }
        private set
        {
            if (value < 0)
            {
                throw new ArgumentException("Quantidade inválida.");
            }

            _quantidadeDisponivel = value;
        }
    }
}
