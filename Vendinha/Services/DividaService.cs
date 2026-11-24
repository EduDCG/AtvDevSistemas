using System.ComponentModel.DataAnnotations;
using Vendinha.Contexts;
using Vendinha.Models;

namespace Vendinha.Services;

public class DividaService
{
    private VendinhaDbContext context;

    public DividaService(VendinhaDbContext context)
    {
        this.context = context;
    }
    
    public List<Divida> ConsultarPorCliente(string cpf)
    {
        cpf = cpf.Replace(".", "").Replace("-", "").Trim();

        return context.Dividas
            .Where(d => d.CPF == cpf)
            .OrderBy(d => d.Paga) // Mostra a dívida em aberto (false) no topo
            .ThenByDescending(d => d.DataCriacao)
            .ToList();
    }
    
    public bool Criar(Divida divida, out List<ValidationResult> erros)
    {
        if (!Validar(divida, out erros))
        {
            return false;
        }

        divida.Paga = false;
        divida.DataCriacao = DateTime.UtcNow;
        // Inicializa em UTC para o PostgreSQL aceitar antes do pagamento
        divida.DataPagamento = DateTime.SpecifyKind(DateTime.MinValue, DateTimeKind.Utc);

        context.Dividas.Add(divida);
        context.SaveChanges();
        return true;
    }
    
    public bool Validar(Divida divida, out List<ValidationResult> erros)
    {
        var vcontext = new ValidationContext(divida);
        erros = new List<ValidationResult>();
        var valida = Validator.TryValidateObject(divida, vcontext, erros, true);

        if (divida.Valor <= 0)
        {
            erros.Add(new ValidationResult("O valor da dívida deve ser maior que zero", ["Valor"]));
            valida = false;
        }

        if (!string.IsNullOrEmpty(divida.CPF))
        {
            divida.CPF = divida.CPF.Replace(".", "").Replace("-", "").Trim();

            var clienteExiste = context.Clientes.Any(c => c.CPF == divida.CPF);
            if (!clienteExiste)
            {
                erros.Add(new ValidationResult($"Cliente não encontrado para o CPF {divida.CPF}", ["CPF"]));
                valida = false;
            }

            // um cliente só pode ter uma dívida em aberto
            var possuiDividaAberta = context.Dividas
                .Any(d => d.CPF == divida.CPF && !d.Paga);

            if (possuiDividaAberta)
            {
                erros.Add(new ValidationResult("Este cliente já possui uma dívida em aberto", ["CPF"]));
                valida = false;
            }
        }

        return valida;
    }

    // coloca a dívida como paga 
    public bool MarcarComoPaga(int id, out List<ValidationResult> erros)
    {
        erros = new List<ValidationResult>();
        var divida = context.Dividas.FirstOrDefault(d => d.Id == id);

        if (divida == null)
        {
            erros.Add(new ValidationResult("Dívida não encontrada", ["Id"]));
            return false;
        }

        if (divida.Paga)
        {
            erros.Add(new ValidationResult("Esta dívida já está paga", ["Paga"]));
            return false;
        }

        divida.Paga = true;
        divida.DataPagamento = DateTime.UtcNow;
        context.SaveChanges();
        
        return true;
    }
}