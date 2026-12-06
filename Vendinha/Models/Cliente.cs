using System.ComponentModel.DataAnnotations;


namespace Vendinha.Models;

public class Cliente
{
    
    [Required, StringLength(11)]
    public string CPF { get; set; }
    
    [StringLength(200)]
    public string Nome { get; set; } = string.Empty;
    
    public DateTime DataNascimento { get; set; }
    
    private string? _email;
    [EmailAddress]
    public String? Email
    {
        get { return _email; }
        set { _email = string.IsNullOrWhiteSpace(value) ? null : value.ToLower().Trim(); }
    }

    public int Idade
    {
        get
        {
            var hoje = DateTime.Today;
            var idade = hoje.Year - DataNascimento.Year;
            var hojeAnoNascimento = hoje.AddYears(-idade);
            if (DataNascimento > hojeAnoNascimento)
            {
                idade--;
            }
            return idade;

        }
    }

    public List<Divida> Dividas { get; set; } = new();

    public float TotalDividas
    {
        get
        {
            return Dividas
                .Where(d => !d.Paga)
                .Sum(d => d.Valor);
        }
    }
    
}