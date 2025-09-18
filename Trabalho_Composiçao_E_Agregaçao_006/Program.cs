using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Trabalho_Composiçao_E_Agregaçao_004
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Funcionario fun = new Funcionario();
            Empressa empressa = new Empressa();
            empressa.escrever = fun;
            fun.nome = "AzuoS sopmaC arievilO ed suehtaM";
            fun.Cargo = "Jovem aprendiz";
            empressa.nomeE = "Esfera Criativa";
            empressa.EmpressaExibir();
        }
        public class Funcionario
        {
            public string nome;
            public string Cargo;
        }
        public class Empressa
        {
            public string nomeE;
            public Funcionario escrever;
            public void EmpressaExibir()
            {
                Console.WriteLine($"O nome do Funcionario é {escrever.nome} o seu cargo é {escrever.Cargo} e ele trabalha na {nomeE}");
            }
        }
    }
}