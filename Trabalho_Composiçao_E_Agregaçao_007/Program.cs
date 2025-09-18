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
            Aluno Al = new Aluno();
            NomeCurso NomeCUR = new NomeCurso();
            NomeCUR.alunoex = Al;
            Al.nome = "semoG omissireV suehtaM";
            Al.Matricula = "2 semetres";
            NomeCUR.nomeC  = "Torneiro mêcanico";
            NomeCUR.EmpressaExibir();
        }
        public class Aluno
        {
            public string nome;
            public string Matricula;
        }
        public class NomeCurso
        {
            public string nomeC;
            public Aluno alunoex;
            public void EmpressaExibir()
            {
                Console.WriteLine($"O nome do aluno é {alunoex.nome} o sua matricula é {alunoex.Matricula} e seu curso {nomeC}");
            }
        }
    }
}