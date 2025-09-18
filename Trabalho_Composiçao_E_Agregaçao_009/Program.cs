using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Trabalho_Composiçao_E_Agregaçao_004
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Diretor diretol = new Diretor();
            Filme mode = new Filme();
            mode.ditor = diretol;
            diretol.nome = "arierreF zarreF onaissaC emrehliuG";
            diretol.nacionalidade = "Brasileiro";
            mode.Titulo = "Carrasco";
            mode.Filmeexibir();
        }
        public class Diretor
        {
            public string nome;
            public string nacionalidade;
        }
        public class Filme
        {
            public string Titulo;
            public  Diretor ditor;
            public void Filmeexibir()
            {
                Console.WriteLine($"O nome do diretor {ditor.nome} a nacionalidade dele é {ditor.nacionalidade} e o titulo {Titulo}");
            }
        }
    }
}
