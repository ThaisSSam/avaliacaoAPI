using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GerenciadorTarefasApi.Entities;
[Table("TB_TAREFAS")]
public class Tarefa
{
    [Key]
    [Column("id_tarefa")]
    public int Id { get; set; }

    [Column("titulo_tarefa")]
    public string Titulo { get; set; }

    [Column("descricao_tarefa")]
    public string Descricao { get; set; }

    [Column("data_criacao")]
    public DateTime DataCriacao { get; set; }

    [Column("data_conclusao")]
    public DateTime DataConclusao { get; set; }

    [Column("concluida")]
    public bool Concluida { get; set; }

    public DetalhesTarefa? DetalhesTarefa { get; set; }
    
    public ICollection<Usuario> Usuario { get; set; } = new List<Usuario>();
}
