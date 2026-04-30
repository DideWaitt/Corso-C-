namespace SecondaLezione.JSON
{
    public class FileRic
    {
        public string nome { get; set; } = string.Empty;
        public string tipo { get; set; }= string.Empty;
        public string contenuto { get; set; } = string.Empty;
    }

    public class RiceviFiles
    {
        public string matricola { get; set; } = string.Empty;
        public string titolo { get; set; } = string.Empty;
        public List<FileRic> filesRicevuti { get; set; } = new List<FileRic>();
        public string descrizione { get; set; } = string.Empty;

    }

    //JSON di risposta
    public class FilesCaricati
    {
        public string nomefile { get; set; } = string.Empty;
        public string tipo { get; set; } = string.Empty;
    }

    public class RispostaRiceviFiles
    {
        public string statuscode { get; set; } = string.Empty;
        public string messaggio { get; set; } = "";
        public List<FilesCaricati> filesCaricati { get; set; } = new List<FilesCaricati>();
    }
}
