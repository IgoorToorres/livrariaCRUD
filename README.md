# livrariaCRUD

API simples em .NET/C# para estudar um CRUD de livros.

O projeto permite cadastrar, listar, buscar, atualizar e remover livros usando uma lista em memoria como "banco" local. Os dados somem quando a API e reiniciada.

## Tecnologias

- .NET 10
- ASP.NET Core Web API
- Swagger / Swashbuckle
- C#

## Como rodar

Entre na pasta do projeto:

```bash
cd livrariaCRUD
```

Restaure as dependencias:

```bash
dotnet restore
```

Rode a API:

```bash
dotnet run
```

Por padrao, o projeto sobe em:

```text
http://localhost:5100
```

## Como visualizar no Swagger

Com a API rodando, abra no navegador:

```text
http://localhost:5100/swagger
```

O Swagger mostra os endpoints disponiveis e permite testar as requisicoes direto pelo navegador.

## Endpoints principais

Base da API:

```text
/api/library
```

Endpoints:

```text
GET    /api/library
GET    /api/library/{id}
POST   /api/library
PUT    /api/library/{id}
DELETE /api/library/{id}
```

## Exemplo para criar um livro

No endpoint `POST /api/library`, envie um JSON assim:

```json
{
  "title": "Clean Code",
  "author": "Robert C. Martin",
  "genre": 7,
  "price": 99.9,
  "stock": 10
}
```

O campo `id` nao precisa ser enviado. Ele e gerado automaticamente pela classe `Book` usando `Guid.NewGuid()`.

## Generos disponiveis

O campo `genre` usa um enum:

```text
1 - Romance
2 - Ficcao
3 - Fantasia
4 - Suspense
5 - Terror
6 - Biografia
7 - Tecnologia
```

## Regras simples do projeto

A classe `Book` valida regras do proprio livro:

- titulo obrigatorio
- titulo entre 2 e 120 caracteres
- autor obrigatorio
- autor entre 2 e 120 caracteres
- genero precisa existir no enum
- preco nao pode ser negativo
- estoque nao pode ser negativo

O `BookRepository` guarda os livros em memoria e valida regras da lista:

- nao permite cadastrar dois livros com mesmo titulo e mesmo autor
- busca livro por `id`
- atualiza livro existente
- remove livro existente

O `LibraryController` recebe as requisicoes HTTP, chama o repository e devolve as respostas da API.

## Estrutura principal

```text
controllers/
  BaseController.cs
  LibraryController.cs

models/
  Book.cs
  Enums/
    Genre.cs

repositories/
  BookRepository.cs

Communication/
  Requests/
    RequestCreateBookJson.cs
  Responses/
    ResponseBookJson.cs

Presenters/
  BookPresenter.cs
```

## Observacao

Este projeto ainda nao usa banco de dados real. A lista de livros fica somente na memoria da aplicacao.
