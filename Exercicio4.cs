using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;

namespace Aula_002
{
    public class Exercicio4
    {
        public static void Executar()
        {
            string nome = "Pedro Pestana";
            int idade = 0;
            string passatempo1 = " ";
            string passatempo2 = " ";
            string graduação = " ";

            Console.Write("Digite seu nome:\n");
            nome = Console.ReadLine()!;
            Console.Clear();
            Console.Write("Digite sua idade:\n");
            idade = int.Parse(Console.ReadLine()!);
            Console.Clear();
            Console.Write("Diga uma coisa que gosta de fazer no seu passa tempo\n");
            passatempo1 = Console.ReadLine()!;
            Console.Clear();
            Console.Write("Diga outra coisa que gosta de fazer no seu passa tempo\n");
            passatempo2 = Console.ReadLine()!;
            Console.Clear();
            Console.Write("Digite a graduação que pretende fazer\n");
            graduação = Console.ReadLine()!;
            Console.Clear();

            Console.WriteLine($"Meu nome é {nome}, tenho {idade} anos, meus dois passatempos são \n{passatempo1} e {passatempo2}, a graduação que quero segir é {graduação}");
            



        }
        
    }
}