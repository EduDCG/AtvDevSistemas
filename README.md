
# Vendinha
Projeto de Plataforma de Desenvolvimento de Sistemas em C#


## Estrutura do Projeto

- **`Vendinha`**: Biblioteca de classes com Modelos (`Cliente`, `Divida`), Contexto (`VendinhaDbContext`), Serviços (`ClienteService`, `DividaService`) e programa de Console (`Program.cs`) que consome a API via `HttpClient`.

- **`Vendinha.Api/`**: Projeto Web API contendo os Controllers (`ClientesController`, `DividasController`) e configuração de injeção de dependência (`Program.cs`).



## Configuração e Execução

### 1. Banco de Dados (PostgreSQL)

Crie um banco de dados chamado `vendinha` e execute o script SQL abaixo para criar as tabelas:
```sql
CREATE  TABLE clientes (
cpf VARCHAR(11)  PRIMARY  KEY,
nome VARCHAR(100)  NOT  NULL,
data_nascimento TIMESTAMP  WITH  TIME  ZONE  NOT  NULL,
email VARCHAR(100)
);

CREATE  TABLE dividas (
id SERIAL PRIMARY  KEY,
valor REAL  NOT  NULL,
paga BOOLEAN NOT  NULL  DEFAULT  FALSE,
data_criacao TIMESTAMP  WITH  TIME  ZONE  NOT  NULL,
data_pagamento TIMESTAMP  WITH  TIME  ZONE,
cpf VARCHAR(11)  NOT  NULL  REFERENCES clientes(cpf)
);

```
### 2. Configuração de appsettings.json

Verifique se Vendinha.Api/appsettings.json está configurado com o seu postgres:

```json
{
"ConnectionStrings": {
	"DefaultConnection": "Host=localhost;Database=vendinha;Username=postgres;Password=sua_senha"
	}
}

```

### 3. Execute a aplicação
* Execute Vendinha.api>Program.cs primeiro para ativar a API
* Após isso, se desejar, execute o Program.cs de Vendinha para utilizar o programa de console que consome a API.

## Rotas da API
### Clientes
- Listar clientes:
	
	    GET /api/clientes?pesquisa={texto}&page={num}
- Consultar cliente por CPF:
	
	    GET /api/clientes/{cpf}
- Cadastrar cliente:
 
	    POST /api/clientes
- Atualizar cliente:

		PUT	/api/clientes
- Excluir cliente:
 
		DELETE /api/clientes	

### Dívidas
- Listar dívidas de um cliente:
	
	    GET /api/dividas/{cpf}
- Registrar dívida:
	
	    POST /api/dividas
- Marcar dívida como paga:
 
	    PATCH /api/dividas/pagar





