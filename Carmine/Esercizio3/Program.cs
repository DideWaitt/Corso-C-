//int a = 10;
//int b = 3;
//Console.WriteLine(a/b);

int qtaDictionary;
Dictionary<int, string> keyValuePairs = new Dictionary<int, string>();
keyValuePairs.Add(1, "uno");
qtaDictionary = keyValuePairs.Count;
Console.WriteLine("Il numero di occorrenze inserite nel dizionario è: " + qtaDictionary);
Console.WriteLine($"Sto stampando il contenuto del dizionario: " + keyValuePairs.ContainsValue);