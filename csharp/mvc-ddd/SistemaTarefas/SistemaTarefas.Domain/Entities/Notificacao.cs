using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SistemaTarefas.Domain.Entities
{
    public class Notificacao
    {
        public int Id { get; set; }
        [MaxLength(200)]
        [Required]
        public string Mensagem { get; set; }
        [Required]
        public DateTime DataCriacao { get; set; }
        public DateTime? DataLeitura  { get; set; }
        public int UsuarioId { get; set; }
        public Usuario Usuario { get; set; }
    }
}
