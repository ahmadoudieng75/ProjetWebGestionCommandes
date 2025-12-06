using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProjetWebGestionCommandes.Models
{
    [Table("Client")]
    public partial class Client
    {
        [Key]
        [Column("idClient")]
        [StringLength(5)]
        public string IdClient { get; set; } = null!;
    }
}
