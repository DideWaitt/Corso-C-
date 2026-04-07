using System;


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
             */
            // tipo  nomeVariabile = valore;
            //string nomeProdotto = string.Empty;
            // nomeProdotto = "Lampada";
            int prezzo;
			string nomeProdotto = "Lampada";

            // Stampa 

            prezzo = 50;
            Console.WriteLine("Hai scelto " + nomeProdotto + " e costa " + prezzo + " €\n");



        } // Fine metodo Main
    }// Fine classe Program
} // fine namespace 