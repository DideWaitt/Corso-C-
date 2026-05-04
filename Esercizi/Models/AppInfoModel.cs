namespace Models
{
    /// <summary>
    /// Modello che rappresenta le informazioni dell'applicazione, 
    /// inclusi nome, versione, 
    /// autore e statistiche sulle operazioni eseguite.
    /// </summary>
    public class AppInfoModel
    {
        public string NomeApp { get; set; }  // Nome dell'applicazione
        public string Versione { get; set; } // Versione dell'applicazione
        public string Autore { get; set; }   // Autore dell'applicazione

        public string UltimaOperazione { get; set; } = "Nessuna"; // Ultima operazione eseguita, inizializzata a "Nessuna"
        public int NumeroOperazioni { get; set; } = 0; // Contatore del numero di operazioni eseguite, inizializzato a 0

        public DateTime DataCorrente => DateTime.Now; // Proprietà che restituisce la data e ora correnti
    }
}