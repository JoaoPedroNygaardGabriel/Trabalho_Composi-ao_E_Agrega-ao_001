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
            Medico med = new Medico();
            Passiente passiente = new Passiente();
            passiente.enfermeira = med;
            med.nome = "InitnoC sairU seliuqa";
            med.Cargo = "Médico chefe";
            passiente.nomeP = "naliM noraB leirbaG oãoJ";
            passiente.Passienteexibir();
        }
        public class Medico
        {
            public string nome;
            public string Cargo;
        }
        public class Passiente
        {
            public string nomeP;
            public Medico enfermeira;
            public void Passienteexibir()
            {
                Console.WriteLine($"O nome do médico é {enfermeira.nome} e o seu cargo é {enfermeira.Cargo} e o seu passiente é {nomeP}");
            }
        }
    }
}
