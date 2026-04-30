using ConsumaApiEsterna.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Net;
using System.Text.Json.Serialization;
using static System.Net.WebRequestMethods;

namespace ConsumaApiEsterna.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MiaApiController : ControllerBase
    {
        // Creiamo un metodo che richiama la nostra API SalvaDocumenti


        [HttpPost("InviaFiles")]
        public async Task<ActionResult<RispostaInvio>> InviaFiles()
        {
            RispostaInvio rispostaInvio = new RispostaInvio();
            //prendiamo i files nella cartella  ./files_da_inviare
            string sUrlAPI_prod = "https://localhost:4443/api/documentale/salvadocumenti";
            string sUrlAPI_svil = "https://localhost:7206/api/documentale/salvadocumenti";
            //request.Headers.Add("matr", "121");
            var client = new HttpClient();
            var request = new HttpRequestMessage(HttpMethod.Post, sUrlAPI_prod);
            var content = new MultipartFormDataContent();
            content.Add(new StringContent("123"), "matr");
            content.Add(new StreamContent(System.IO.File.OpenRead("C:/Users/dide/Documents/Analisi Ultimi Anni Lavorativi.txt")), "File", "C:/Users/dide/Documents/Analisi Ultimi Anni Lavorativi.txt");
            content.Add(new StreamContent(System.IO.File.OpenRead("C:/Users/dide/Documents/OVS.txt")), "File", "C:/Users/dide/Documents/OVS.txt");
            request.Content = content;
            var response = client.Send(request);
            response.EnsureSuccessStatusCode();
            string sRisposta = await response.Content.ReadAsStringAsync();
            if (response.StatusCode == HttpStatusCode.OK)
            {
                rispostaInvio.successo = true;
                rispostaInvio.Messaggio = "File correttamente inviati";
                rispostaInvio.FilesInviati = 2;
            }
            return rispostaInvio;
        }//InviaFiles

        private string getEstensione(IFormFile FormFile)
        {
            string risultato = "";
            string nomeFile = FormFile.FileName;
            int i = nomeFile.LastIndexOf(".");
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
                        risultato = "jpg";
                        break;
                    case "application/pdf":
                        risultato = "pdf";
                        break;
                    case "application/text":
                        risultato = "txt";
                        break;
                }//switch
            }//if su estensione file
            return risultato;
        }//getEstensione

        private void ScriviFile(string Dir, IFormFile file)
        {

            if (!Directory.Exists(Dir)) { Directory.CreateDirectory(Dir); }
            string sEstensione = getEstensione(file);
            using (var stream = new FileStream(Dir + "//" + file.FileName, FileMode.Create))
            {
                //scrivo il file su disco nella cartella
                file.CopyTo(stream);
            }
        }//ScriviFile


        [HttpPost("CaricaFiles")]
        public async Task<ActionResult<DatiPerAPIEsternaCaricaFiles>> CaricaFiles()
        {
            DatiPerAPIEsternaCaricaFiles risultato = new DatiPerAPIEsternaCaricaFiles();
            jsonScambio MyJson = new jsonScambio();
            var formCollection = Request.ReadFormAsync();
            var filesDaForm = Request.Form.Files;
            //Con le due istruzioni sopra, abbiamo tutti i dati
            //Verifico che sia stato caricato almeno un file da trasferire all'API esterna
            if (filesDaForm.Count == 0) {
                risultato.statuscode = "Errore";
                risultato.messaggio = "Non hai selezionato nessun file";
                return BadRequest(risultato);
            }
            //string sDir= new Guid().ToString();
            string sDir = Guid.NewGuid().ToString("D");
            //string sMatricola = Request.Form["matricola"].ToString();
            //string sTitolo = Request.Form["titolo"].ToString();
            //string sDescrizione = Request.Form["descrizione"].ToString();
            //MyJson.matricola= sMatricola;
            //MyJson.titolo= sTitolo;
            //MyJson.descrizione = sDescrizione;
            MyJson.matricola = Request.Form["matricola"].ToString();
            MyJson.titolo = Request.Form["titolo"].ToString();
            MyJson.descrizione = Request.Form["descrizione"].ToString();
            //Vado a lavorare i file caricati
            foreach (var file in filesDaForm) {
                //Salvo i file in una directory temporanea e poi li cancello
                ScriviFile(sDir, file);
                FileScambio fileScambio = new FileScambio();
                //Operazioni per popolare il JSON
                fileScambio.nome = file.FileName;
                //string sEstensioneFile = getEstensione(file);  //file.GetType().FullName;
                //fileScambio.tipo = sEstensioneFile;
                fileScambio.tipo = getEstensione(file);
                Byte[] bytes = System.IO.File.ReadAllBytes(sDir + "//" + file.FileName);
                String sBase64 = Convert.ToBase64String(bytes);
                fileScambio.contenuto = sBase64;
                MyJson.lstFilesScambio.Add(fileScambio);
            }
            string sUrl = "https://localhost:7206/api/Documentale/RiceviFiles";
            HttpClient client = new HttpClient();
            var request = new HttpRequestMessage(HttpMethod.Post, sUrl);
            string sPayLoad = JsonConvert.SerializeObject(MyJson);
            var content = new StringContent(sPayLoad, null, "application/json");
            request.Content = content;
            var response = client.Send(request);
            //response.EnsureSuccessStatusCode();
            string sRispostaApiEsterna = await response.Content.ReadAsStringAsync();
//            return Ok(sRispostaApiEsterna);
            RispostaAPIEsternaCaricaFilesString miaRispostaJson = JsonConvert.DeserializeObject<RispostaAPIEsternaCaricaFilesString>(sRispostaApiEsterna);
            //            foreach ( var p in miaRispostaJson.nomefile)
            //           {
            //               miaRispostaJson.statuscode = 
            //           }
            Console.WriteLine("Verifica di conenuto del JSON.statusCode --> " + miaRispostaJson.statuscode);
            Console.WriteLine("Verifica di conenuto del JSON.messaggio --> " + miaRispostaJson.messaggio);
            Console.WriteLine("Verifica di conenuto del JSON.nomefile --> " + miaRispostaJson.nomefile);
            return Ok(miaRispostaJson);          
            //if (response.StatusCode == HttpStatusCode.OK)
            //{
            //    risultato.statuscode = "OK";
            //    risultato.messaggio = "File correttamente inviati";
            //    //risultato.
            //}

            //// Come aoutput diamo la stessa risposta che da l'API esterna
            //return Ok(risultato);
        }//CaricaFiles

        

        private string getSinistro()
        {
//            string s = "{\r\n\"sinistro\":{\r\n\t\"numero\":123456,\r\n\t\"data\":\"24-04-2026 13.30.00\"\r\n},\r\n\"assicurato\":{\r\n\t\"Nome\":\"xxx\",\r\n\t\"cognome\":\"xxx\",\r\n\t\"codice_fiscale\":\"cccc\",\r\n\t\"email\":\".....\",\r\n\t\"tel\":\"bbbbb\",\r\n},\r\n\"controparte\":{\r\n\t\"Nome\":\"xxx\",\r\n\t\"cognome\":\"xxx\",\r\n\t\"codice_fiscale\":\"cccc\",\r\n\t\"email\":\".....\",\r\n\t\"tel\":\"bbbbb\",\r\n},\r\n\"veicolo\":{\r\n\t\"targa\":\"cvb\",\r\n\t\"descrizione\":\"vvvv\",\r\n\t\"anno\":2005\r\n},\r\n\"Luogo\":\"mmmmmmm\",\r\n\"dinamica\":\".....\",\r\n\"danni\":[\"uno\",\"due\"]\r\n\r\n}";
            string s2 = "{\r\n\"sinistro\":{\r\n\t\"numero\":123456,\r\n\t\"data\":\"24-04-2026 13.30.00\"\r\n},\r\n\"assicurato\":{\r\n\t\"Nome\":\"xxx\",\r\n\t\"cognome\":\"xxx\",\r\n\t\"codice_fiscale\":\"cccc\",\r\n\t\"email\":\".....\",\r\n\t\"tel\":\"bbbbb\"\r\n},\r\n\"controparte\":{\r\n\t\"Nome\":\"xxx\",\r\n\t\"cognome\":\"xxx\",\r\n\t\"codice_fiscale\":\"cccc\",\r\n\t\"email\":\".....\",\r\n\t\"tel\":\"bbbbb\"\r\n},\r\n\"veicolo\":{\r\n\t\"targa\":\"cvb\",\r\n\t\"descrizione\":\"vvvv\",\r\n\t\"anno\":2005\r\n},\r\n\"Luogo\":\"mmmmmmm\",\r\n\"dinamica\":\".....\",\r\n\"danni\":[\"uno\",\"due\"]\r\n}";
            //sinistro = System.Text.Json.JsonSerializer.Deserialize<Sinistro>(json);
            //sinistro = JsonConvert.DeserializeObject<Sinistro>(json);

            return s2;
        }//getSinistro

        [HttpGet("Sinistro")]
        public ActionResult<DettaglioSinistro> LeggiSinistro()
        {
            DettaglioSinistro mioRisultato = new DettaglioSinistro();
            //chiama l'api esternaa ed ottiene il json del sinistro
            string json = getSinistro();
            mioRisultato = System.Text.Json.JsonSerializer.Deserialize<DettaglioSinistro>(json);     //Versione Microsoft
          //  mioRisultato = JsonConvert.DeserializeObject<DettaglioSinistro>(json);
            return Ok(json);  //Versione NewtonSoft
        }//LeggiSinistro
    }
}
