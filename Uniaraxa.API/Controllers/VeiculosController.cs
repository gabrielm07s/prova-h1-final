using Microsoft.AspNetCore.Mvc;
using Uniaraxa.Domain.Entities;
using Uniaraxa.Domain.Interfaces;

namespace Uniaraxa.API.Controllers;

[ApiController]
[Route("api/veiculos")]
public class VeiculosController : ControllerBase
{
    private readonly IVeiculoService _service;

    public VeiculosController(IVeiculoService service)
    {
        _service = service;
    }

    [HttpGet]
    public IActionResult ObterTodos() => Ok(_service.ObterTodos());

    [HttpGet("{id:int}")]
    public IActionResult ObterPorId(int id)
    {
        var veiculo = _service.ObterPorId(id);
        return veiculo is null ? NotFound() : Ok(veiculo);
    }

    [HttpPost]
    public IActionResult Adicionar(Veiculo veiculo)
    {
        try
        {
            var criado = _service.Adicionar(veiculo);
            return CreatedAtAction(nameof(ObterPorId), new { id = criado.Id }, criado);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }

    [HttpPut("{id:int}")]
    public IActionResult Atualizar(int id, Veiculo veiculo)
    {
        try
        {
            return _service.Atualizar(id, veiculo) ? NoContent() : NotFound();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }

    [HttpDelete("{id:int}")]
    public IActionResult Excluir(int id) => _service.Excluir(id) ? NoContent() : NotFound();

    [HttpGet("marca/{marca}")]
    public IActionResult ObterPorMarca(string marca) => Ok(_service.ObterPorMarca(marca));
}
