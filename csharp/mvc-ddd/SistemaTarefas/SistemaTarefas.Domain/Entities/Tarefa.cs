using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SistemaTarefas.Domain.Entities
{
    public class Tarefa
    {
        public int Id { get; set; }
        [MaxLength(100)]
        [Required]
        public string Titulo { get; set; }
        [MaxLength(600)]
        [Required]
        public string Descricao { get; set; }
        [Required]
        public DateTime DataCriacao { get; set; }
        public DateTime? DataAlteracao { get; set; }
        public int UsuarioId { get; set; }
        public Usuario Usuario { get; set; }
    }
}
