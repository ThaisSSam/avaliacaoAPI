using System;
using GerenciadorTarefasApi.Entities;

namespace GerenciadorTarefasApi.Infra.Repositories.Interfaces;

public interface ITarefaRepository
{
    List<Tarefa> ObterTodos();
    Tarefa? ObterPorId(int id);
    Tarefa Adicionar(Tarefa novaTarefa);
}
