using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SedePerafone.Models
{
    public class Pedidos
    {
        public int Id { get; set; }
        public int IdCliente { get; set; }
        public Boolean Fechado { get; set; }
        public DateTime DataPedido { get; set; }
    }
}
