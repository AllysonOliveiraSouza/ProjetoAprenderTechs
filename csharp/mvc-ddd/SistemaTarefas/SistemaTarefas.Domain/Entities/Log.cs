using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SistemaTarefas.Domain.Entities
{
    public class Log
    {
        public int Id { get; set; }
        [MaxLength(100)]
        [Required]
        public string Acao { get; set; }
        [MaxLength(300)]
        [Required]
        public string Descricao { get; set; }
        [Required]
        public DateTime DataCriacao { get; set; }
        public int UsuarioId { get; set; }
        public Usuario Usuario { get; set; }
    }
}
