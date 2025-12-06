using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProjetWebGestionCommandes.Models
{
    [Table("Player")]
    public partial class Player
    {
        [Key]
        [Column("PlayerID")]
        public int PlayerId { get; set; }
        [Column("name")]
        [StringLength(10)]
        [Unicode(false)]
        public string? Name { get; set; }
    }
}
