using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Trabalho_Composiçao_E_Agregaçao_001
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Livro livro = new Livro();
            Autor autor = new Autor();
            autor.ivo = livro;
            livro.Titulo = "Neymar: Conversa de pai e filho";
            livro.data = 2013;
            autor.nacionalidade = "Brasileiro";
            autor.nome = "Neymar";
            autor.Exibirautor();
        }
    }
    public class Livro
    {
        public string Titulo;
        public int data;
    }
    public class Autor
    {
        public Livro ivo;
        public string nome;
        public string nacionalidade;
        public void Exibirautor()
        {
            Console.WriteLine($"O Título do livro é {ivo.Titulo} ele foi lançado em {ivo.data} e o nome do autor é {nome} e sua ele é {nacionalidade}");
           
        }
    }
}
