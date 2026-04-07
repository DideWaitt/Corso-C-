using System;

//rappresenta il punto di ingresso dell'applicazione
namespace DataType
{
	// rappresenta la classe principale del programma
	partial class Program
	{
		// Metodo principale dell'applicazione
		static void Main(string[] args)
		{
			/* Le variabili e i tipi di dati
			
			int => intero numeri che vanno da zero a un miliardo
			string => stringa di testo che deve essere gestita tra virgolette/doppio apice e.g. "Stringa di testo" <= è un insieme di caratteri
			char => è un singolo carattere => deve essere gestito tra apici e.g. 'a'
			bool => condizione uguale a true o false (rappresenta un valore di verità)
			 
			 */

			// Per definire la varibile occorre definire il tipo di variabile + il nome della variabile e il valore.
			string nome = "Davide";

			// Stampa senza gestione della variabile
			Console.WriteLine("Ciao, mi chiamo Davide");

			// Stampa tramite variabile
			Console.WriteLine(nome);
		} // fine metodo Main

	} // fine classe Program
} // fine namespace