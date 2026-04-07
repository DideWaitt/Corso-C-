// See https://aka.ms/new-console-template for more information

using System.Runtime.CompilerServices;

string nomeUtente;
string cognomeUtente = "Marchini";
int eta = 52;
string email = "davide.marchini@gmail.com";
string prefisso = "+39";
long telefono = 3356586382;
string CF = "MRCDVD73P14F205I";


Console.WriteLine($"Nome Utente: {nomeUtente}\nCognome Utente: {cognomeUtente}\neta: " +
	$"{eta}\nemail: {email}\nTelefono: {prefisso}{telefono}\nCodice Fiscale: {CF}");