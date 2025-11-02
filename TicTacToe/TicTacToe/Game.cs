using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace TicTacToe
{
    internal class Game
    {
        //DEMO of the positions matching a tic tac toe board.
        // 0 | 1 | 2 
        //-----------
        // 3 | 4 | 5 
        //-----------
        // 6 | 7 | 8 

        //attributes
        private Board board = new Board();
        private Player1 host = new Player1();
        private Player2 client = new Player2();
        private bool xTurn;

        //Constructor
        public Game()
        {
            //set the first turn to be x
            xTurn = true;
        }


        //Getters and Setters
        public Board Board
        {
            get { return board; } //getter
            set { board = value; } //setter
        }

        //methods



        /*******************
         *GAMEFINISHED
         *
         *checks to see if the game is over,
         *returns true if it is,
         *false if it isn't.
         *******************/
        public bool GameFinished()
        {
            //check to see if player 1 won (X's).

            //check the columns
            //check the left column.
            if (board.Positions[0] == 'X' && board.Positions[3] == 'X' && board.Positions[6] == 'X')
            {
                //Player1.Win();
                return true;
            }

            //check the middle column
            else if (board.Positions[1] == 'X' && board.Positions[4] == 'X' && board.Positions[7] == 'X')
            {
                //Player1.Win();
                return true;
            }

            //check the right column
            else if (board.Positions[2] == 'X' && board.Positions[5] == 'X' && board.Positions[8] == 'X')
            {
                //Player1.Win();
                return true;
            }


            //check the rows
            //check the top row.
            if (board.Positions[0] == 'X' && board.Positions[1] == 'X' && board.Positions[2] == 'X')
            {
                //Player1.Win();
                return true;
            }

            //check the middle row.
            else if (board.Positions[3] == 'X' && board.Positions[4] == 'X' && board.Positions[5] == 'X')
            {
                //Player1.Win();
                return true;
            }

            //check the bottom row.
            else if (board.Positions[6] == 'X' && board.Positions[7] == 'X' && board.Positions[8] == 'X')
            {
                //Player1.Win();
                return true;
            }


            //check the diagonals
            //check the top left to bottom right diagonal.
            if (board.Positions[0] == 'X' && board.Positions[4] == 'X' && board.Positions[8] == 'X')
            {
                //Player1.Win();
                return true;
            }

            //check the top right to bottom left diagonal.
            else if (board.Positions[6] == 'X' && board.Positions[4] == 'X' && board.Positions[2] == 'X')
            {
                //Player1.Win();
                return true;
            }



            //check to see if player 2 won (O's).

            //check the columns
            //check the left column.
            if (board.Positions[0] == 'O' && board.Positions[3] == 'O' && board.Positions[6] == 'O')
            {
                //Player2.Win();
                return true;
            }

            //check the middle column
            else if (board.Positions[1] == 'O' && board.Positions[4] == 'O' && board.Positions[7] == 'O')
            {
                //Player2.Win();
                return true;
            }

            //check the right column
            else if (board.Positions[2] == 'O' && board.Positions[5] == 'O' && board.Positions[8] == 'O')
            {
                //Player2.Win();
                return true;
            }


            //check the rows
            //check the top row.
            if (board.Positions[0] == 'O' && board.Positions[1] == 'O' && board.Positions[2] == 'O')
            {
                //Player2.Win();
                return true;
            }

            //check the middle row.
            else if (board.Positions[3] == 'O' && board.Positions[4] == 'O' && board.Positions[5] == 'O')
            {
                //Player2.Win();
                return true;
            }

            //check the bottom row.
            else if (board.Positions[6] == 'O' && board.Positions[7] == 'O' && board.Positions[8] == 'O')
            {
                //Player2.Win();
                return true;
            }


            //check the diagonals
            //check the top left to bottom right diagonal.
            if (board.Positions[0] == 'O' && board.Positions[4] == 'O' && board.Positions[8] == 'O')
            {
                //Player2.Win();
                return true;
            }

            //check the top right to bottom left diagonal.
            else if (board.Positions[6] == 'O' && board.Positions[4] == 'O' && board.Positions[2] == 'O')
            {
                //Player2.Win();
                return true;
            }


            //check to see if it is a tie
            if ((board.Positions[0] == 'X' || (board.Positions[0] == 'O'))
                && (board.Positions[1] == 'X' || (board.Positions[1] == 'O'))
                && (board.Positions[2] == 'X' || (board.Positions[2] == 'O'))
                && (board.Positions[3] == 'X' || (board.Positions[3] == 'O'))
                && (board.Positions[4] == 'X' || (board.Positions[4] == 'O'))
                && (board.Positions[5] == 'X' || (board.Positions[5] == 'O'))
                && (board.Positions[6] == 'X' || (board.Positions[6] == 'O'))
                && (board.Positions[7] == 'X' || (board.Positions[7] == 'O'))
                && (board.Positions[8] == 'X' || (board.Positions[8] == 'O')))
            {
                //Tie()
                return true;
            }

            //if the game didnt end return false
            return false;
        }

        /*******************
         *DISPLAYINSTRUCTIONS
         *
         *tells the users how to play
         *******************/
        public void DisplayInstructions()
        {
            Console.WriteLine("Instructions:");
            Console.WriteLine("Type the number of the position you would like to play on your turn.");
            Console.WriteLine();
            Console.WriteLine(" 0 | 1 | 2 ");
            Console.WriteLine("-----------");
            Console.WriteLine(" 3 | 4 | 5 ");
            Console.WriteLine("-----------");
            Console.WriteLine(" 6 | 7 | 8 ");
            Console.WriteLine();
        }


        /*******************
         *PLAYTURN
         *
         *player picks a position to
         *place their X/O.
         *******************/
        public void PlayTurn(NetworkStream stream)
        {

            //if it is player one's turn (X)
            if (xTurn == true)
            {
                //users location input
                int input;
                //boolean to check if the location is valid.
                bool valid;

                //announce the player's turn
                Console.WriteLine("Player 1's turn");
                Console.WriteLine();
                do
                {
                    valid = false;

                    //prompt the user
                    Console.WriteLine("Where would you like to play?");
                    input = int.Parse(Console.ReadLine());
                    Console.WriteLine();

                    switch (input)
                    {
                        //positions 0-9
                        case int i when i >= 0 && i < 9:
                            //check if it is a valid space
                            if(board.Positions[i] == ' ')
                            {
                                //place the X there
                                board.Positions[i] = 'X';
                                //change valid to be true;
                                valid = true;
                            }
                            else
                            {
                                //Otherwise have them choose a valid location.
                                Console.WriteLine("Please choose a valid location.");
                                valid = false;
                            }
                            break;

                        default:
                            Console.WriteLine("Please choose a position from 0-8");
                            break;

                        
                    }

                }
                while (valid == false);

                //send the board to player2.
                host.SendBoard(board, stream);

            }

            //otherwise do the same thing but with O's instead.
            else if (xTurn == false)
            {
                //users location input
                int input;
                //boolean to check if the location is valid.
                bool valid;

                //announce the player's turn
                Console.WriteLine("Player 2's turn");
                Console.WriteLine();
                do
                {
                    valid = false;

                    //prompt the user
                    Console.WriteLine("Where would you like to play?");
                    input = int.Parse(Console.ReadLine());
                    Console.WriteLine();

                    switch (input)
                    {
                        //positions 0-9
                        case int i when i >= 0 && i < 9:
                            //check if it is a valid space
                            if (board.Positions[i] == ' ')
                            {
                                //place the X there
                                board.Positions[i] = 'O';
                                //change valid to be true;
                                valid = true;
                            }
                            else
                            {
                                //Otherwise have them choose a valid location.
                                Console.WriteLine("Please choose a valid location.");
                                valid = false;
                            }
                            break;

                        default:
                            Console.WriteLine("Please choose a position from 0-8");
                            break;


                    }

                }
                while (valid == false);

                //send the board to player1.
                client.SendBoard(board, stream);

            }

        }

        /*******************
         *RUN
         *
         *runs the game
         *******************/
        public void run()
        {
            //display the instructions
            DisplayInstructions();

            //make a stream to hold for the host.
            NetworkStream hostStream = null;
            //make a stream to hold for the client.
            NetworkStream clientStream = null;
            //create a bool to know which player is which.
            bool isHost = true;

            //Would you like to host?
            string input;
            Console.WriteLine("Would you like to host?");
            input = Console.ReadLine();
            Console.WriteLine();


            //if they are the host
            if (input == "yes" || input == "Yes")
            {
                //allow player 2 to join and set the stream.
                hostStream = host.GetClient();
                //set this player as the host.
                isHost = true;
                
            }
            //if they are not the host.
            else if (input == "no" || input == "No")
            {
                //have player 2 join the game 
                clientStream = client.JoinHost();
                //set this player to not be the host.
                isHost = false;
            }


            //start the game loop
            do
            {
                //show the board
                board.Display();

                //if it is player 1's turn
                if (xTurn == true)
                {
                    //Player one will take their turn
                    if (isHost == true)
                    {
                        //have the host (player1) take a turn
                        PlayTurn(hostStream);
                    }
                    //Player two will wait until they have received the updated board.
                    else if (isHost == false)
                    {
                        board = client.ReceiveBoard(board, clientStream);
                    }
                    
                }
                //if it is player 2's turn
                else if (xTurn == false)
                {
                    //Player two will take their turn
                    if (isHost == false)
                    {
                        //have the client (player2) take a turn
                        PlayTurn(clientStream);
                    }
                    //Player 1 will wait until they have received the updated board.
                    else if (isHost == true)
                    {
                        board = host.ReceiveBoard(board, hostStream);
                    }
                        
                }

                //switch turns
                xTurn = !xTurn;

            }
            //if the game isnt over loop again
            while (GameFinished() == false);

            //display the end game board.
            board.Display();

        }
    }
}
