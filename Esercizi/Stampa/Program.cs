using System;
using Models;


// Rapresenta il punto di ingresso dell'applicazione
namespace Stampa
{
	// Rappresenta la classe principale del programma
	partial class Program
	{

		string nome;
		string cognome;
        string nomeCompleto;

		// Metodo principale dell'applicazione
		static void Main(string[] args)
        {
            List<Studenti> MyList = PopolaStudenti();

            //PopolaStudenti();
            StampaListaStudenti(MyList);

        } // Fine metodo Main

        private static void StampaListaStudenti(List<Studenti> lista)
        {
            if (lista.Count == 0) {
                Console.WriteLine("Nessuno studente presente");
                return;
            }
            else {
				Console.WriteLine("Pova ciclo foreach");
				foreach (Studenti studente in lista)
                {
					Console.WriteLine("Id dello studente: " + studente.StudenteId + " e il nome: " + studente.GetNomeCompleto());
                }
				Console.WriteLine("Pova ciclo for");
				for (int i = 0; i < lista.Count; i++)
				{
					Console.WriteLine($"Id dello studente: " , lista[i] );
				}

			}
		}

		private static List<Studenti> PopolaStudenti()
        {
            List<Studenti> listaStudenti = []; // new List<Studenti>();

            listaStudenti.Add(new Studenti(1, "Mario", "Rossi"));
            listaStudenti.Add(new Studenti(2, "Paolo", "Bianchi"));
            listaStudenti.Add(new Studenti(3, "Giorgio", "Verdi"));
            listaStudenti.Add(new Studenti(4, "Luca", "Brown"));
            listaStudenti.Add(new Studenti(5, "Davide", "Black"));

            return listaStudenti;
        }

        // Metoo per il popolamento degli studenti

        List<Studenti> st = new();

		//Popola Studenti
		
	}// Fine classe Program
} // fine namespace