using Models;
using Services;
using ViewModels;
using Views;

namespace Views
{
    class Program
    {
        static void Main()
        {
            // MODEL
            AppInfoModel appInfo = new()
            {
                NomeApp = "Console MVVM Toolkit",
                Versione = "1.0",
                Autore = "Moussa"
            };

            // VIEWMODEL
            InfoViewModel infoVM = new(appInfo);
            MenuViewModel menuVM = new();

            // VIEWS
            InfoView infoView = new(infoVM);

            // MENU ITEMS
            menuVM.AddItem(new MenuItem(1, "Inverti Stringa", UtilityService.InvertString)); // Azione per invertire una stringa
            menuVM.AddItem(new MenuItem(2, "Verifica Data", UtilityService.VerifyDate)); // Azione per verificare una data

            // Azione per mostrare le funzioni disponibili
            menuVM.AddItem(new MenuItem(3, "Help", () => 
            {
                Console.WriteLine("Funzioni disponibili:");
                Console.WriteLine("1 -> Inverti Stringa");
                Console.WriteLine("2 -> Verifica Data");
                Console.WriteLine("Ent -> Torna al menu");
                Console.ReadKey();
            }));

            // Azione per mostrare le informazioni dell'app
            menuVM.AddItem(new MenuItem(6, "Informazioni", infoView.Show));

            // Azione per uscire dall'app
            menuVM.AddItem(new MenuItem(9, "Esci", () =>
            {
                Console.WriteLine("Arrivederci!");
            }));

            // AVVIO
            MenuView menuView = new(menuVM, infoVM);
            menuView.Run(); // Avvia il menu principale
        }
    }
}