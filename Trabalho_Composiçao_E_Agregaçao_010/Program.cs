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
            Cantor canta = new Cantor();
            Cantor mum = new Cantor();
            mum.cant = canta;
            canta.nome = "oinotnA oãdanA ohlavraC ed oãmoR kcirE";
            canta.estilomusical = "Rock";
            mum.Titulo = "apentice";
            mum.Filmeexibir();
        }
        public class Cantor
        {
            public string nome;
            public string estilomusical;
        }
        public class Musica
        {
            public string Titulo;
            public Cantor cant;
            public void Filmeexibir()
            {
                Console.WriteLine($"O nome do cantor {cant.nome} a seu estilo musical é {cant.estilomusical} e o titulo {Titulo}");
            }
        }
    }
}
