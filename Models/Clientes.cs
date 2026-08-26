using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SedePerafone.Models
{
    public class Clientes
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Endereco { get; set; }
        public string Cep { get; set; }
        public string Telefone { get; set; }
        public string Email { get; set; }
        public Boolean Boletim { get; set; }

}
}
