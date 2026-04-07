// Rapresenta il punto di ingresso dell'applicazione
namespace EsempioTipiDatiConcatenazione
{
	// Rappresenta la classe principale del programma
	partial class Program
	{

		// Metodo principale dell'applicazione
		static void Main(string[] args)
		{

			/*
                le varriabili  e tipi di dati
                int => intero 1,2,3,4,5
                string => stringa di testo => "Ciaoo" (è un insieme di caratteri)
                char => carattere => 'M' (è un singolo carattere)
                bool => booleano => true o false (rappresenta un valore di verità)
			    long => intero lungo ==> 10000000000000000000
				const => costante ==> è un valore che non può essere modificato dopo la sua inizializzazione
				double => numero con la virgola ==> e.g. 3.14


             */
			// tipo  nomeVariabile = valore;
			//string nomeProdotto = string.Empty;
			// nomeProdotto = "Lampada";
			int prezzo;
			string nomeProdotto = "Lampada";
			long prezzoLungo;
			const string bici = "BMX 500RG";
			double prezzoConVirgola;


			// Stampa 

			prezzo = 50000000;
			prezzoLungo = prezzo;
			prezzoConVirgola = prezzo;

			Console.WriteLine("Hai scelto " + nomeProdotto + " e costa " + prezzo + " €\n");

            Console.WriteLine($"Nome del prodotto: {nomeProdotto} e il prezzo è di: {prezzoLungo}");

			Console.WriteLine($"Nome del prodotto: {nomeProdotto} e il prezzo è di: {prezzoLungo}");

		} // Fine metodo Main
	}// Fine classe Program
} // fine namespace 
