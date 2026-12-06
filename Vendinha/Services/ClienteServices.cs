using Vendinha.Contexts;
using Vendinha.Models;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Vendinha.Services;

public class ClienteService
{
    private VendinhaDbContext context;

    public ClienteService(VendinhaDbContext context)
    {
        this.context = context;
    }

    public ClienteService() : this(new VendinhaDbContext(ConnectionString))
    {
    }
    
    private const string ConnectionString = 
        "Server=localhost;Port=5432;Database=vendinha;" +
        "User Id=postgres;Password=;";

    
    
    // consultar clientes
    public List<Cliente> Consultar(int page = 1)
    {
        int pageSize = 10;
        int skip = (page - 1) * pageSize;
        
        var resultado = context.Clientes
            .Include(c => c.Dividas)
            .OrderByDescending(cliente => context.Dividas
                .Where(divida => divida.CPF == cliente.CPF && !divida.Paga) // onde dívida tem o CPF do cliente e não foi paga
                .Sum(divida => divida.Valor))
            .ThenBy(cliente => cliente.Nome)
            .Skip(skip)
            .Take(pageSize)
            .ToList();

        return resultado;
    }
    
    public List<Cliente> Consultar(string pesquisa, int page = 1)
    {
        int pageSize = 10;
        int skip = (page - 1) * pageSize;

        var resultado = context.Clientes
            .Where(cliente => cliente.Nome.ToLower().Contains(pesquisa.ToLower())) // contém a pesquisa do método
            .Include(c => c.Dividas)
            .OrderByDescending(cliente => context.Dividas
                .Where(divida => divida.CPF == cliente.CPF && !divida.Paga)
                .Sum(divida => divida.Valor))
            .ThenBy(cliente => cliente.Nome)
            .Skip(skip)
            .Take(pageSize)
            .ToList();

        return resultado;
    }
    
    
    
    // obter cliente por CPF
    public Cliente ObterPorCpf(string cpf)
    {
        cpf = cpf.Replace(".", "").Replace("-", "").Trim();
        var resultado = context.Clientes
            .Where((cliente) => cliente.CPF == cpf)
            .Take(1);
            
        return resultado.SingleOrDefault(); 
    }
    
    
    
    // criar cliente
    public bool Criar(Cliente cliente, out List<ValidationResult> erros)
    {
        if (!Validar(cliente, out erros))
        {
            return false;
        }

        cliente.DataNascimento = cliente.DataNascimento.Date.ToUniversalTime();
        context.Add(cliente);  // INSERT
        context.SaveChanges(); // Commit
        return true;
    }
    
    
    // atualizar cliente
    public bool Atualizar(Cliente cliente, out List<ValidationResult> erros)
    {
        if (!Validar(cliente, out erros, atualizacao: true))
        {
            return false;
        }

        var existente = context.Clientes.First(c => c.CPF == cliente.CPF);
        existente.Nome = cliente.Nome;
        existente.DataNascimento = cliente.DataNascimento.Date.ToUniversalTime();
        existente.Email = cliente.Email;

        context.SaveChanges();
        return true;
    }
    
    // excluir cliente
    public bool Excluir(string cpf, out List<ValidationResult> erros)
    {
        erros = new List<ValidationResult>();
        cpf = cpf?.Replace(".", "").Replace("-", "").Trim();

        var existente = context.Clientes.FirstOrDefault(c => c.CPF == cpf);
        if (existente == null)
        {
            erros.Add(new ValidationResult($"Cliente com CPF {cpf} não encontrado", ["CPF"]));
            return false;
        }

        var dividas = context.Dividas.Where(d => d.CPF == cpf).ToList();
        context.Dividas.RemoveRange(dividas);
        context.Clientes.Remove(existente);
        context.SaveChanges();
        return true;
    }
        
    // validar CPF
    private bool ValidarCpf(string cpf)
    {
        // verifica se tem 11 caracteres e se todos são números
        if (cpf.Length != 11 || !cpf.All(char.IsDigit))
            return false;
        
        // verifica se só possui 1 número repetido
        if (cpf.Distinct().Count() == 1)
            return false;

        // calcula primeiro dígito
        int soma = 0;
        for (int i = 0; i < 9; i++)
        {
            // transforma em inteiro os caractéres e multiplica
            int digito = int.Parse(cpf[i].ToString());
            soma += digito * (10 - i);
        }

        int resto = soma % 11;
        int primeiroDigito = resto < 2 ? 0 : 11 - resto;

        if (int.Parse(cpf[9].ToString()) != primeiroDigito)
            return false;

        // calcula segundo dígito, incluindo o primeiro dígito verificador
        soma = 0;
        for (int i = 0; i < 10; i++)
        {
            int digito = int.Parse(cpf[i].ToString());
            soma += digito * (11 - i);
        }

        resto = soma % 11;
        int segundoDigito = resto < 2 ? 0 : 11 - resto;

        if (int.Parse(cpf[10].ToString()) != segundoDigito)
            return false;

        return true;
    }
        
        
        
    // validar cliente
    public bool Validar(Cliente cliente,
        out List<ValidationResult> erros,
        bool atualizacao = false)
    {
        var vcontext = new ValidationContext(cliente);
        erros = new List<ValidationResult>();
        var valida = Validator.TryValidateObject(cliente, vcontext, erros, true);
            
        if (!string.IsNullOrEmpty(cliente.CPF))
        {
            cliente.CPF = cliente.CPF.Replace(".", "").Replace("-", "").Trim(); 

            if (!ValidarCpf(cliente.CPF))
            {
                erros.Add(new ValidationResult($"O CPF {cliente.CPF} é inválido", ["CPF"]));
                valida = false;
            }
            
        }

        // busca e verifica se já existe CPF na lista clientes
        var existente = context.Clientes.Any(a => a.CPF == cliente.CPF);
        
        if (!atualizacao && existente)
        {
            erros.Add(new ValidationResult($"O CPF {cliente.CPF} já existe", ["CPF"]));
            valida = false;
        }
        
        if (atualizacao && !existente)
        {
            erros.Add(new ValidationResult($"Cliente com CPF {cliente.CPF} não encontrado", ["CPF"]));
            valida = false;
        }
        
        if (string.IsNullOrWhiteSpace(cliente.Nome))
        {
            erros.Add(new ValidationResult("O nome é obrigatório", ["Nome"]));
            valida = false;
        }

        if (cliente.DataNascimento == DateTime.MinValue)
        {
            erros.Add(new ValidationResult("A data de nascimento é obrigatória", ["DataNascimento"]));
            valida = false;
        }

        return valida;
    }

}
    