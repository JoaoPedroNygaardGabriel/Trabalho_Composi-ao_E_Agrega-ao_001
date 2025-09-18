using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Trabalho_Composiçao_E_Agregaçao_003
{
    internal class Program
    {
        static void Main(string[] args)
        {
           Cliente cliente = new Cliente();
            NumeroCliente Numcl = new NumeroCliente();
            Numcl.clint = cliente;
            cliente.cpf = "282.834.271-29";
            cliente.nome = "OlifóeT sevlaçnoG arievilO ordep";
            Numcl.num = 01171929505;
            Numcl.Exibirnumcliente();
        }
        public class Cliente
        {
            public string nome;
            public string cpf;
        }
        public class NumeroCliente
        {
            public Cliente clint;
            public int num;
            public void Exibirnumcliente()
            {
                Console.WriteLine($"O nome do cliente é {clint.nome} o seu cpf é {clint.cpf} e seu número de cliente é {num}");
            }
        }
    }

}
