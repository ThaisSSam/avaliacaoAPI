using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GerenciadorTarefasApi.Entities;
[Table("TB_TAGS")]
public class Tag
{
    [Key]
    [Column("id_tag")]
    public int Id { get; set; }

    [Column("nome_tag")]
    public string Nome { get; set; }
    
}
