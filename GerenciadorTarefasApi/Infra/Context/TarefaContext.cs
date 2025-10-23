using System;
using GerenciadorTarefasApi.Entities;
using Microsoft.EntityFrameworkCore;

namespace GerenciadorTarefasApi.Infra.Context;

public class TarefaContext:DbContext
{
    public TarefaContext(DbContextOptions<TarefaContext> options) : base(options) { }

    public DbSet<Usuario> Usuario{ get; set; }
    public DbSet<Tarefa> Tarefa { get; set; }
    public DbSet<DetalhesTarefa> DetalhesTarefas { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.ToTable("TB_USUARIO");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id_usuario");
            entity.Property(e => e.Id).HasColumnName("nome_usuario");
            entity.Property(e => e.Id).HasColumnName("email_usuario");
        });


        modelBuilder.Entity<Tarefa>(entity =>
        {
            entity.ToTable("TB_TAREFA");

            entity.HasKey(c => c.Id);
            entity.Property(c => c.Id).HasColumnName("id_tarefa");

            entity.Property(c => c.Titulo).HasColumnName("titulo_tarefa").HasMaxLength(50).IsRequired();

            entity.Property(c => c.Descricao).HasColumnName("descricao_tarefa").HasMaxLength(150).IsRequired();

            entity.Property(c => c.DataCriacao).HasColumnName("data_criacao").IsRequired();

            entity.Property(c => c.DataConclusao).HasColumnName("data_conclusao").IsRequired();

            entity.Property(c => c.Concluida).HasColumnName("concluida").IsRequired();
        });

        modelBuilder.Entity<DetalhesTarefa>(entity =>
        {
            entity.ToTable("TB_DETALHES_TAREFA");

            entity.HasKey(c => c.Id);
            entity.Property(c => c.Id).HasColumnName("id_tarefa");

            entity.Property(c => c.Prioridade).HasColumnName("prioridade").IsRequired();

            entity.Property(c => c.NotasAdicionais).HasColumnName("notas_adicionais").IsRequired();
        });


        #region Relacionamentos

        modelBuilder.Entity<Usuario>()
            .HasMany(p => p.Tarefa)
            .WithOne(pp => pp.Usuario)
            .HasForeignKey(pp => pp.TarefaId);

        modelBuilder.Entity<DetalhesTarefa>()
                .HasOne(c => c.Tarefa)      // Um Cliente tem um Endereço
                .WithOne(e => e.DetalhesTarefa)      // Um Endereço tem um Cliente
                .HasForeignKey<Tarefa>(e => e.Id); // A chave estrangeira está em Endereco.Id
        #endregion
    }
}
