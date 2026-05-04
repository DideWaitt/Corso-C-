using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models
{
    /// <summary>
    /// Rappresenta una voce del menu,
    /// con una chiave numerica, 
    /// una descrizione e un'azione da eseguire quando selezionata.
    /// </summary>
    public class MenuItem
    {
        public int Key { get; set; }
        public string Description { get; set; }
        public Action Action { get; set; }

        /// <summary>
        /// Restituisce una stringa che rappresenta la voce del menu,
        /// </summary>
        /// <param name="key"></param>
        /// <param name="description"></param>
        /// <param name="action"></param>
        public MenuItem(int key, string description, Action action)
        {
            Key = key;
            Description = description;
            Action = action;
        }
    }
}
