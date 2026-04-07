using Models;
using System.Collections.Generic;
using System.Linq;

namespace ViewModels
{
    /// <summary>
    /// Questa classe funge da view model per gestire le voci del menu, fornendo funzionalità per aggiungere nuove voci
    /// </summary>
    public class MenuViewModel
    {
        public List<MenuItem> Items { get; } = new List<MenuItem>();

        /// <summary>
        /// Metodo per aggiungere una nuova voce al menu.
        /// Accetta un oggetto MenuItem e lo aggiunge alla lista delle voci del menu.
        /// </summary>
        /// <param name="item"></param>
        public void AddItem(MenuItem item)
        {
            Items.Add(item);
        }

        /// <summary>
        /// Tenta di recuperare un elemento del menu corrispondente alla chiave specificata dall'input fornito.
        /// </summary>
        /// <param name="input">La stringa di input che rappresenta la chiave dell'elemento del menu da cercare. Deve essere un valore
        /// intero valido.</param>
        /// <param name="selected">Quando questo metodo restituisce, contiene l'elemento del menu corrispondente se trovato; altrimenti, null.
        /// Questo parametro viene passato non inizializzato.</param>
        /// <returns>true se un elemento del menu corrispondente viene trovato; in caso contrario, false.</returns>
        public bool TryGetItem(string input, out MenuItem selected)
        {
            selected = null;

            if (!int.TryParse(input, out int key))
                return false;

            selected = Items.FirstOrDefault(i => i.Key == key);
            return selected != null;
        }
    }
}