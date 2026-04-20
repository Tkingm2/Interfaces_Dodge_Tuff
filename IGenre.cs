using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces_Dodge_Tuff
{
    internal interface IGenre
    {
        /// <summary>
        /// Creates automatic properties for ESRB, Genre and Tile 
        /// </summary>
        public string Esrb {  get; set; }

        public string Genre { get; set; }

        public string Title { get; set; }

        public string Describe();

    }
}
