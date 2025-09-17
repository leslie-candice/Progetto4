using System.Collections.Generic;
using System.Globalization;
using System.Runtime.Intrinsics.Arm;

List<int> listaNumerico = new List<int>();// creazione lista interi

List<string> listaNomi = new();

listaNumerico.Add(100);
listaNumerico.Add(200);
listaNumerico.Add(300);

listaNomi.Add("Malimeta");
listaNomi.Add("Leslie");
listaNomi.Add("Candice");

for(int elemento  = 0; elemento <listaNumerico.Count; elemento++)
{
    Console.WriteLine(listaNumerico[elemento] + " ");
}


foreach(string nome in listaNomi)
{
    Console.WriteLine(nome.ToUpper() + " ");
}

Console.WriteLine();
//nizializza una lista di stringhe con i nomi degli studenti
List<string> repositoryStudente = new(){"Mario Rossi", "Luigi Bianchi", "Giulia Verdi", "Anna Neri", "Paolo Gialli", "Sara Blu", "Luca Arancioni", "Marta Viola"};

//Inizializza una lista di interi con i voti degli studenti, in corrispondenza con l'array dei nomi
List<int> repositoryVoti = new() { 18, 30, 22, 23, 26, 22,28, 24 };

int isScelta = -1;//Inizializza la variabile di scelta dell'utente a un valore diverso da 0


//Funzione che mostra il menu delle opzioni all'utente
static void Menu()
{ 
    Console.WriteLine("1. Stampa elenco studenti\n"); // Opzione 1: stampa tutti gli studenti
    Console.WriteLine("2. Stampa elenco studenti con voto tra 24 e 30\n"); // Opzione 2: stampa studenti con voto tra 24 e 30
    Console.WriteLine("3. Stampa studenti con voto massimo\n"); // Opzione 3: stampa studenti con voto massimo
    Console.WriteLine("0. Termina"); // Opzione 0: termina il programma
}

while (isScelta!=0)
{
    Menu();

    Console.Write("Scegli un'opzione: "); // Chiede all'utente di inserire una scelta
    string input = Console.ReadLine(); // recupero la risposta dell'utente
    bool convert = int.TryParse(input, out isScelta); // convert  convertisce la scelta dell'utente che una char in  int
    
    if(!convert)
    {
        Console.WriteLine("input non valido inserisci un numero: ");
        isScelta = -1;
        continue;// Torna all'inizio del ciclo
    }
    switch (isScelta) // Valuta la scelta dell'utente
    {
        case 1:
            // Stampa l'elenco di tutti gli studenti e i loro voti
            StampaElenco(repositoryStudente);
            break;
        case 2:
            // Stampa gli studenti con voto tra 24 e 30 (inclusi)
            ElencoPerRange(repositoryStudente, repositoryVoti);
            break;
        case 3:
            // Stampa gli studenti che hanno ottenuto il voto massimo
            VotoMassimo(repositoryStudente, repositoryVoti);
            break;
        case 0:
            // Termina il programma (esce dal ciclo)
            Console.WriteLine("Programma terminato.");
            break;
        default:
            // Gestisce eventuali scelte non valide
            Console.WriteLine("Scelta non valida. Riprova.");
            break;
    }


}

// 1. Stampa l'elenco completo degli studenti e dei loro voti
static void StampaElenco(List<string> studenti)
{
    Console.WriteLine("\nElenco completo degli studenti:");
    for (int i = 0; i < studenti.Count; i++)
    {
        Console.WriteLine($"Studente: {studenti[i]}");
    }
}//endStampaElenco
 //stampa elenco dello studenti in ordine descrecente

static void StampaDecre(string[] studenti)
{
    Console.WriteLine("Lista degli studenti in ordine descrecente");
    for (int i = studenti.Length - 1; i >= 0; i--)
    {
        Console.WriteLine($"studenti: {studenti[i]}");
    }
}//endDesc

// 2. Stampa studenti con voto tra 24 e 30 (inclusi)
static void ElencoPerRange(List<string> studenti, List<int> voti)
{
    Console.WriteLine("\nStudenti con voto tra 24 e 30:");
    bool trovati = false;
    for (int i = 0; i < studenti.Count; i++)
    {
        if (voti[i] >= 24 && voti[i] <= 30)
        {
            Console.WriteLine($"Studente: {studenti[i]}, Voto: {voti[i]}");
            trovati = true;
        }
    }
    if (!trovati)// se non c'è nell'elenco studenti avendo un voto >=24
    {
        Console.WriteLine("Nessuno studente con voto nel range indicato.");
    }
}//endStampaRange

//studenti bucciato

static void ElencoBucciato(List<string> studenti, List<int> voti)
{
    bool trovato = false;
    for (int i = 0; i < voti.Count; i++)
    {
        if (voti[i] < 18)
        {
            Console.WriteLine($"Studente: {studenti[i]}, Voto: {voti[i]}");
            trovato = true;
        }
    }
    if (!trovato)
    {
        Console.WriteLine("Nessuno studente con voto nel range indicato.");
    }
}

// 3. Stampa studenti che hanno preso il voto massimo
static void VotoMassimo(List<string> studenti, List<int> voti)
{
    int votoMax = voti[0];

    for (int i = 0; i < voti.Count; i++)
    {
        if (voti[i] > votoMax)
            votoMax = voti[i];
    }

    Console.WriteLine($"\nStudenti con voto massimo ({votoMax}):");
    for (int i = 0; i < studenti.Count; i++)
    {
        if (voti[i] == votoMax)
        {
            Console.WriteLine($"Studente: {studenti[i]}, Voto: {voti[i]}");
        }
    }
}

// Proprietò length della stringa
string testo = "Ciao Mario";
int lengthTesto = testo.Length; 
Console.WriteLine(" la lunghezza del testo è: " + lengthTesto);

// metodo ToUpper

string textMinuscolo = "Ciao sono una studentessa della talenform e passo il mio tempo a fare c#";
string textMaiuscolo = textMinuscolo.ToUpper();
Console.WriteLine(textMaiuscolo);

// metodo ToUpper
string s1 = textMaiuscolo.ToLower();
Console.WriteLine(s1);

// metodo indexof()
int posCarattere= textMaiuscolo.IndexOf("#");
Console.WriteLine(posCarattere);

// estrazione di una sotto stringa
string mess = "Puoi contestualmente alla formalizzazione dell'accordo ( cioè quando ti invierò la PEC) emettere la fattura.";
int startChar = mess.IndexOf("(")+1;
int endChar = mess.IndexOf(")");
string messaggio = mess.Substring(startChar, endChar -startChar);
Console.WriteLine(messaggio);

// primi 10 caratteri
string primi10Char = mess.Substring(0, 10);
Console.WriteLine(primi10Char);

//gli ultimi 10 caratteri
string ultimiChar = mess.Substring(mess.Length -10);
Console.WriteLine(ultimiChar);

// l'ultimo carattero 
string lastChar = mess.Substring(mess.Length-1);
Console.WriteLine(lastChar);

