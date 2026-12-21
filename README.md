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

## Checkout demonstrativo

O checkout exige autenticação JWT e utiliza o carrinho do usuário identificado pelo token. Não há cobrança real nem armazenamento de dados de cartão; Pix e cartão são aprovados automaticamente para demonstração.

- `POST /api/Orders`: cria um pedido a partir do carrinho e do endereço enviado.
- `GET /api/Orders`: lista os pedidos do usuário autenticado.
- `GET /api/Orders/{orderId}`: consulta um pedido do usuário autenticado.

Exemplo de corpo para `POST /api/Orders`:

```json
{
  "paymentMethod": "Pix",
  "address": {
    "fullName": "Laura Romano",
    "zipCode": "01000-000",
    "street": "Rua das Flores",
    "number": "123",
    "complement": "Apartamento 4",
    "neighborhood": "Centro",
    "city": "São Paulo",
    "state": "SP"
  }
}
```

A forma de pagamento aceita `Pix` ou `Card`. O total, os itens e os preços são calculados pelo backend.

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

