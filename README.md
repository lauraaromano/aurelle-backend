# Aurélle Backend

API do projeto de e-commerce de cosméticos Aurélle.

## Tecnologias

- C#
- ASP.NET Core
- Entity Framework Core
- MySQL
- XAMPP
- xUnit

## Estrutura

- `Aurelle.Api`: endpoints e configuração da API
- `Aurelle.Data`: contexto do Entity Framework e configurações de persistência
- `Aurelle.Model`: entidades e modelos da aplicação
- `Aurelle.Repository`: acesso aos dados
- `Aurelle.Service`: regras de negócio
- `Aurelle.Tests`: testes automatizados

## Banco de dados local

O projeto utiliza MySQL executado pelo XAMPP.

Banco esperado:

```text
aurelle

{
  "name": "Glow Face Serum",
  "description": "Sérum facial hidratante para uma rotina de autocuidado.",
  "price": 89.90,
  "stockQuantity": 20,
  "imageUrl": "https://exemplo.com/glow-face-serum.png"
}

crl + f5
