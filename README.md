# 💳 CardNetwork API

API RESTful para validação e identificação de bandeiras de cartões de crédito, desenvolvida com .NET 10 e ASP.NET Core.

## 📋 Sobre o Projeto

O CardNetwork é uma API que permite validar números de cartões de crédito e identificar automaticamente a bandeira (Visa, Mastercard, American Express, etc.) através de padrões de prefixos numéricos. A API utiliza expressões regulares (Regex) para realizar a identificação de forma eficiente e precisa.

## ✨ Funcionalidades

- ✅ Validação de números de cartões de crédito
- 🎯 Identificação automática de bandeiras
- 🔍 Suporte para 8 bandeiras principais:
  - Visa
  - Mastercard
  - American Express
  - Discover
  - Diners Club
  - JCB
  - Elo
  - Unknown (bandeiras não identificadas)
- 📊 Interface interativa com Scalar UI para testes
- 🏗️ Arquitetura baseada em injeção de dependências
- 📝 Documentação OpenAPI integrada

## 🚀 Tecnologias Utilizadas

- **.NET 10** - Framework principal
- **ASP.NET Core** - Framework web
- **C#** - Linguagem de programação
- **Scalar.AspNetCore** - Interface de documentação API
- **OpenAPI** - Especificação da API
- **Regex** - Validação e identificação de padrões

## 📁 Estrutura do Projeto

```
CardNetwork/
├── Controllers/
│   └── CardController.cs        # Controller da API
├── Models/
│   ├── CardNetworkType.cs       # Enum das bandeiras
│   └── CardValidationResponse.cs # DTO de resposta
├── Services/
│   ├── ICardService.cs          # Interface do serviço
│   └── CardService.cs           # Implementação do serviço
├── Properties/
│   └── launchSettings.json      # Configurações de execução
├── appsettings.json             # Configurações da aplicação
├── Program.cs                   # Ponto de entrada
└── CardNetwork.csproj           # Arquivo de projeto
```

## 🛠️ Como Executar

### Pré-requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- Visual Studio 2022 ou VS Code

### Passos

1. **Clone o repositório**
   ```bash
   git clone <url-do-repositorio>
   cd copilot/CardNetwork
   ```

2. **Restaure as dependências**
   ```bash
   dotnet restore
   ```

3. **Execute a aplicação**
   ```bash
   dotnet run
   ```

4. **Acesse a documentação interativa**
   - Scalar UI: `https://localhost:<porta>/scalar/v1`
   - OpenAPI JSON: `https://localhost:<porta>/openapi/v1.json`

## 📡 Endpoints da API

### POST /api/card/{cardNumber}

Valida um número de cartão de crédito e retorna a bandeira identificada.

#### Parâmetros

| Nome | Tipo | Localização | Descrição |
|------|------|-------------|-----------|
| cardNumber | string | path | Número do cartão de crédito (apenas dígitos) |

#### Exemplo de Requisição

```http
POST /api/card/4111111111111111
```

#### Exemplo de Resposta (200 OK)

```json
{
  "isValid": true,
  "network": "Visa"
}
```

```json
{
  "isValid": true,
  "network": "Mastercard"
}
```

```json
{
  "isValid": false,
  "network": "Unknown"
}
```

## 🧪 Exemplos de Teste

### Números de Teste por Bandeira

| Bandeira | Número de Teste |
|----------|----------------|
| Visa | 4111111111111111 |
| Mastercard | 5500000000000004 |
| American Express | 340000000000009 |
| Discover | 6011000000000004 |
| Diners Club | 36000000000008 |
| JCB | 3530111333300000 |
| Elo | 6362970000457013 |

### Usando cURL

```bash
curl -X POST "https://localhost:5001/api/card/4111111111111111"
```

### Usando PowerShell

```powershell
Invoke-RestMethod -Uri "https://localhost:5001/api/card/5500000000000004" -Method Post
```

## 🏛️ Arquitetura

### Camadas da Aplicação

1. **Controller Layer** - Recebe as requisições HTTP
2. **Service Layer** - Contém a lógica de negócio
3. **Model Layer** - Define as estruturas de dados

### Padrões Implementados

- ✅ **Dependency Injection** - Injeção de dependências nativa do .NET
- ✅ **Interface Segregation** - Uso de interfaces para desacoplamento
- ✅ **Single Responsibility** - Cada classe com responsabilidade única
- ✅ **RESTful API** - Seguindo convenções REST

## 🔍 Validação de Bandeiras

A identificação de bandeiras é feita através de expressões regulares que verificam os prefixos dos números:

- **Visa**: Inicia com `4`
- **Mastercard**: Inicia com `51-55` ou `2221-2720`
- **American Express**: Inicia com `34` ou `37`
- **Discover**: Inicia com `6011`, `65`, ou `644-649`
- **Diners Club**: Inicia com `36`, `38`, ou `300-305`
- **JCB**: Inicia com `3528-3589`
- **Elo**: Prefixos específicos como `4011`, `4312`, `5041`, etc.

## 📝 Configuração

### appsettings.json

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```

## 🤝 Contribuindo

Contribuições são bem-vindas! Sinta-se à vontade para:

1. Fazer um fork do projeto
2. Criar uma branch para sua feature (`git checkout -b feature/NovaFuncionalidade`)
3. Commit suas mudanças (`git commit -m 'Adiciona nova funcionalidade'`)
4. Push para a branch (`git push origin feature/NovaFuncionalidade`)
5. Abrir um Pull Request

## 📄 Licença

Este projeto está sob a licença MIT. Veja o arquivo `LICENSE` para mais detalhes.

## 👨‍💻 Autor

Desenvolvido como parte do bootcamp da DIO (Digital Innovation One).

---

⭐ Se este projeto foi útil para você, considere dar uma estrela!
