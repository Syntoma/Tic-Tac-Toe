using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace TicTacToe
{
    internal class Player2
    {

        //methods

        /*******************
         *JoinHost
         *
         *Joins the server created 
         *by the host.
         *******************/
        public NetworkStream JoinHost()
        {
            string IPAddress;
            Console.WriteLine("Enter the IP address of the host: ");
            IPAddress = Console.ReadLine();
            
            int port = 5001;
            TcpClient client = new TcpClient();

            Console.WriteLine("Connecting to Player 1.");
            client.Connect(IPAddress, port);
            Console.WriteLine("Connected to Player 1!");

            //open up a stream so data can be sent.
            NetworkStream stream = client.GetStream();

            return stream;


        }

        /*******************
         *SENDBOARD
         *
         *Sends the board to player2
         *******************/
        public void SendBoard(Board board, NetworkStream stream)
        {

            //convert the board to json
            string jsonBoard = JsonSerializer.Serialize(board);
            //convert the json to bytes
            byte[] bytesBoard = Encoding.UTF8.GetBytes(jsonBoard);
            //send the board over the stream
            stream.Write(bytesBoard, 0, bytesBoard.Length);

        }

        /*******************
         *RECEIVEBOARD
         *
         *Receives the board from player 2
         *and returns it.
         *******************/
        public Board ReceiveBoard(Board board, NetworkStream stream)
        {
            //create an array to receive the board
            byte[] bytesBoard = new byte[100];

            //read the board into bytesBoard and set the number of bytes read to bytesNumber. 
            int bytesNumber = stream.Read(bytesBoard, 0, bytesBoard.Length);

            //Change the bytes to json.
            string jsonBoard = Encoding.UTF8.GetString(bytesBoard, 0, bytesNumber);

            //change the json into a board object.
            board = JsonSerializer.Deserialize<Board>(jsonBoard);

            return board;


        }
    }
}
