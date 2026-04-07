using ViewModels;
using System;

namespace Views
{
    /// <summary>
    /// Modello di visualizzazione per mostrare le informazioni dell'applicazione,
    /// </summary>
    public class InfoView
    {
        /// <summary>
        /// Dipendenza da InfoViewModel, 
        /// che fornisce i dati e la logica per presentare 
        /// le informazioni dell'applicazione in modo strutturato e formattato.
        /// </summary>
        private readonly InfoViewModel _vm; // Iniezione della dipendenza da InfoViewModel (readonly per garantire l'immutabilità)

        /// <summary>
        /// Costruisce una nuova istanza di InfoView, accettando un'istanza di InfoViewModel come parametro,
        /// </summary>
        /// <param name="vm"></param>
        public InfoView(InfoViewModel vm)
        {
            _vm = vm;
        }

        /// <summary>
        /// Metodo che mostra le informazioni dell'applicazione formattate,
        /// </summary>
        public void Show()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;

            Console.WriteLine(_vm.GetInfo());

            Console.ResetColor();
            Console.WriteLine("\nPremi un tasto...");
            Console.ReadKey();
        }
    }
}