//using System.Globalization;

////Console.WriteLine("Gestione Date");

////DateTime dt = DateTime.Now;

////Console.WriteLine("Ora di dt-->" + dt.Hour);


////string[] dateFmt = {"M/d/yyyy h:mm:ss tt", "M/d/yyyy h:mm tt",
////		 "MM/dd/yyyy hh:mm:ss", "M/d/yyyy h:mm:ss",
////		 "M/d/yyyy hh:mm tt", "M/d/yyyy hh tt",
////		 "M/d/yyyy h:mm", "M/d/yyyy h:mm",
////		 "MM/dd/yyyy hh:mm", "M/dd/yyyy hh:mm","yyyy/MM/dd","dd/MM/yyyy",
////		 "dd/MM/yyyy HH:mm:ss","dd/MM/yyyy HH.mm.ss","yyyy-MM-dd"
////};


//string dataStringa;
//Console.WriteLine("Inserire la data nel formato desiderato per verificare se formalmente corretta: ");
//dataStringa=Console.ReadLine();
////= "29-02-2024";
//string[] formati = //{ "dd/MM/yyyy", "d/M/yyyy", "dd-MM-yyyy" };
//{"M/d/yyyy h:mm:ss tt", "M/d/yyyy h:mm tt",
//		 "MM/dd/yyyy hh:mm:ss", "M/d/yyyy h:mm:ss",
//		 "M/d/yyyy hh:mm tt", "M/d/yyyy hh tt",
//		 "M/d/yyyy h:mm", "M/d/yyyy h:mm",
//		 "MM/dd/yyyy hh:mm", "M/dd/yyyy hh:mm","yyyy/MM/dd","dd/MM/yyyy",
//		 "dd/MM/yyyy HH:mm:ss","dd/MM/yyyy HH.mm.ss","yyyy-MM-dd","d.M.yy"
//};

//DateTime dataRisultato;

//// TryParseExact restituisce un booleano (true/false)
//if (DateTime.TryParseExact(dataStringa,
//						   formati,
//						   new CultureInfo("it-IT"), // Imposta cultura italiana
//						   DateTimeStyles.None,
//						   out dataRisultato))
//{
//	Console.WriteLine($"Conversione riuscita: {dataRisultato.ToLongDateString()}");
//}
//else
//{
//	Console.WriteLine("Formato data non valido.");
//}




//#region   variabili

//using System.Linq.Expressions;

//char oper;
//const char add = '+';
//const char less = '-';
//const char per = '*';
//const char div = '/';
//double num1;
//double num2;
//double result;

//#endregion


//#region MainProgr

//Console.WriteLine("========== CALCOLATRICE ==========");

//Console.Write("Inserisci il primo numero: ");
//num1 = Convert.ToDouble(Console.ReadLine());

//Console.Write("Inserisci il secondo numero: ");
//num2 = Convert.ToDouble(Console.ReadLine());

//Console.Write("Scegli un peratore ( +, -, *, /) ");
//oper = Convert.ToChar(Console.ReadLine()!);

//result = 0;

//// gestione dell'operazione in relazione all'operatore
//switch (oper)
//{
//	case add:
//		result = num1 + num2;
//		break;
//	case less:
//		result = num1 - num2;
//		break;
//	case per:
//		result = num1 * num2;
//		break;
//	case div:
//		if (num2 != 0)
//		{
//			result = num1 / num2;
//		}
//		else { Console.WriteLine("Nella divisione il secondo numero non può essere ZERO"); }
//		break;
//	default:
//		Console.WriteLine("L'operatore inserito non è corretto: " + oper);
//		break;

//}
//if (num2 != 0)
//{
//	Console.WriteLine("Il risultato dell'operazione " + oper + " è: " + result);
//}



//if (oper == '+')
//{
//	result = num1 + num2;

//}
//else if (oper == '-')
//{
//	result = num1 - num2;
//	//	Console.WriteLine("Il risultato della sottrazione è: " + result);
//}
//else if (oper == '*')
//{
//	result = num1 * num2;
//	//	Console.WriteLine("Il risultato della moltiplicazione è: " + result);
//}
//else if (oper == '/' && num2!= 0)
//{
//	if (num2 != 0)
//	{
//		result = num1 / num2;
//	}
//	else { Console.WriteLine("Nella divisione il secondo numero non può essere ZERO"); }
//}
////	Console.WriteLine("Il risultato della divisione è: " + result);
//else Console.WriteLine("Operazione non valida");

//if (num2 != 0)
//{
//	Console.WriteLine("Il risultato dell'operazione " + oper + " è: " + result);
//}

//Console.WriteLine("Premi un tasto per uscire");
////Console.ReadKey();

//#endregion


// See https://aka.ms/new-console-template for more information
using System;
using System.Globalization;

Console.WriteLine("Gestione Date");

#region dichiarazione funzioni
//qui dichiaro tutte le mie funzioni

static double[] RettaCompleta(double[] t)
{
	double[] arrRisultato = new double[t.Length];
	//scrivo il ciclo che prende i vari t[i] e riempie arrRisultato
	return arrRisultato;
}//RettaCompleta
static double Retta(double t)
{
	double risultato = 0;

	risultato = 3 * t + 2;

	risultato = risultato + 2;
	return risultato;
}//Retta

bool FunzioneRef(double t, ref double risultato)
{
	bool bResult = false;
	try
	{
		risultato = t * 3 + 2;
		bResult = true;
	}
	catch (Exception ex)
	{
		bResult = false;
	}
	return bResult;
}//FunzioneRef

//Funzione che non restituisco nulla al chiamante
void FunzioneVoid(double d, ref double r)
{
	//non deve mai terminare con return
	r = d * 3 + 2;
}//FunzioneVoid

string[] Split(string origine, string separatore)
{
	string[] arrResult;

	arrResult = origine.Split(separatore);
	return arrResult;
}//Split

#region Funzioni di calcolo
static string Inverti(string s)
{
	string risultato = "";

	return risultato;
}//Inverti
#endregion
static double Calcolo(double t)
{
	double risultato = 0;
	if (t == 0)
	{
		return 0;
	}
	else
	{
		risultato = 1 / t;
		return risultato;
	}

}//calcolo

#endregion

#region Main
DateTime dt = DateTime.Now;

Console.WriteLine("Ora di dt-->" + dt.ToString());


Console.Clear();
string dataStringa = "29-02-2024";
string[] formati = { "dd/MM/yyyy", "d/M/yyyy", "dd-MM-yyyy" };
DateTime dataRisultato;

// TryParseExact restituisce un booleano (true/false)
if (DateTime.TryParseExact(dataStringa,
						   formati,
						   new CultureInfo("it-IT"), // Imposta cultura italiana
						   DateTimeStyles.None,
						   out dataRisultato))
{
	Console.WriteLine($"Conversione riuscita: {dataRisultato.ToLongDateString()}");
}
else
{
	Console.WriteLine("Formato data non valido.");
}


//introduciamo le function

double y = 0;
double d = 0; ;
try
{
	d = Convert.ToDouble(Console.ReadLine());
	y = Retta(d);
}
catch (Exception ex)
{
	Console.WriteLine("Numero non valido");
}
Console.WriteLine("Il risultato è -->" + y);
ConsoleKeyInfo sTasto = Console.ReadKey();

//vogliamo fare una funzione che deve restituire 2 valori

bool bEseguita = false;
double r = 0;
bEseguita = FunzioneRef(d, ref r);
FunzioneVoid(d, ref r);
#endregion