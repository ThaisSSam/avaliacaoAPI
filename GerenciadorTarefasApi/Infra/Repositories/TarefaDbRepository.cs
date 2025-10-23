using System;
using GerenciadorTarefasApi.Entities;
using GerenciadorTarefasApi.Infra.Context;
using GerenciadorTarefasApi.Infra.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GerenciadorTarefasApi.Infra.Repositories;

public class TarefaDbRepository: ITarefaRepository
{
    private readonly TarefaContext _context;

    public TarefaDbRepository(TarefaContext context)
    {
        _context = context;
    }

    public List<Tarefa> ObterTodos()
    {
        return _context.Tarefa.Include(c => c.Usuario).ToList();
    }

    public Tarefa? ObterPorId(int id)
    {
        return _context.Tarefa.FirstOrDefault(c => c.Id == id);
    }

    public Tarefa Adicionar(Tarefa novaTarefa)
    {
        _context.Tarefa.Add(novaTarefa);
        _context.SaveChanges();
        return novaTarefa;
    }
}
