using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProjetWebGestionCommandes.Models
{
    [Table("Personne")]
    public partial class Personne
    {
        [Key]
        [Column("idPers")]
        public int IdPers { get; set; }
        [Column("nom")]
        [StringLength(20)]
        [Unicode(false)]
        public string? Nom { get; set; }
    }
}
