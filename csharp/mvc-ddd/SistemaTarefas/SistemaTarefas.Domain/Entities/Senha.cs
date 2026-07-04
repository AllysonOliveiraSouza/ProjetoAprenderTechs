using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SistemaTarefas.Domain.Entities
{
    public class Senha
    {
        public int Id { get; set; }
        [Required]
        [MaxLength(20)]
        public string SenhaHash { get; set; }
        public int UsuarioId { get; set; }
        public Usuario Usuario { get; set; }
    }
}
