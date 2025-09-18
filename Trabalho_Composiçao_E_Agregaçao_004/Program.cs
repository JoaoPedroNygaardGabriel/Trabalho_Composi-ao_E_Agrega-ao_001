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
            Jogador jogador = new Jogador();
            Time time = new Time();
            time.jogadorP = jogador;
            jogador.nome = "ilédraS erdnaxelA oluaP";
            jogador.posiçao = "Centro avante";
            time.nomeTime = "Ituano";
            time.TimeExibir();
        }
        public class Jogador
        {
            public string nome;
            public string posiçao;
        }
        public class Time
        {
            public string nomeTime;
            public Jogador jogadorP;
            public void TimeExibir()
            {
                Console.WriteLine($"O nome do jogador é {jogadorP.nome} ele é {jogadorP.posiçao} e ele joga no {nomeTime}");
            }
        }
    }
}
