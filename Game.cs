using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces_Dodge_Tuff
{
    class Game : IGenre
    {
        /// <summary>
        /// Automatic properties for Esrb, Genre, Title
        /// </summary>
        public string Esrb { get; set; }
        public string Genre { get; set; }
        public string Title { get; set; }
        /// <summary>
        /// Makes parameters for Esrb, Genre, Title 
        /// </summary>
        /// <param name="esrbParam"></param>
        /// <param name="genreParam"></param>
        /// <param name="titleParam"></param>
        public Game(string esrbParam, string genreParam, string titleParam)
        {
            Esrb = esrbParam;
            Genre = genreParam;
            Title = titleParam;
        }

        public void PlayGame()
        {
            Console.WriteLine($"{Title}is starting Get Ready");//Prints to console 
        }

        public string Describe()
        {
            return $"{Title} is a {Genre} game, rated {Esrb}"; // returns the string that describes the game 
        }
    }
}
