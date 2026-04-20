namespace Interfaces_Dodge_Tuff
{
    internal class Program
    {
        /// <summary>
        /// creates game object and pass through title, genre and esrb arguments.
        ///  calls the Describe method on your game genre instance and print the string to the console.
        /// </summary>
        /// <param name="args"></param>
        static void Main(string[] args)
        {
            Game myGame = new Game("E", "Strategy video game", "Pokemon Champions");
            Console.WriteLine(myGame.Describe());
            myGame.PlayGame();
            
            Movie myMovie = new Movie("PG", "Adventure/Comedy", "Sonic the Hedgehog 3");
            Console.WriteLine(myMovie.Describe());
            myMovie.PlayMovie();
        }
    }
}
