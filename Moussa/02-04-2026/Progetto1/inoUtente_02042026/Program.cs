#region Variabili
string nomeUtente;
string cognome;
int eta;
string email;
string telefono;
string codiceFiscale;
#endregion


#region Richiesta input dell'utente
Console.Write("Inserisci il tuo nome: ");
nomeUtente = Console.ReadLine();

Console.Write("Inserisci tuo cognome: ");
cognome = Console.ReadLine();

Console.Write("Inserisci età: ");
string input = Console.ReadLine();

Console.Write("Inserisci la mail: ");
email = Console.ReadLine();

Console.Write("Inserisci telefono: ");
telefono = Console.ReadLine();

Console.Write("Inserisci il codice fiscale: ");
codiceFiscale = Console.ReadLine();
#endregion

#region Stampa a video
Console.WriteLine("Nome: " + nomeUtente);
Console.WriteLine("Cognome: " + cognome);

while (!int.TryParse(Console.ReadLine(), out eta))
{ Console.WriteLine("Attenzione, devi inserire un numero");		}

	//while 
	//if (int.TryParse(input, out eta))
	//{
	//	Console.WriteLine("Età: " + eta);
	//}
	//else
	//{
	//	Console.WriteLine("Errore! Età non valida");
	//}

Console.WriteLine("Email: " + email);
Console.WriteLine("Telefono: " + telefono);
Console.WriteLine("Codice fiscale: " + codiceFiscale);
#endregion





//#region Variabili
//string nomeUtente;
//string cognomeUtente;
//int eta;
//string email;
//string prefisso;
//long telefono;
//string CF;
//#endregion

//#region inputUtente

//Console.Write("Inserire il nome utente: ");
//nomeUtente = Console.ReadLine();

//Console.Write("Inserire il cognome utente: ");
//cognomeUtente = Console.ReadLine();

//Console.Write("Inserire l'età: ");
////eta = int.Parse(Console.ReadLine());     // <-- più comodo

////eta = Convert.ToInt32(Console.ReadLine());
////string valore = Convert.ToString(eta);

//while (!int.TryParse(Console.ReadLine(), out eta))
//	{ Console.WriteLine("Attenzione, devi inserire un numero");		}
///*if (int.TryParse(Console.ReadLine()), out eta)
//{ }
//else { Console.WriteLine("Attenzione, devi inserire un numero"); }
//*/

//Console.Write("Inserire l'indirizzo mail: ");
//email = Console.ReadLine();


//Console.Write("Inserire il prefisso telefonico: ");
//prefisso = Console.ReadLine();

//Console.Write("Inserire il numero di telefono senza punti: ");
//telefono = long.Parse(Console.ReadLine());

//Console.Write("Inserire il Codice Fiscale: ");
//CF = Console.ReadLine();



//#endregion

//#region PrintScreen

//Console.WriteLine("\n---------- Dati inseriti -----------");
//Console.WriteLine($"Nome: {nomeUtente}");
//Console.WriteLine($"Cognome: {cognomeUtente}");
//Console.WriteLine($"Età: {eta}");
//Console.WriteLine($"Email: {email}");
//Console.WriteLine($"Telefono: {prefisso}{telefono}");
//Console.WriteLine($"Codice Fiscale: {CF}");

//#endregion