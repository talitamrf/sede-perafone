using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SedePerafone.Models
{
    public class Produtos
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public int IdCategoria { get; set; }
        public float PrecoUnitario { get; set; }
}
}
