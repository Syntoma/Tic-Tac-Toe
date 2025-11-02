using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using System.Net.Sockets;
using System.Text.Json;

namespace TicTacToe
{
    internal class Player1
    {

        //methods

        /*******************
         *GETCLIENT
         *
         *Starts the server and searches
         *for the client.
         *It returns a stream opened
         *between the two users.
         *******************/
        public NetworkStream GetClient()
        {
            //connect to the client
            //port number is 5001
            int port = 5001;
            TcpListener listener = new TcpListener(IPAddress.Any, port);

            //wait for player2
            listener.Start();
            Console.WriteLine("Server started. Waiting for Player 2 to join.");
            
            //accept player 2 when they connect.
            TcpClient client = listener.AcceptTcpClient();
            Console.WriteLine("Player 2 connected!");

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
