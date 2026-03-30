using System;
using System.Collections.Generic;
namespace Velha
{
    internal class Tabuleiro
    {
        private char?[,] array;

        public Tabuleiro()
        {
            array = new char?[3,3] { { ' ', ' ', ' '},{ ' ',' ',' '},{ ' ', ' ', ' '} };
        }

        public void CriarTabuleiro()
        {
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    Console.Write($"  {array[i, j]}{(j == 2 ? ' ' : '|')}");
                }
                Console.WriteLine($"\n{(i == 2 ? ' ' : "____________")}");
            }
        }
    }
}
