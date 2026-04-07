// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");

using System.ComponentModel.Design;
using System.Linq.Expressions;

string sTesto = "Seconda riga";
Console.WriteLine(sTesto);
Console.Write(sTesto);

//per l input 
/*
void carattereIn(double value)
 {
	
  string varInp= Console.ReadLine();
     if (varInp == 'S' )
    	{ Console.WriteLine("Hai digitato il tasto 'S'"); }
     else
        { Console.WriteLine("NON Hai digitato il tasto 'S'"); }
}
*/

string varInp = Console.ReadLine();
Console.WriteLine(varInp);

//tipo nomee_var[valore di inizializzazione];
int i;
int j = 0;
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

try
{
	//tutte le istruzioni che vogliamo eseguire
	Voti2[0] = 1;
	Voti2[1] = 2;
	Voti2[2] = 3;
	Voti2[3] = 4;
}
catch (Exception errore)
{
	Console.WriteLine("Errore nel caricare i voti");
}

Console.Clear();
Console.WriteLine("Usiamo le stringhe");
string s1 = "Prova 1";
string s2 = "stringa 2";

string s3 = "";

//concatenazione di più stringhe
s3 = s1 + " " + s2;
Console.WriteLine("stampo la stringa ottenuta concatenando s1 e s2 --> " + s3);

//tutto in maiuscolo
string sMaiuscolo = s3.ToUpper();

//tutto in minuscolo
string sMinuscolo = s3.ToLower();

//Sostituire in s3 la parola "stringa" con "frase"
string s4 = s3.Replace("stringa", "frase");

Console.WriteLine("La nuova stringa è: " + s4);