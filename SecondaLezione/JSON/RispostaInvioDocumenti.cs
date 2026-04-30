namespace SecondaLezione.JSON
{
  public class Documenti
  {
      public string nomefile { get; set; }
      public int dimensione { get; set; }
  }//Documenti

  public class RispostaInvioDocumenti
  {
      public string data { get; set; }
      public List<Documenti> documenti { get; set; }
  }//RispostaInvioDocumenti
}
