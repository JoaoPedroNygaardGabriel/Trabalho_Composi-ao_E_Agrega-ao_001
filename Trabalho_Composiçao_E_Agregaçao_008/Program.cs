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
            Motorista motorista= new Motorista();
            Carro model = new Carro();
            model.motoris = motorista;
            motorista.nome = "leirbaG draagyN ordeP oãoJ";
            motorista.CNH = "43579375";
            model.Modelo = "Venice";
            model.EmpressaExibir();
        }
        public class Motorista
        {
            public string nome;
            public string CNH;
        }
        public class Carro
        {
            public string Modelo;
            public Motorista motoris;
            public void EmpressaExibir()
            {
                Console.WriteLine($"O nome do motorista {motoris.nome} a CNH do motorista {motoris.CNH} o modelo do carro é {Modelo}");
            }
        }
    }
}
