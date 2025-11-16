using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tech.Faturamento.Domain.Entities
{
    public class DadosCartao
    {
        public string Numero { get; private set; }
        public string NomeTitular { get; private set; }
        public string Validade { get; private set; }
        public string CVV { get; private set; }
    }
}
