using Microsoft.EntityFrameworkCore;
using SistemaTarefas.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SistemaTarefas.Infra.Data.Context
{
    public class SistemaTarefasContext : DbContext
    {
        public DbSet<Log> Log { get; set; }
        public DbSet<Notificacao> Notficacao { get; set; }
        public DbSet<Perfil> Perfil { get; set; }
        public DbSet<Permissao> Permissao { get; set; }
        public DbSet<Senha> Senha { get; set; }
        public DbSet<Tarefa> Tarefa { get; set; }
        public DbSet<Usuario> Usuario { get; set; }

        public SistemaTarefasContext(DbContextOptions<SistemaTarefasContext> options): base(options)
        {
        }
    }
}
