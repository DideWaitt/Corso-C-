//List<string> listaStudenti = [];
//listaStudenti.Add("Mario");

//List<Dictionary<int,string>> listaStudenti = [];



//List<string> listaStudenti = new() {
//	new("Mario"),
//	new("Luca"),
//	new("Davide")
//};

//for (int studente = 0; studente < listaStudenti.Count; studente++)
//{
//	Console.WriteLine(listaStudenti[studente]);
//}


// Array 2D e 3D (Multidimensionali)

//string[] Studenti = new string[5];	// esempio 1
//Studenti[0] = "1";					// esempio 1

//string[] Studenti = new string[7]		// esempio 2
//{										// esempio 1
//	"Lunedì",
//	"Martedì",
//	"Mercoledì",
//	"Giovedì",
//	"Venerdì",
//	"Sabato",							// esempio 2
//	"Domenica",							// esempio 2
//};									// esempio 2

// Array BIdimensionale
using System.Linq.Expressions;

int[,] matrice = {
	{ 1, 2, 3, 4 },
	{ 2, 4, 6, 8 },
	{ 3, 6, 9, 12 }
};

// Per accedere al singolo elemento, occorre fare:
Console.WriteLine("Elemento matrice: " + matrice[2,2]);

// Per stampare tutto occorre fare un ciclo di stampa riga/colonna

//for (int righe=0; righe < matrice.LongLength; righe++)
//{
//	for (int colonne=0; colonne<matrice.Length; colonne++)
//	{
//        Console.WriteLine("Elementi: " + matrice[righe,colonne]);
//	}
//}
Console.WriteLine("Elementi: " + matrice.GetEnumerator());