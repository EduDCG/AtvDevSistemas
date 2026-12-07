using Microsoft.AspNetCore.Mvc;
using Vendinha.Models;
using Vendinha.Services;

namespace Vendinha.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DividasController : ControllerBase
{
    private DividaService service;
    public DividasController(DividaService service)
    {
        this.service = service;
    }
    
    // GET
    [HttpGet("{cpf}")]
    public IActionResult ConsultarPorCliente(string cpf)
    {
        var dividas = service.ConsultarPorCliente(cpf);
        return Ok(dividas);
    }
    
    // POST
    [HttpPost]
    public IActionResult Criar([FromBody] Divida divida)
    {
        if (service.Criar(divida, out var erros))
        {
            return Ok(divida);
        }

        return UnprocessableEntity(erros);
    }
    
    // PATCH
    [HttpPatch("pagar")]
    public IActionResult Pagar([FromBody] Divida divida)
    {
        if (service.MarcarComoPaga(divida.Id, out var erros))
        {
            return Ok(new { mensagem = "Dívida marcada como paga com sucesso." });
        }

        return UnprocessableEntity(erros);
    }
    
}