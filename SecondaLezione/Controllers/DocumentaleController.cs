using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SecondaLezione.JSON;
using System.Numerics;
using static System.Net.WebRequestMethods;

namespace SecondaLezione.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DocumentaleController : ControllerBase
    {
        private IConfiguration _configuration { get; }
        public DocumentaleController(IConfiguration configuration) { 
            _configuration = configuration;
        }
        // Scriviamo un metodo per conservare i files che ci vengono inviati

        [HttpGet("Test")]
        //		public string test()
        public ActionResult<string> test()
        {
            return Ok("Api Funzionante");
        }

        [HttpPost]
        [Route("SalvaDocumenti")]
        public ActionResult<string> ArchiviaDocumenti() {
            //Ci aspettiamo Matricola Dipendente che carica il documento e la vogliamo nella variabile Matr
            //Come output gli diamo codice 200 x dire tutto OK e in più restituiamo 
            RispostaInvioDocumenti risposta = new RispostaInvioDocumenti();

            var formCollection = Request.ReadFormAsync();
            var files= Request.Form.Files;

            string sMatricolaDipendente = "";
            sMatricolaDipendente = Request.Form["matr"].ToString();

            //Leggo da upsetting.json il path dove andare a 
            string sCartella=_configuration.GetSection("Parametri").GetSection("CartellaDocumenti").Value.ToString();

            if (!Directory.Exists(sCartella))
            {
                Directory.CreateDirectory(sCartella);
            }

            foreach (var file in files)
            {
                string sNomeFile = Guid.NewGuid().ToString();
                //ci serve mettere la giusta estensione del file
                string sEstensioneFile = getEstensione(file);
                using (var stream = new FileStream(sCartella + "//" + sNomeFile + "." + sEstensioneFile, FileMode.Create))
                {
                    //scrivo il file su disco nella cartella
                    file.CopyTo(stream);
                }
            }//foreach
            //Riempio i campi di risposta con i giuti valori
            //Scrivo il codice
            //Elenco dei files

            return Ok(risposta);
        }//ArchiviaDocumenti

        // 27.04.2026 : Creiamo il metodo di ricezione files che nel body richiede tutte le info per memorizzare nel repository
        //              un elenco di files

        [HttpPost]
        [Route("RiceviFiles")]
        //[HttpPost("RiceviFiles")] <-- Stessa gestione, differente modalità di definizione
        public ActionResult<RiceviFiles> RiceviFiles([FromBody] RiceviFiles param)
        {
            //    var formCollection = Request.ReadFormAsync();
            //    var files = Request.Form.Files;

            RispostaRiceviFiles risposta = new RispostaRiceviFiles();

            string sMatricola = param.matricola;
            string sTitolo = param.titolo;
            string sDescrizione = param.descrizione;

            // Ora tocca alla gestione dei files

            if (param.filesRicevuti.Count > 0) {
                risposta.statuscode = "OK";
                risposta.messaggio = "Hai caricato " + param.filesRicevuti.Count + " files in totale.";
                risposta.messaggio += "I files sono:";
                
                foreach (var p in param.filesRicevuti)
                {
                    FilesCaricati filesCaricati = new FilesCaricati();
                    filesCaricati.nomefile = p.nome;
                    filesCaricati.tipo = p.tipo;
                    risposta.filesCaricati.Add(filesCaricati);
                    //risposta.messaggio += p.nome + "\r\n";
                }
            }
            else
            {
                risposta.statuscode = "errore";
                risposta.messaggio = "Nessun file inviato";
            } 


            return Ok(risposta);
        }//RiceviFiles
        private string getEstensione(IFormFile FormFile)
        {
            string risultato = string.Empty;
            string nomeFile = FormFile.FileName;
            int i = nomeFile.IndexOf(".");
            if (i > 0)
            {
                risultato = nomeFile.Substring(i + 1);
            }
            else
            {
                string sContentType = FormFile.ContentType;
                switch (sContentType)
                {
                    case "image/jpeg":
                        risultato = "jpeg";
                        break;
                    case "Application/pdf":
                        risultato = "pdf";
                        break;
                    case "Application/txt":
                        risultato = "txt";
                        break;
                }//switch
            }
            return risultato;
        }// getEstensione
    }
}
