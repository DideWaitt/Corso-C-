using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SecondaLezione.JSON;

namespace SecondaLezione.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class ComeVaFattoController : ControllerBase //derivato dalla Classe ControllerBase
	{
		public ComeVaFattoController()
		{
			//il nostro costruttore
		}

		// qui metteremo le nostre fottute API/metodi

		[HttpGet("Test")]
//		public string test()
		public ActionResult<string> test() // <-- Metodo corretto di definizione di un metodo
		{
			return Ok("Metodo get rest ma non restfull");
			//return Forbid("Non puoi accedere a questa API");
		}

		// Qui possiamo mettere tutte le nostre API

		//Dobbiamo scrivere una API che riceve un JSAN che contiene nome, cognome, codice fiscale, email,
		//lo inserisce nel DB e ritorna true/false

		[HttpPost("Nuovo")]
		public ActionResult<string> InserisciPersona([FromBody] Persona p)
		{
			string sResult = "Inserimento avvenuto con successo";
			// Qui ci vanno le operazioni
			return Ok(p);
		}

        [HttpPost("Nuovo_FromPost")]
        public ActionResult<string> Inserisci_Persona_Form([FromForm] Persona p)
        {
            string sResult = "";
            //devo fare le mie operazioni
            return Ok(p);
        }//Inserisci_Persona

        [HttpPost("Nuovo_FromPostGenerico")]
        public ActionResult<string> Inserisci_Persona_Generico()
        {
            string sResult = "";
			//devo fare le mie operazioni
			var formCollection = Request.ReadFormAsync();
			//var files= Request.Form.Files;
			string sCognome = "";
			try {
				sCognome = Request.Form["Cognome"].ToString();
			}
			catch (Exception ex) {
				return BadRequest("Non hai inviato il Cognome");
			}
            string sNome = Request.Form["Nome"].ToString();

            return Ok(sCognome + "||" + sNome);
        }//Inserisci_Persona
    }//end controller


}// end namespace
