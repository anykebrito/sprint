using System.ComponentModel.DataAnnotations;
using backendbiblioteca.DTO;

namespace backendbiblioteca.Model;

public class Aluno
{
    private int _idAluno;
    private int _matricula;
    private string _nome = string.Empty;
    private DateOnly? _dataNascimento;
    private string _email = string.Empty;
    private string? _telefone;


public int IdAluno
    {
        get
        {
            return IdAluno;
        }
        private set
        {
            if (value < 0)
            {
                throw new ArgumentException("ID inválido.");
            }

            _idAluno = value;
        }

    }

    public int Matricula
    {
        get
        {
            return Matricula;
        }
        private set
        {
            if (value < 0)
            {
                throw new ArgumentException("Matrícula inválida.");
            }

            _matricula = value;
        }
    }

    public string Nome
    {
        get
        {
            return _nome;
        }
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Nome obrigatório.");
            }

            if (value.Trim().Length > 100)
            {
                throw new ArgumentException(
                    "Nome deve possuir no máximo 100 caracteres."
                );
            }

            _nome = value.Trim();
        }
    }

    public DateOnly? DataNascimento
    {
        get
        {
            return _dataNascimento;
        }
        private set
        {
            if (value > DateOnly.FromDateTime(DateTime.Today))
            {
                throw new ArgumentException(
                    "Data de nascimento não pode ser futura."
                );
            }

            _dataNascimento = value;
        }
    }

    public string Email
    {
        get
        {
            return _email;
        }
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("E-mail obrigatório.");
            }

            value = value.Trim().ToLowerInvariant();

            if (value.Length > 150)
            {
                throw new ArgumentException(
                    "E-mail deve possuir no máximo 150 caracteres."
                );
            }

            if (!new EmailAddressAttribute().IsValid(value))
            {
                throw new ArgumentException("E-mail inválido.");
            }

            _email = value;
        }
    }

    public string? Telefone
    {
        get
        {
            return _telefone;
        }
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                _telefone = null;
            }
            else
            {
                if (value.Trim().Length > 15)
                {
                    throw new ArgumentException(
                        "Telefone deve possuir no máximo 15 caracteres."
                    );
                }

                _telefone = value.Trim();
            }
        }
    }

}
