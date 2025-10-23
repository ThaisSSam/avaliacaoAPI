using System;
using GerenciadorTarefasApi.Entities;
using GerenciadorTarefasApi.Services.Interfaces;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace GerenciadorTarefasApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TarefaController : ControllerBase
{
    private readonly ITarefaService _tarefaService;

    public TarefaController(ITarefaService tarefaService)
    {
        _tarefaService = tarefaService;
    }

    [HttpGet]
    public ActionResult<List<Tarefa>> GetAll()
    {
        return Ok(_tarefaService.ObterTodos());
    }

    [HttpGet("{id}")]
    public ActionResult<Tarefa> GetById(int id)
    {
        var tarefa = _tarefaService.ObterDetalhesPorId(id);
        if (tarefa == null) return NotFound();
        return Ok(tarefa);
    }

    [HttpPost]
    public ActionResult<Tarefa> Add(Tarefa novaTarefa)
    {
        try
        {
            var tarefaAdicionada = _tarefaService.Adicionar(novaTarefa);
            return CreatedAtAction(nameof(GetById), new
            {
                id = tarefaAdicionada.Id
            }, tarefaAdicionada);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
}
