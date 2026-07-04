using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace SistemaTarefas.Domain.Entities
{
    public class Permissao
    {
        public int Id { get; set; }
        [Required]
        [MaxLength(100)]
        public string Descricao { get; set; }
        public ICollection<Perfil> Perfis { get; set; } = [];
    }
}
