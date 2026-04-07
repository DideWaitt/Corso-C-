namespace Models
{
    public class Studenti
    {
		// Le Variabili

		// Proprieta
		public int StudenteId { get; set; }
		public string Nome { get; set; } = string.Empty;
		public string Cognome { get; set; } = string.Empty;

		// Il costruttore
		public Studenti(int studenteId, string nome, string cognome)
		{
			this.StudenteId = studenteId;
			this.Nome = nome;
			this.Cognome = cognome;
		}

		// I metodi 
		public string GetNomeCompleto()
		{
			return $"{Nome} - {Cognome}";
		}
	}
}

//// Le Proprietà

//public int SudenteId { get; set; }
//public string Nome { get; set; } = string.Empty;
//public string Cognome {{} get; set; } = string.Empty{};


//// Costruttore
//public Studenti( int studenteId, string nome, string cognome)
//{ 

//};

//// Metodi (che sono le funzioni)

//public string GetNomeCompleto(string nome, string cognome)
//{
//	return $"{Nome} - {Cognome}";
//}


//}
//}
