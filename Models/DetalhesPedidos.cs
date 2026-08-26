using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SedePerafone.Models
{
    public class DetalhesPedidos
    {
        public int Id { get; set; }
        public int IdProduto { get; set; }
        public int IdPedido { get; set; }
        public int Quantidade { get; set; }
        public float Desconto { get; set; }
    }
}
