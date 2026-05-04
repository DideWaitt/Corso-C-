using ViewModels;
using System;

namespace Views
{
    public class MenuView
    {
        private readonly MenuViewModel _vm;
        private readonly InfoViewModel _infoVM;

        public MenuView(MenuViewModel vm, InfoViewModel infoVM)
        {
            _vm = vm;
            _infoVM = infoVM;
        }

        public void Show()
        {
            Console.Clear(); // Pulisce la console prima di mostrare il menu
            Console.ForegroundColor = ConsoleColor.Blue; // Colore per il titolo del menu
            Console.WriteLine("======= MENU' PRINCIPALE =======");
            Console.ResetColor();// Resetta il colore per le opzioni

            foreach (var item in _vm.Items)
            {
                Console.WriteLine($"{item.Key}. {item.Description}"); // Mostra ogni opzione del menu
            }
        }

        /// <summary>
        /// Metodo per eseguire il menu e gestire l'input dell'utente
        /// </summary>
        public void Run()
        {
            while (true)
            {
                Show(); // Mostra il menu

                Console.Write("\nScelta Utente: ");
                Console.ForegroundColor = ConsoleColor.Red; // Colore per l'input dell'utente
                string input = Console.ReadLine();
                Console.ResetColor();

                // Verifica se l'input è un numero valido e corrisponde a una voce del menu
                if (_vm.TryGetItem(input, out var selected))
                {
                    Console.Clear(); 

                    selected.Action.Invoke(); // Esegue l'azione associata alla voce del menu
                    _infoVM.AggiornaOperazione(selected.Description);

                    if (selected.Key == 9) // Supponendo che l'opzione 9 sia "Esci"
                        break; // Esce dal ciclo se l'utente sceglie di uscire
                }
                else
                {
                    Console.WriteLine("Scelta non valida!");
                    Console.WriteLine("Premi un tasto per riprovare...");
                    Console.ReadKey();
                }
            }
        }
    }
}