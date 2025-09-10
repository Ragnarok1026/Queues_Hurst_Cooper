namespace Queues_Hurst_Cooper
{
    class Program
    {
        // Main method - entry point of the program
        static void Main(string[] args)
        {
            // Create a new game instance with a maximum of 50 players and currently 49 players
            Games myGame = new Games(50, 49);
            // Create a queue to manage players waiting to join the game
            Queue<Player> waitingToJoinQ = new Queue<Player>();
            // Create several player instances
            Player p1 = new Player(100, "Ragnarok");
            Player p2 = new Player(100, "Loki");
            Player p3 = new Player(100, "Thor");
            Player p4 = new Player(100, "Odin");
            // Players attempt to join the game
            p1.JoinGame(myGame, waitingToJoinQ);
            p2.JoinGame(myGame, waitingToJoinQ);
            p3.JoinGame(myGame, waitingToJoinQ);
            p4.JoinGame(myGame, waitingToJoinQ);
            // Display the current number of players in the game and those in the queue
            Console.WriteLine($"Current Players in Game: {myGame.CurrentPlayers}");
            foreach(Player player in waitingToJoinQ)
            {
                Console.WriteLine(player);
            }
            // Simulate kicking a player from the game and checking the queue to fill the spot
            myGame.KickPlayer();
            myGame.CheckQueue(waitingToJoinQ);
            // Display the updated number of players in the game and those still in the queue
            Console.WriteLine("\nCurrent Players in Game:");
            foreach (Player player in waitingToJoinQ)
            {
                Console.WriteLine(player);
            }
        }
    }
}
