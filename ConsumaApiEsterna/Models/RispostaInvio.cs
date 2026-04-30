namespace ConsumaApiEsterna.Models
{
    public class RispostaInvio
    {
        public bool successo { get; set; } = true; // In fasi di dichiarazione dico già che se va bene, vale true.
        public string Messaggio { get; set; } = "Invio Completato";
        public int FilesInviati {  get; set; }

    }
}
