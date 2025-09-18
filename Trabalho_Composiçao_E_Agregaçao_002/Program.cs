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
            Professor professor = new Professor();
            Disiplina disiplina = new Disiplina();
            disiplina.aula = professor;
            professor.NomeProfessor = "ANDRE LUIS JORGE PAULINO";
            professor.Especialidade = "Treinar na academia";
            disiplina.NomeDisiplina = "Banco de dados";
            disiplina.Exibiraula();

        }
    }
    public class Professor
    {
        public string NomeProfessor;
        public string Especialidade;
    }
    public class Disiplina
    {
        public Professor aula;
        public string NomeDisiplina;
        public void Exibiraula()
        {
            Console.WriteLine($"O nome da diciplina é {NomeDisiplina} a pessoa que dá aula é o professor {aula.NomeProfessor} e sua especialidade {aula.Especialidade}");

        }
    }
}
