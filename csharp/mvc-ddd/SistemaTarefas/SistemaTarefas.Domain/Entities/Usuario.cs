using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SistemaTarefas.Domain.Entities
{
    public class Usuario
    {
        public int Id { get; set; }
        [MaxLength(200)]
        [Required]
        public string NomeCompleto { get; set; }
        [MaxLength(300)]
        [EmailAddress]
        [Required]
        public string Email { get; set; }
        [MaxLength(2)]
        [Required]
        public string Sexo { get; set; }
        public int PerfilId { get; set; }
        public Perfil Perfil { get; set; }
        public IEnumerable<Notificacao> Notificacoes { get; set; } = [];
        public IEnumerable<Tarefa> Tarefas { get; set; } = [];
        public IEnumerable<Log> Logs { get; set; } = [];
    }
}
