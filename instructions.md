# Como executar

## Pre-requisitos
- .NET SDK 10.0

## Subir a API
1. Na raiz do projeto, executar:
```bash
dotnet run --launch-profile http
```
2. Base URL da API (tua porta):
```text
http://localhost:5223
```

## Executar testes
```bash
dotnet test APITest.Tests/APITest.Tests.csproj /p:UseAppHost=false
```

## Endpoints
- `GET /api/pedido`
- `GET /api/pedido/{pedido}`
- `POST /api/pedido`
- `PUT /api/pedido/{pedido}`
- `DELETE /api/pedido/{pedido}`
- `POST /api/status`

## Requests (curl)

### 1) Criar pedido (POST /api/pedido)
```bash
curl -X POST http://localhost:5223/api/pedido \
  -H "Content-Type: application/json" \
  -d '{
    "pedido":"123456",
    "itens":[
      { "descricao":"Item A", "precoUnitario":10, "qtd":1 },
      { "descricao":"Item B", "precoUnitario":5, "qtd":2 }
    ]
  }'
```

### 2) Listar pedidos (GET /api/pedido)
```bash
curl http://localhost:5223/api/pedido
```

### 3) Obter pedido por codigo (GET /api/pedido/{pedido})
```bash
curl http://localhost:5223/api/pedido/123456
```

### 4) Atualizar pedido (PUT /api/pedido/{pedido})
```bash
curl -X PUT http://localhost:5223/api/pedido/123456 \
  -H "Content-Type: application/json" \
  -d '{
    "pedido":"123456",
    "itens":[
      { "descricao":"Item C", "precoUnitario":3, "qtd":5 }
    ]
  }'
```

### 5) Remover pedido (DELETE /api/pedido/{pedido})
```bash
curl -X DELETE http://localhost:5223/api/pedido/123456
```

### 6) Avaliar status aprovado (POST /api/status)
```bash
curl -X POST http://localhost:5223/api/status \
  -H "Content-Type: application/json" \
  -d '{
    "status":"APROVADO",
    "itensAprovados":3,
    "valorAprovado":20,
    "pedido":"123456"
  }'
```

### 7) Avaliar status reprovado (POST /api/status)
```bash
curl -X POST http://localhost:5223/api/status \
  -H "Content-Type: application/json" \
  -d '{
    "status":"REPROVADO",
    "itensAprovados":0,
    "valorAprovado":0,
    "pedido":"123456"
  }'
```

### 8) Avaliar pedido invalido (POST /api/status)
```bash
curl -X POST http://localhost:5223/api/status \
  -H "Content-Type: application/json" \
  -d '{
    "status":"APROVADO",
    "itensAprovados":1,
    "valorAprovado":1,
    "pedido":"123456-N"
  }'
```

Nota sobre o cenario #6 do README:
- Quando o pedido não existe, a API retorna `CODIGO_PEDIDO_INVALIDO` e mantém no campo `pedido` o mesmo codigo recebido na requisição (normalizado com `Trim`).
- Exemplo correto:
```json
{
  "pedido": "123456-N",
  "status": ["CODIGO_PEDIDO_INVALIDO"]
}
```

### 9) Avaliar APROVADO_VALOR_A_MENOR (POST /api/status)
```bash
curl -X POST http://localhost:5223/api/status \
  -H "Content-Type: application/json" \
  -d '{
    "status":"APROVADO",
    "itensAprovados":3,
    "valorAprovado":10,
    "pedido":"123456"
  }'
```

### 10) Avaliar APROVADO_VALOR_A_MAIOR e APROVADO_QTD_A_MAIOR (POST /api/status)
```bash
curl -X POST http://localhost:5223/api/status \
  -H "Content-Type: application/json" \
  -d '{
    "status":"APROVADO",
    "itensAprovados":4,
    "valorAprovado":21,
    "pedido":"123456"
  }'
```

### 11) Avaliar APROVADO_QTD_A_MENOR (POST /api/status)
```bash
curl -X POST http://localhost:5223/api/status \
  -H "Content-Type: application/json" \
  -d '{
    "status":"APROVADO",
    "itensAprovados":2,
    "valorAprovado":20,
    "pedido":"123456"
  }'
```

### 12) Avaliar APROVADO_QTD_A_MAIOR (POST /api/status)
```bash
curl -X POST http://localhost:5223/api/status \
  -H "Content-Type: application/json" \
  -d '{
    "status":"APROVADO",
    "itensAprovados":4,
    "valorAprovado":20,
    "pedido":"123456"
  }'
```
