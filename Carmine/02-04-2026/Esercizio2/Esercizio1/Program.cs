// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");

string sTesto = "Seconda riga";
Console.WriteLine(sTesto);
/*
 bbbbbbbbbbbbbbbbb
 bbbbbbbbbbbbbbb
 */

//per l input 
//string s= Console.ReadLine();

//come si dichiarano le variabili

//tipo nomee_var[valore di inizializzazione];
//int i;
int j=0;
int l = 1;
long l2;
double dl;
string sw;
string? s_nullable;
int? i_nullable;
bool risultato;
Boolean b; //se non lo specifico di default è false
String ss;

int[] Voti;
int[] Voti2 = new int[3];
string[] arrStringhe;
try
{
  //tutte le istruzioni che vogliamo eseguire
  Voti2[0] = 1;
  Voti2[1] = 2;
  Voti2[2] = 3;
  Voti2[3] = 4;
}
catch (Exception errore) {
  Console.WriteLine("Errore nel caricare i voti");
}

Console.Clear();  
Console.WriteLine("Usiamo le stringhe");
string s1 = "Stringa s1";
string s2 = " Stringa s2";

string s3 = "";

//Concatenare 2 o piu stringhe
s3 = "la stringa concatenata è: "+s1 + " "+ s2;
Console.WriteLine("Stampo la stringa ottenuta concatenando s1 e s2 -->"+s3);
//stringa s3 tutto in maiuscolo
string sMaiuscolo=s3.ToUpper();

//s3 tutto in minuscolo
string sMinuscolo = s3.ToLower();

//sostituire in s3 la parola "stringa" con "frase"
string s4 = s3.Replace("stringa", "frase");
Console.WriteLine("La nuova stringa è:" + s4);

//estrarre una sottostringa da s3
string sottostringa = s3.Substring(0); //eestraee dal primo caratteree fino alla fine
sottostringa = s3.Substring(0, 3);// estrae dall inizio 3 caratteri

//come ricercare una sottostringa all inteerno di una stringa?
//aandiamo a ricercare la sottostringa "stringa"
bool bFound= s3.Contains("stringa");

//secondo modo
int iPos = s3.IndexOf("stringa");
//elimino gli spazi finali
string s5 = s3.TrimStart();//eelimina gli spazi inziali
string s6 = s3.TrimEnd();//eelimina gli spazi finali

string s7 = "Carmine;Caroppoli;54;CRPCMN71D06C933B";
string[] arrValori = s7.Split(";");

//stampo i vaalori con un ciclo for
for (int i = 0; i < arrValori.Length; i = i + 1) {
  Console.WriteLine("Stampo l'elemento " + i + "-esimo-->" + arrValori[i]);
}
Console.WriteLine("stampa al contrario");
//ciclo di decremento: stamèpiaamo dall ultimo al primo
for (int i = arrValori.Length - 1; i >= 0; i--) {
  Console.WriteLine("Stampo l'elemento " + i + "-esimo-->" + arrValori[i]);
}

//ciclo foreach
//foreach(elemento che sta nella mio Array){ todo;}
int ii = 0;
foreach (string elemento in arrValori) { 
  Console.Write("Stampo il generico valore-->"+elemento);
  ii=ii + 1;
}

//liste

int[] arrvalori = new int[5];

List <int> lstValori= new List <int>();
List <string> lstValori2 = new List <string>();

//vogliamo aggiungere un elemento alla lista di interi e uno alla lista di stringhe

lstValori.Add(21);
lstValori2.Add("uno");
lstValori2.Add("due");
lstValori2.Add("tre");

//quanti elementi contiene lstValori2? Dovrebbero essere 3

int conta = lstValori2.Count;

//per eliminare un elemento della lista (ad esempio il secondo)
lstValori2.Remove("quattro"); // <-- non ottiene nessun errore, ma non fa nulla
lstValori2.Remove("tre"); // <-- rimuove la prima occorrenza con inserito "due"

//leggo l'elemento di posto zero
string elemento2 = lstValori2[0];

//stampo gli elementi della lista
for (int i = 0; i < lstValori2.Count; i++) {
	Console.WriteLine(lstValori2[i]);
}

// oppure
foreach (string elemento in lstValori2)
{
	Console.WriteLine(elemento);
}

// foreach best effort
foreach (var elemento in lstValori2) {
	Console.WriteLine(elemento);
}

//dictionary è un array/lista chiave-valori
//Dictionary<tipo della chiave, tipo dei valori>

Dictionary<string, int> Vocali= new Dictionary<string, int>()
	{
			{"a", 1},
			{"A", 1},
			{"e",2 },
			{"E",2 },
			{"i",3 },
			{"o",4 },
			{"u",5 }
	}; // non possono esistere chiavi duplicate nella lista


// Vocali.Add ("a", -1);

// voglio accedere all'elemento di posto 2
//string elemento_2 = Vocali[2]; <-- ERRATO perché essendo un elemento fatto di valore e posizione, non posso accedere solo per "posizione/numero valore"

foreach (var elemento in Vocali)
{
	string skey = elemento.Key;
    Console.WriteLine("sto gestendo la chiave: " + skey);
	string sval = elemento.Value.ToString(); // <-- non posso non mettere il ToString perché essendo un valore numerico non può essere direttamente 
											 //     associato a un valore string, ma va "castato".
	Console.WriteLine("sto gestendo ll valore: " + sval);
}

// Per prendere il valore della chiave relativa si usa la funzione ContainsKey
if (Vocali.ContainsKey("E")) {
    Console.WriteLine("Il valore della chiave è:" + Vocali["E"]);
}

//E' possibile cambiare il valore di una chiave
Vocali["A"] = 70;

//Eliminare una chiave e.g. "A" - uso una variabile definita come bool così se l'eliminazione ha dato 
bool bEliminaChiave=Vocali.Remove("A");
bEliminaChiave = Vocali.Remove("A");

//riaggiungiamo la chiave eliminata 
Vocali.Add("A", 100);
//Vocali.Add("A", 100); // Non posso aggiungere una chiave duplicata
//Vocali.Add("A", 101); // Non posso aggiungere una chiave duplicata 

//per terminaree l'applicazione
Console.Write("Premi un tasto per terminare");
ConsoleKeyInfo info = new ConsoleKeyInfo();
info = Console.ReadKey();
Console.WriteLine("hai premuto -->" + info.KeyChar);
