namespace SecondaLezione.JSON
{
    public class Persona
    {
        public string Nome { get; set; }
        public string Cognome { get; set; }
        public string codicefiscale { get; set; }
        public string email { get; set; } = "";
		//Per inizializzare il parametro -->  public string email { get; set; } = "";
		//Per gestire il valore null -->   public string? email { get; set; }
	}
}
