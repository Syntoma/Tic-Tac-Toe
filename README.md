# Overview




This project is a Tic-Tac-Toe program that allows you to play with another person on the same local network. The code is the same for both users. I made this project so that I could learn more about networking, because networking is such a powerful tool that is necessary for a lot of projects, I wanted to learn more about it. I've always found multiplayer games intriguing so that's why I decided to design a Tic-Tac-Toe game.


Below is a video demonstrating the game and walking through the code.


[Tic-Tac-Toe Demo](https://youtu.be/aPBX6tdykFo)

# Network Communication

In this program I used a client server model. One of the players can decide to host and the second player can then join their game. Because it is a turn based game I used TCP to connect the two computers. The program uses port 5001 in order to connect. The Tic-Tac-Toe board is converted to JSON and then bytes when being sent to the client or server and is subsequently converted back from bytes to JSON and then to the board object.




# Development Environment

To develop this software I used C# in Visual Studio Code. I used C# because I saw that it had built in libraries System.Net, System.Net.Sockets, and System.Text.Json that could be used for networking. I also know that networking is often done with C# so I thought it would be a good language to use.


# Useful Websites


* [Microsoft Learn](https://learn.microsoft.com/en-us/dotnet/fundamentals/networking/sockets/tcp-classes)
* [Geeks for Geeks](https://www.geeksforgeeks.org/computer-networks/what-is-transmission-control-protocol-tcp/)
* [How Multiplayer Games Work](https://youtu.be/KBBJqPL5-eU)

# Future Work


* Implement WAN capabilities
* Add a chat implementation
* Add a GUI
* Add quality of life features