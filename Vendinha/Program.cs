using System.Net.Http.Json;
using Vendinha.Models;

using var http = new HttpClient
{
    BaseAddress = new Uri("http://localhost:5244/")
};

while (true)
{
    Console.WriteLine("\n---------VENDINHA---------");
    Console.WriteLine("1- Listar clientes");
    Console.WriteLine("2- Pesquisar cliente");
    Console.WriteLine("3- Cadastrar cliente");
    Console.WriteLine("4- Atualizar cliente");
    Console.WriteLine("5- Excluir cliente");
    Console.WriteLine("6- Cadastrar dívida");
    Console.WriteLine("7- Listar dívidas de um cliente");
    Console.WriteLine("8- Pagar dívida");
    Console.WriteLine("0- Sair");
    Console.Write("Escolha uma opção: ");

    var op = Console.ReadLine();
    if (op == "0") break;

    try
    {
        switch (op)
        {
            case "1":
                await ListarClientes("api/clientes?page=1");
                break;

            case "2":
                Console.Write("Digite a pesquisa: ");
                var pesquisa = Console.ReadLine();
                await ListarClientes($"api/clientes?pesquisa={pesquisa}&page=1");
                break;

            case "3":
                var novo = LerDadosCliente();
                var respCriar = await http.PostAsJsonAsync("api/clientes", novo);
                await ExibirResposta(respCriar);
                break;

            case "4":
                var atualizado = LerDadosCliente();
                var respAtualizar = await http.PutAsJsonAsync("api/clientes", atualizado);
                await ExibirResposta(respAtualizar);
                break;

            case "5":
                Console.Write("CPF do cliente a excluir: ");
                var cpfExcluir = Console.ReadLine();
                var reqDelete = new HttpRequestMessage(HttpMethod.Delete, "api/clientes")
                {
                    Content = JsonContent.Create(new { CPF = cpfExcluir })
                };
                var respExcluir = await http.SendAsync(reqDelete);
                await ExibirResposta(respExcluir);
                break;

            case "6":
                Console.Write("CPF do cliente: ");
                var cpfDivida = Console.ReadLine() ?? "";
                Console.Write("Valor da dívida: ");
                float.TryParse(Console.ReadLine(), out var valor);

                var novaDivida = new Divida { CPF = cpfDivida, Valor = valor };
                var respDivida = await http.PostAsJsonAsync("api/dividas", novaDivida);
                await ExibirResposta(respDivida);
                break;

            case "7":
                Console.Write("CPF do cliente: ");
                var cpfConsulta = Console.ReadLine();
                var dividas = await http.GetFromJsonAsync<List<Divida>>($"api/dividas/{cpfConsulta}");
                if (dividas != null)
                {
                    foreach (var d in dividas)
                    {
                        var status = d.Paga ? $"Paga em {d.DataPagamento:dd/MM/yyyy}" : "EM ABERTO";
                        Console.WriteLine($"ID: {d.Id}\nValor: R${d.Valor:F2}\nCriada: {d.DataCriacao:dd/MM/yyyy}\nStatus: {status}");
                    }
                }
                break;

            case "8":
                Console.Write("ID da dívida que será paga: ");
                int.TryParse(Console.ReadLine(), out var idDivida);
                var respPagar = await http.PatchAsJsonAsync("api/dividas/pagar", new { Id = idDivida });
                await ExibirResposta(respPagar);
                break;

            default:
                Console.WriteLine("Opção inválida.");
                break;
        }
    }
    catch (HttpRequestException)
    {
        Console.WriteLine("Erro: Não foi possível conectar à API.");
    }
}

Cliente LerDadosCliente()
{
    Console.Write("CPF: ");
    var cpf = Console.ReadLine() ?? "";
    Console.Write("Nome completo: ");
    var nome = Console.ReadLine() ?? "";
    Console.Write("Data de Nascimento (aaaa-mm-dd): ");
    DateTime.TryParse(Console.ReadLine(), out var dataNasc);
    Console.Write("E-mail (OPCIONAL): ");
    var email = Console.ReadLine();

    return new Cliente
    {
        CPF = cpf,
        Nome = nome,
        DataNascimento = dataNasc,
        Email = email
    };
}

async Task ListarClientes(string url)
{
    var clientes = await http.GetFromJsonAsync<List<Cliente>>(url);
    if (clientes == null || clientes.Count == 0)
    {
        Console.WriteLine("Nenhum cliente encontrado.");
        return;
    }

    foreach (var c in clientes)
    {
        Console.WriteLine($"CPF: {c.CPF}\n" +
                          $"Nome: {c.Nome}\n" +
                          $"Idade: {c.Idade} anos\n" +
                          $"E-mail: {c.Email ?? "não possui"}\n" +
                          $"Total Dívidas: R$ {c.TotalDividas:F2}\n" +
                          $"---------");
    }
}

async Task ExibirResposta(HttpResponseMessage response)
{
    var conteudo = await response.Content.ReadAsStringAsync();
    if (response.IsSuccessStatusCode)
    {
        Console.WriteLine($"Sucesso ({(int)response.StatusCode}): {conteudo}");
    }
    else
    {
        Console.WriteLine($"Erro ({(int)response.StatusCode}): {conteudo}");
    }
}