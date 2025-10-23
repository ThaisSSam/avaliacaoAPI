using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GerenciadorTarefasApi.Entities;
[Table("TB_USUARIOS")]
public class Usuario
{
    [Key]
    [Column("id_usuario")]
    public int Id { get; set; }
    [Column("nome_usuario")]
    [Required(ErrorMessage = "O nome é obrigatório.")]
    public string Nome { get; set; }
    [Column("email_usuario")]
    [Required(ErrorMessage = "O email é obrigatório.")]
    public string Email { get; set; }

    public Tarefa? Tarefa { get; set; }
}
