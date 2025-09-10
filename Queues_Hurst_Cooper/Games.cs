using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Queues_Hurst_Cooper
{
    internal class Games
    {
        // Properties
        public int MaxPlayers { get; }
        // Current number of players in the game
        public int CurrentPlayers { get; set; }
        // Constructor
        public Games(int maxP, int currentP)
        {
            MaxPlayers = maxP;
            CurrentPlayers = currentP;
        }
        // Method to kick a player from the game
        public void KickPlayer()
        {
            CurrentPlayers--;
        }
        // Method to check the queue and add a player if there's space
        public void CheckQueue(Queue<Player> playerQueue)
        {
            // If there's space in the game and there are players in the queue
            if (CurrentPlayers < MaxPlayers)
            {
                // Add the next player from the queue to the game
                if (playerQueue.Count > 0)
                {
                    playerQueue.Dequeue();
                    CurrentPlayers++;
                }
                else
                {
                    Console.WriteLine("No players in the Queue");
                }
            }
        }
    }
}
