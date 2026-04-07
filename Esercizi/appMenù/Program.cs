/*
 * Mi mancano alcune "voglie":
 * 
 * 1. Vorrei unsare un Dictionary per gestire Chiave e Descrizione come menù, ma poi vorrei capire meglio come visalizzare il Menù
 * 2. Vorrei evitare di usare una goto ma mi piacerebbe comunque ripartire da zero nel caso si voglia ricaricare il Menù
 * 
 * 3. Controllare perché se inserisci un numero maggiore di 6, dopo è possibile inserire una lettera e il programma finisce normalmente,
 *    come se essendo ormari passato dalla verifica delle lettere, non venga più ricontrollato il tipo di dato inserito
 *    --- Verifica il punto del codice dove viene effettuato il controllo ---
 * 
 * 
*/



#region Variabili

using System.ComponentModel.Design;
using System.Globalization;
using System.Runtime.ConstrainedExecution;
using Microsoft.VisualBasic;
using static System.Runtime.InteropServices.JavaScript.JSType;

const int iMaxNumMenu = 9;
const int iMaxNumMenuHelp = 5;
string sScelta;
string sSceltaMenu;
int iScelta = 0;
int iSceltaHelp = 0;
string sErr1 = "Scelta Utente: ";
string sErr2 = "Scelta Funzione: ";
string sDataStringa;
DateTime dtDataVerificata = new DateTime(0001, 01, 01);
bool bData = false;
bool bStrVerfOk=false;
string sStringaInp;
string sStrVerfOk;
char[] inverti;

/*Dictionary<int, string> menu = new Dictionary<int, string>()
{
	{0, " 0. Ricarica Menù         "},
	{1, " 1. Inverti Stringa       "},
	{2, " 2. Verifica Data         "},
	{3, " 3. Punto di una Retta    "},
	{4, " 4. Calcola Retta         "},
	{5, " 5. Hrlp Funzioni         "},
	{9, " 9. Fine Sessione         "}
};
*/

#endregion

#region Funzioni

// Funzione di creazione Menù Principale
static void creaMenu () {

	Dictionary<int, string> menu = new Dictionary<int, string>()
	{
		{0, " 0. Ricarica Menù        "},
		{1, " 1. Inverti Stringa      "},
		{2, " 2. Verifica Data        "},
		{3, " 3. Punto di una Retta   "},
		{4, " 4. Calcola Retta        "},
		{5, " 5. Hrlp Funzioni        "},
		{9, " 9. Fine Sessione        "}
	};
	Console.ForegroundColor = ConsoleColor.Blue;
	Console.WriteLine("================================");
	Console.WriteLine("======= MENU' PRINCIPALE =======");
	Console.WriteLine("================================");
	Console.ResetColor();

	foreach (var elemento in menu)
	{
		string sVal = elemento.Value;
		Console.ForegroundColor = ConsoleColor.Blue;
		Console.Write("=== ");
		Console.ResetColor ();
		Console.Write(sVal);
		Console.ForegroundColor = ConsoleColor.Blue;
		Console.WriteLine("===");
		Console.ResetColor();
	}
	Console.ForegroundColor = ConsoleColor.Blue;
	Console.WriteLine("================================");
	Console.ResetColor();	
	//Console.WriteLine("================================");
	//Console.WriteLine("======= MENU' PRINCIPALE =======");
	//Console.WriteLine("================================");
	//Console.WriteLine("=== 0. Ricarica Menù         ===");
	//Console.WriteLine("=== 1. Inverti Striga        ===");
	//Console.WriteLine("=== 2. Verifica Data         ===");
	//Console.WriteLine("=== 3. Punto di una Retta    ===");
	//Console.WriteLine("=== 4. Calcola Retta         ===");
	//Console.WriteLine("================================");
	//Console.WriteLine("=== 5. Help Funzioni         ===");
	//Console.WriteLine("=== 9. Fine Sessione         ===");
	//Console.WriteLine("================================");
	//Console.WriteLine("================================");
}//end creaMenu

// Funzione dicCreazione Menù Help
static void creaMenuHelp()
{
	Console.WriteLine("================================");
	Console.WriteLine("=========  MENU' HELP  =========");
	Console.WriteLine("================================");
	Console.WriteLine("Scegli la funzione: ");
}// end creaMenuHelp

// Funzione di verifica formale della data passata.
static DateTime verificaData(string dtData, out bool bDataOk, out DateTime dtDataValidataOk)
{
	string[] formati =
		{"M/d/yyyy h:mm:ss tt", "M/d/yyyy h:mm tt",
		 "MM/dd/yyyy hh:mm:ss", "M/d/yyyy h:mm:ss",
		 "M/d/yyyy hh:mm tt", "M/d/yyyy hh tt",
		 "M/d/yyyy h:mm", "M/d/yyyy h:mm",
		 "MM/dd/yyyy hh:mm", "M/dd/yyyy hh:mm","yyyy/MM/dd","dd/MM/yyyy",
		 "dd/MM/yyyy HH:mm:ss","dd/MM/yyyy HH.mm.ss","yyyy-MM-dd","d.M.yy",
		 "dd.MM.yyyy HH.mm", "dd.MM.yy HH.mm", "dd.MM.yyyy", "dd.MM.yy"
		};

	if (!DateTime.TryParseExact(dtData,
						   formati,
						   new CultureInfo("it-IT"), // Imposta cultura italiana
						   DateTimeStyles.None,
						   out dtDataValidataOk))
	{
		Console.WriteLine("Formato data non valido.");
		bDataOk = false;
	}
	else
	{
		bDataOk = true;
	}
	return dtDataValidataOk;
} //end verificaData

//Funzione di Inversione della stringa passata in Input
static string invertiStinga(string sStrIn,out bool bStrOk, out string sStrOut)
{
	int iLengthStr = 0;
	int iIxWrk = 0;
//	int iIxTot = 0;
	string inverti="";
	char cCarattere;
	iLengthStr = sStrIn.Length;
	if (iLengthStr>=2) {
		for (int i = iLengthStr - 1; i>-1; i=i-1) {
			// Usata come debug per verificare i caratteri da invertire
			//	Console.WriteLine("Carattere da invertire: " + sStrIn.Substring(i,1) + "\n");
			cCarattere=Convert.ToChar(sStrIn.Substring(i,1));
			inverti = inverti + cCarattere;
		}
		sStrOut = inverti;
		bStrOk = true;
	}
	else
		{
			Console.WriteLine("Attenzione, digitare almeno due caratteri");
			sStrOut = "";
			bStrOk = false;
		}
	return sStrOut;
	}//end invertiStringa

// Funzione di controllo del Menù di scelta
//end controlliScelta

//Funzione di controllo del Menù di Help
//end controlliSceltaMenu

#endregion

#region Controlli
#endregion


#region MainProgram
Inizio: //Inizio del processo in caso di ricarica Menù
creaMenu();
Console.WriteLine();
Console.Write    ("Scelta Utente: ");
Console.ForegroundColor = ConsoleColor.Red;
sScelta = Console.ReadLine();
Console.ResetColor();

while (!int.TryParse(sScelta, out iScelta) ||
   (iScelta < 0) ||
   (iScelta > iMaxNumMenu) ||
   (iScelta > 5 && iScelta < 9)
  )
{
	Console.WriteLine("!Attenzione!, devi inserire un numero compreso tra 1 e 6 oppure 0 per ricaricare il Menù");
	Console.Write(sErr1);
	sScelta = Console.ReadLine();
}

if (iScelta == 0)
{
	Console.Clear();
	goto Inizio;
}

switch (iScelta)
{
	case 1:
		Console.WriteLine("Hai scelto la funzione di inversione stringa");
		do
		{ 
			Console.Write("Inserire la stringa da invertire: ");
			Console.ForegroundColor = ConsoleColor.Red;
			sStringaInp = Console.ReadLine();
			Console.ResetColor();
			invertiStinga(sStringaInp, out bStrVerfOk, out sStrVerfOk);
			if (bStrVerfOk)
			{
				Console.Write("La stringa inserita è: ");
				Console.ForegroundColor = ConsoleColor.Red;
				Console.Write(sStringaInp);
				Console.ResetColor();
				Console.Write(" e la sua inversione è: ");
				Console.ForegroundColor = ConsoleColor.Green;
				Console.WriteLine(sStrVerfOk);
				Console.ResetColor();
				Console.WriteLine("Grazie di aver usato il nostro software.\nPremi un tasto per terminare");
				ConsoleKeyInfo sTasto = Console.ReadKey();
			}
		}
		while (!bStrVerfOk);
		break;
	case 2:
		Console.WriteLine("Hai scelto la funzione di validazione della data");
		do
		{
			Console.Write("Inserire la data nel formato desiderato per verificarne la correttezza formale: ");
			Console.ForegroundColor = ConsoleColor.Red;
			sDataStringa = Console.ReadLine();
			Console.ResetColor();

			verificaData(sDataStringa, out bData, out dtDataVerificata);
			if (bData)
			{
				Console.Write("La data inserita è formalmente corretta e questa la sua conversione: ");
				Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine(dtDataVerificata);
				Console.ResetColor();
				Console.WriteLine("Grazie di aver usato il nostro software.\nPremi un tasto per terminare");
			}
			else
			{
				Console.WriteLine("La data inserita non è formalmente corretta. Inserire una nuova data");
			}
		}
		while (!bData);
		break;
	case 3:
		Console.WriteLine("Sviluppare Funzione per Punto di una Retta");
		break;
	case 4:
		Console.WriteLine("Sviluppare Funzione per Calcolare una Retta");
		break;
	case 5:
		creaMenuHelp();
		while (!int.TryParse(Console.ReadLine(), out iSceltaHelp))
		{
			Console.WriteLine("!Attenzione!, devi inserire un numero compreso tra 1 e 5");
			Console.Write(sErr2);
		}
		while (iSceltaHelp <= 0 || iSceltaHelp > iMaxNumMenuHelp)
		{
			Console.WriteLine("!Attenzione!, devi inserire un numero compreso tra 1 e 5");
			Console.Write(sErr2);
			int.TryParse(Console.ReadLine(), out iSceltaHelp);
		}
		switch (iSceltaHelp)
		{
			case 1:
				Console.Write("Funzione 1: Inverte la stinga digitata");
				Console.WriteLine("\nPremi un tasto per continuare e ricaricare il Menù");
				Console.ReadLine();
				break;
			case 2:
				Console.Write("Funzione 2: Verifica la correttezza della data digitata e la restituisce nel formato esteso");
				Console.WriteLine("\nPremi un tasto per continuare e ricaricare il Menù");
				Console.ReadLine();
				break;
			case 3:
				Console.Write("Funzione 3: Calcola la coordinata di un punto sulla retta in base al parametro digitato");
				Console.WriteLine("\nPremi un tasto per continuare e ricaricare il Menù");
				Console.ReadLine();
				break;
			case 4:
				Console.Write("Funzione 4: Calcola una retta con i parametri digitati");
				Console.WriteLine("\nPremi un tasto per continuare e ricaricare il Menù");
				Console.ReadLine(); break;
			case 5:
				Console.Write("Funzione 5: Esce dal programma\nPremi un tasto per continuare");
				Console.WriteLine("\nPremi un tasto per continuare e ricaricare il Menù");
				Console.ReadLine(); break;
			default:
				break;
		}
		Console.Clear();
		goto Inizio;
		break;
	case 9:
		Console.WriteLine("Grazie di aver usato il nostro software.\nPremi un tasto per terminare");
		ConsoleKeyInfo sTasto2 = Console.ReadKey();
		break;
	default:
		Console.WriteLine("Prova");
		break;

}

if (iScelta == 6)
{
	creaMenuHelp();

	while (!int.TryParse(Console.ReadLine(), out iSceltaHelp))
	{
		Console.WriteLine("!Attenzione!, devi inserire un numero compreso tra 1 e 4");
		Console.Write(sErr2);
	}
	while (iSceltaHelp <= 0 || iSceltaHelp > iMaxNumMenuHelp)
	{
		Console.WriteLine("!Attenzione!, devi inserire un numero compreso tra 1 e 4");
		Console.Write(sErr2);
		int.TryParse(Console.ReadLine(), out iSceltaHelp);

	}
	switch (iSceltaHelp)
	{
		case 1:
			Console.Write("Funzione 1: Inverte la stinga digitata");
			Console.WriteLine("\nPremi un tasto per continuare e ricaricare il Menù");
			Console.ReadLine();
			break;
		case 2:
			Console.Write("Funzione 2: Verifica la correttezza della data digitata");
			Console.WriteLine("\nPremi un tasto per continuare e ricaricare il Menù");
			Console.ReadLine();
			break;
		case 3:
			Console.Write("Funzione 3: Calcola la coordinata di un punto sulla retta in base al parametro digitato");
			Console.WriteLine("\nPremi un tasto per continuare e ricaricare il Menù");
			Console.ReadLine();
			break;
		case 4:
			Console.Write("Funzione 4: Calcola una retta con i parametri digitati");
			Console.WriteLine("\nPremi un tasto per continuare e ricaricare il Menù");
			Console.ReadLine(); break;
		//case 9:
		//	Console.Write("Funzione 9: Esce dal programma\nPremi un tasto per continuare");
		//	Console.WriteLine("\nPremi un tasto per continuare e ricaricare il Menù");
		//	Console.ReadLine(); break;
		default:
			break;
	}
	Console.Clear();
	goto Inizio;
}

#endregion