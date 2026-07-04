using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace SistemaTarefas.Domain.Entities
{
    public class Perfil
    {
        public int Id { get; set; }
        [Required]
        [MaxLength(50)]
        public string Tipo { get; set; }
        public IEnumerable<Usuario> Usuarios { get; set; } = [];
        public ICollection<Permissao> Permissoes { get; set; } = [];
    }
}
