# Diagrama ER - Sistema de Biblioteca

```mermaid
erDiagram
    AUTOR ||--o{ LIVRO : escreve
    CATEGORIA ||--o{ LIVRO : classifica
    USUARIO ||--o{ EMPRESTIMO : realiza
    LIVRO ||--o{ EMPRESTIMO : participa

    AUTOR {
        int Id PK
        string Nome
        string Nacionalidade
        DateTime DataNascimento
    }

    CATEGORIA {
        int Id PK
        string Nome
        string Descricao
    }

    LIVRO {
        int Id PK
        string Titulo
        int AnoPublicacao
        string ISBN
        int AutorId FK
        int CategoriaId FK
    }

    USUARIO {
        int Id PK
        string Nome
        string Email
        string Telefone
        DateTime DataCadastro
    }

    EMPRESTIMO {
        int Id PK
        int UsuarioId FK
        int LivroId FK
        DateTime DataEmprestimo
        DateTime DataDevolucaoPrevista
        DateTime DataDevolucaoEfetiva
    }
```

## Relacionamento N:M

O relacionamento N:M acontece entre **Usuário** e **Livro**, usando a entidade intermediária **Empréstimo**.

- Um usuário pode pegar vários livros emprestados.
- Um livro pode ser emprestado para vários usuários em momentos diferentes.
