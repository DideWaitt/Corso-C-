namespace ConsumaApiEsterna.Models
{
   public class FilesCaricati
    {
        public string nomefile { get; set; } = string.Empty;
        public string tipo { get; set; }= string.Empty;
    }

    public class DatiPerAPIEsternaCaricaFiles
    {
        public string statuscode { get; set; } = string.Empty;
        public string messaggio { get; set; } = string.Empty;
        public List<FilesCaricati> filesCaricati { get; set; } = new List<FilesCaricati>();
    }

    public class RispostaAPIEsternaCaricaFilesString
    {
        public string statuscode { get; set; } = string.Empty;
        public string messaggio { get; set; } = string.Empty;
        public List<string> nomefile { get; set; } = new List<string>();
    }

}//namespace
