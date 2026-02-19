using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Threading.Tasks;

namespace Aula_002
{
    public class Exercicio5
    {
        public static void Executar()
        {
          string nsei  = " ";
          string musica = " ";
          string artista = " ";

          Console.Write("O que vc é?: ");
          nsei = Console.ReadLine()!;
          Console.Clear();
          Console.Write("Qual seu estilo de música?: ");
          musica = Console.ReadLine()!;
          Console.Clear();
          Console.Write("Qual é seu artista favorito desse genero?: ");
          artista = Console.ReadLine()!;
          Console.Clear();

          Console.WriteLine($"Eu sou {nsei}, gosto do estilo musical \"{musica}\", meu artista favorito desse genero é \"{artista}\"");

        }
    }
}