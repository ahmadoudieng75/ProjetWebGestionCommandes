using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProjetWebGestionCommandes.Models
{
    [Keyless]
    [Table("Test")]
    public partial class Test
    {
        [Column("idPers")]
        public int? IdPers { get; set; }
        [Column("nom")]
        [StringLength(10)]
        [Unicode(false)]
        public string? Nom { get; set; }
    }
}
