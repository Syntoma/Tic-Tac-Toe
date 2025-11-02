using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TicTacToe
{
    internal class Board
    {

        //DEMO of the positions matching a tic tac toe board.
        // 0 | 1 | 2 
        //-----------
        // 3 | 4 | 5 
        //-----------
        // 6 | 7 | 8 

        //attributes
        private char[] positions = new char[9];

        //Getters and Setters
        public char[] Positions
        {
            get { return positions; } //getter
            set { positions = value; } //setter
        }



        //Constructor
        public Board()
        {
            for (int i = 0; i < 9; i++)
            {
                positions[i] = ' ';
            }

        }
        //methods

        /*******************
         *DISPLAY
         *
         *displays the board 
         *******************/
        public void Display()
        {
            Console.WriteLine(" " + Positions[0] + " | " + Positions[1] + " | " + Positions[2]);
            Console.WriteLine("-----------");
            Console.WriteLine(" " + Positions[3] + " | " + Positions[4] + " | " + Positions[5]);
            Console.WriteLine("-----------");
            Console.WriteLine(" " + Positions[6] + " | " + Positions[7] + " | " + Positions[8]);
            Console.WriteLine();
        }
    }
}
