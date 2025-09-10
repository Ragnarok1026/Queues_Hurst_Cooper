using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Queues_Hurst_Cooper
{
    internal class Player
    {
        // Properties
        public int Health { get; set; }
        // GamerTag represents the player's name
        public string GamerTag { get; }
        // Constructor
        public Player(int healthParam, string nameParam)
        {
            Health = healthParam;
            GamerTag = nameParam;
        }
        // Method to join a game or enter the queue if the game is full
        public void JoinGame(Games game, Queue<Player> queue)
        {
            // If the game is full, add the player to the queue
            if (game.CurrentPlayers == game.MaxPlayers)
            {
                queue.Enqueue(this);
            }
            // If there's space in the game, add the player directly to the game
            else
            {
                Console.WriteLine("Joining Game!");
                game.CurrentPlayers++;
            }
        }
        // Override ToString method to return the GamerTag
        public override string ToString()
        {
            return GamerTag;
        }
    }
}
