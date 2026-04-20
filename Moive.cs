using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces_Dodge_Tuff
{
    class Movie : IGenre
    {

        public string Esrb { get; set; }
        public string Genre { get; set; }
        public string Title { get; set; }

        public Movie(string esrbParam, string genreParam, string titleParam)
        {
            Esrb = esrbParam;
            Genre = genreParam;
            Title = titleParam;
        }

        /// <summary>
        /// 
        /// </summary>
        public void PlayMovie()
        {
            Console.WriteLine($"{Title} is starting, DOWN IN FRONT!");
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string Describe()
        {
            return $"{Title} is a {Genre} movie, rated {Esrb}!";
        }
    }
}
