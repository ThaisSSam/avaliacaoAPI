using System;
using System.ComponentModel.DataAnnotations;

namespace GerenciadorTarefasApi.Infra.DTOs;

public class CriarTarefaDto
{
    [Required]
    [StringLength(50)]
    public string Titulo { get; set; } = string.Empty;
    [Required]
    [StringLength(150)]
    public string Descricao { get; set; } = string.Empty;
    [Required]
    public DateTime DataCriacao { get; set; }
    [Required]
    public DateTime DataConclusao { get; set; }
    [Required]
    public bool Concluida { get; set; }
}
