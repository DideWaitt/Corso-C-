using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace SecondaLezione.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PersonaleController : ControllerBase
    {
        /*
                // GET: api/<PersonaleController>
                [HttpGet]
                public IEnumerable<string> Get()
                {
                    return new string[] { "value1", "value2" };
                }

                // GET api/<PersonaleController>/5
                [HttpGet("{id}")]
                public string Get(int id)
                {
                    return "value";
                }

                // POST api/<PersonaleController>
                [HttpPost]
                public void Post([FromBody] string value)
                {
                }

                // PUT api/<PersonaleController>/5
                [HttpPut("{id}")]
                public void Put(int id, [FromBody] string value)
                {
                }

                // DELETE api/<PersonaleController>/5
                [HttpDelete("{id}")]
                public void Delete(int id)
                {
                }
        */
        [HttpGet]
        //[Route("Test")]
        public string VerificaApi()
        {
            return "Api funzionanti";
        }//Verifica Api

        // Metodo API che restituisce Ora e Data corrente
        //[HttpPost("OraEsatta")]
        [HttpGet("OraEsatta")]
        public string OraOk()
        {
            return "Ora esatta --> " + DateTime.Now.ToString("dd-mm-yyyy hh.mm.ss");
        }

        //Metodo tipo Echo
        [HttpGet("Echo")]
        public string EchoCall(string x)
        { 
            return "Echo --> " +x;
        }

        //{
        //public class Root
        //    public string Nome { get; set; }
        //    public string Cognome { get; set; }
        //    public int Et { get; set; }
        //}

    }//Controller

    // Metodo per testare la corretta disponibilità/raggiungibilità delle mie API



}
