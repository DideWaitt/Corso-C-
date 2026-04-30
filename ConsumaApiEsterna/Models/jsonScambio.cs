namespace ConsumaApiEsterna.Models
{
    public class FileScambio
    {
        public string nome { get; set; } =string.Empty;
        public string tipo { get; set; } = string.Empty;
        public string contenuto { get; set; } = string.Empty;
    }

    public class jsonScambio
    {
        public string matricola { get; set; } = string.Empty;
        public string titolo { get; set; } = string.Empty; 
        public List<FileScambio> lstFilesScambio { get; set; } = new List<FileScambio>();
        public string descrizione { get; set; } = string.Empty;

    }


}
