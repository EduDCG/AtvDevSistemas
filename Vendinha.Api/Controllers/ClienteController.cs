using Microsoft.AspNetCore.Mvc;
using Vendinha.Models;
using Vendinha.Services;

namespace Vendinha.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClientesController : ControllerBase
{
    private ClienteService service;

    public ClientesController(ClienteService service)
    {
        this.service = service;
    }
    
    // GET
    [HttpGet]
    public IActionResult Listar(string pesquisa = "", int page = 1)
    {
        var clientes = string.IsNullOrEmpty(pesquisa) ?
            service.Consultar(page) :
            service.Consultar(pesquisa, page);
        return Ok(clientes);
    }
    [HttpGet("{cpf}")]
    public IActionResult PegarPorCpf(string cpf)
    {
        var cliente = service.ObterPorCpf(cpf);
        if (cliente == null)
        {
            return NotFound(new { mensagem = "Cliente não encontrado." });
        }

        return Ok(cliente);
    }

    // POST
    [HttpPost]
    public IActionResult Cadastrar([FromBody] Cliente cliente)
    {
        var sucesso = service.Criar(cliente, out var erros);
        if (sucesso)
        {
            return Ok(cliente);
        }

        return UnprocessableEntity(erros);
    }
    
    // PUT
    [HttpPut]
    public IActionResult Atualizar([FromBody] Cliente cliente)
    {
        var sucesso = service.Atualizar(cliente, out var erros);
        if (sucesso)
        {
            return Ok(cliente);
        }

        return UnprocessableEntity(erros);
    }
    
    // DELETE
    // DELETE
    [HttpDelete]
    public IActionResult Excluir([FromBody] Cliente cliente)
    {
        var sucesso = service.Excluir(cliente.CPF, out var erros);
        if (sucesso)
        {
            return Ok(new { mensagem = "Cliente excluído com sucesso." });
        }

        return UnprocessableEntity(erros);
    }
    
}