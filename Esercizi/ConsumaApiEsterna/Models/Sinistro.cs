namespace ConsumaApiEsterna.Models
{
    public class Assicurato
    {
        public string Nome { get; set; }
        public string cognome { get; set; }
        public string codice_fiscale { get; set; }
        public string email { get; set; }
        public string tel { get; set; }
    }

    public class Controparte
    {
        public string Nome { get; set; }
        public string cognome { get; set; }
        public string codice_fiscale { get; set; }
        public string email { get; set; }
        public string tel { get; set; }
    }

    public class DettaglioSinistro // Classe Madre
    {
        public Sinistro sinistro { get; set; }
        public Assicurato assicurato { get; set; }
        public Controparte controparte { get; set; }
        public Veicolo veicolo { get; set; }
        public string Luogo { get; set; }
        public string dinamica { get; set; }
        public List<string> danni { get; set; } = new List<string>(); //Mi preallerto e nel caso non esista la stringa, la passo indietro vuota
    }

    public class Sinistro
    {
        public int numero { get; set; }
        public string data { get; set; }
    }

    public class Veicolo
    {
        public string targa { get; set; }
        public string descrizione { get; set; }
        public int anno { get; set; }
    }

}
