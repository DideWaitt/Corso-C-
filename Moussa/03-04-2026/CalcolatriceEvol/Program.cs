// Se

#region   variabili

using System.Linq.Expressions;

char oper;
const char add = '+';
const char less = '-';
const char per = '*';
const char div = '/';
double num1;
double num2;
double result;

#endregion


#region MainProgr

Console.WriteLine("========== CALCOLATRICE ==========");

Console.Write("Inserisci il primo numero: ");
num1 = Convert.ToDouble(Console.ReadLine());

Console.Write("Inserisci il secondo numero: ");
num2 = Convert.ToDouble(Console.ReadLine());

Console.Write("Scegli un peratore ( +, -, *, /) ");
oper = Convert.ToChar(Console.ReadLine()!);

result = 0;

// gestione dell'operazione in relazione all'operatore
switch(oper)
	{
		case add:
			result = num1 + num2;
		break;
		case less:
			result = num1 - num2;
		break;
		case per:
			result = num1 * num2;
		break;
		case div:
		if (num2 != 0)
		{
			result = num1 / num2;
		}
		else { Console.WriteLine("Nella divisione il secondo numero non può essere ZERO"); }
		break;
		default:
        Console.WriteLine("L'operatore inserito non è corretto: " + oper);
		break;

	}
if (num2 != 0)
{
	Console.WriteLine("Il risultato dell'operazione " + oper + " è: " + result);
}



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

#endregion