# Sistema de Biblioteca - ASP.NET Core Web API

Projeto desenvolvido para o trabalho prático de **Plataforma de Desenvolvimento de Software**.

## Objetivo

Criar uma API RESTful para gerenciamento de uma biblioteca, utilizando **C#**, **ASP.NET Core**, **Entity Framework Core**, **SQLite** e **Swagger/OpenAPI**.

## Tema escolhido

**Biblioteca**

A escolha do tema se justifica porque uma biblioteca precisa controlar livros, autores, categorias, usuários e empréstimos. Esse domínio permite trabalhar com entidades relacionadas e operações completas de CRUD.

## Entidades do sistema

- **Autor**: representa o escritor de um livro.
- **Categoria**: representa o gênero ou classificação do livro.
- **Livro**: representa o livro cadastrado na biblioteca.
- **Usuário**: representa a pessoa que pode pegar livros emprestados.
- **Empréstimo**: representa o empréstimo de um livro para um usuário.

## Relacionamentos

- **Autor 1:N Livro**: um autor pode ter vários livros.
- **Categoria 1:N Livro**: uma categoria pode ter vários livros.
- **Usuário 1:N Empréstimo**: um usuário pode ter vários empréstimos.
- **Livro 1:N Empréstimo**: um livro pode aparecer em vários empréstimos.
- **Usuário N:M Livro por meio de Empréstimo**: vários usuários podem pegar vários livros emprestados ao longo do tempo.

## Tecnologias utilizadas

- C#
- ASP.NET Core
- Entity Framework Core
- SQLite
- Swagger/OpenAPI

## Endpoints principais

### Autores

- `GET /autores`
- `GET /autores/{id}`
- `POST /autores`
- `PUT /autores/{id}`
- `DELETE /autores/{id}`

### Categorias

- `GET /categorias`
- `GET /categorias/{id}`
- `POST /categorias`
- `PUT /categorias/{id}`
- `DELETE /categorias/{id}`

### Livros

- `GET /livros`
- `GET /livros/{id}`
- `POST /livros`
- `PUT /livros/{id}`
- `DELETE /livros/{id}`

### Usuários

- `GET /usuarios`
- `GET /usuarios/{id}`
- `POST /usuarios`
- `PUT /usuarios/{id}`
- `DELETE /usuarios/{id}`

### Empréstimos

- `GET /emprestimos`
- `GET /emprestimos/{id}`
- `POST /emprestimos`
- `PUT /emprestimos/{id}`
- `DELETE /emprestimos/{id}`

## Funcionalidades implementadas

- CRUD completo para todas as entidades.
- Validações básicas.
- Tratamento de erros com mensagens amigáveis.
- Seed de dados iniciais.
- Banco de dados SQLite.
- Documentação via Swagger/OpenAPI.
