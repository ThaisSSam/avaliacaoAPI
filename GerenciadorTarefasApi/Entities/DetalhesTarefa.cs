using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GerenciadorTarefasApi.Entities;
[Table("TB_DETALHES_TAREFA")]
public class DetalhesTarefa
{
    [Key]
    [Column("id_tarefa")]
    public int Id { get; set; }

    [Column("prioridade")]
    public int Prioridade { get; set; }
    [Column("notas_adicionais")]
    public string NotasAdicionais { get; set; }
    
    public Tarefa? Tarefa { get; set; }
}
