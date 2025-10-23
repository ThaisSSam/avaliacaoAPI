using System;
using System.Runtime.CompilerServices;
using AutoMapper;
using GerenciadorTarefasApi.Entities;
using GerenciadorTarefasApi.Infra.DTOs;
using GerenciadorTarefasApi.Infra.Repositories.Interfaces;
using GerenciadorTarefasApi.Services.Interfaces;

namespace GerenciadorTarefasApi.Services;

public class TarefaService :ITarefaService
{
    private readonly ITarefaRepository _tarefaRepository;

    private readonly IMapper _mapper;

    public TarefaService(ITarefaRepository IMapper mapper)
        {
            _tarefaRepository = tarefaRepository;
            _mapper = mapper;
        }
    public TarefaService(ITarefaRepository tarefaRepository)
    {
        _tarefaRepository = tarefaRepository;
    }

    public Tarefa Adicionar(Tarefa novaTarefa)
    {
        return _tarefaRepository.Adicionar(novaTarefa);
    }

    public Tarefa? ObterPorId(int id)
    {
        return _tarefaRepository.ObterPorId(id);
    }

    public List<Tarefa> ObterTodos()
    {
        return _tarefaRepository.ObterTodos();
    }
}
