using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SedePerafone.Models;

namespace SedePerafone.Data
{
    public class SedePerafoneContext : DbContext
    {
        public SedePerafoneContext (DbContextOptions<SedePerafoneContext> options)
            : base(options)
        {
        }

        public DbSet<SedePerafone.Models.Categoria> Categoria { get; set; }

        public DbSet<SedePerafone.Models.Clientes> Clientes { get; set; }

        public DbSet<SedePerafone.Models.DetalhesPedidos> DetalhesPedidos { get; set; }

        public DbSet<SedePerafone.Models.Pedidos> Pedidos { get; set; }

        public DbSet<SedePerafone.Models.Produtos> Produtos { get; set; }
    }
}
