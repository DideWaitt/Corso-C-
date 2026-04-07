

#region variabili

char oper;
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

if (oper == '+') {
	result = num1 + num2;

}
else if (oper == '-') {
	result = num1 - num2;
	//	Console.WriteLine("Il risultato della sottrazione è: " + result);
}
else if (oper == '*')
{
	result = num1 * num2;
	//	Console.WriteLine("Il risultato della moltiplicazione è: " + result);
}
else if (oper == '/')
{
	if (num2 != 0)
	{
		result = num1 / num2;
	} else { Console.WriteLine("Nella divisione il secondo numero non può essere ZERO"); }
}
//	Console.WriteLine("Il risultato della divisione è: " + result);
else Console.WriteLine("Operazione non valida");

if (num2 != 0)
{
	Console.WriteLine("Il risultato dell'operazione " + oper + " è: " + result);
}

Console.WriteLine("Premi un tasto per uscire");
//Console.ReadKey();

#endregion