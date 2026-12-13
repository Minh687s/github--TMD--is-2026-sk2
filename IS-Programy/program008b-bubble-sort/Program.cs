using System.Diagnostics;
Console.Clear();
string again = "a";
// .ToLower() převede vstup na malá písmena, takže program bude pokračovat při zadávání "a" tak i "A"
while(again.ToLower() == "a" )
{
    Console.WriteLine();
    Console.Clear();
    Console.WriteLine("******************************************");
    Console.WriteLine("***** Generátor pseudonáhodných čísel ****");
    Console.WriteLine("******************************************");
    Console.WriteLine("******************************************");
    Console.WriteLine("******************************************");
    Console.WriteLine("******************************************");

    // Vstup pro počet generovaných čísel
    Console.Write("Zadejte počet generovaných čísel (celé číslo): ");
    int n;
    while(!int.TryParse(Console.ReadLine(), out n) || n <= 0)
    {
        Console.Write("Nezadali jste platné celé číslo! Zadejte počet generovaných čísel znovu (celé číslo): ");
    }

    // Vstup pro delní mez
    Console.Write("Zadejte dolní mez(celé číslo): ");
    int lowerBound;
    while(!int.TryParse(Console.ReadLine(), out lowerBound))
    {
        Console.Write("Nezadali jste celé číslo! Zadejte dolní mez znovu (celé číslo): ");
    }
    // Vstup pro horní mez
    Console.Write("Zadejte horní mez(celé číslo větší nebo rovno hodnotě pro dolní mez): ");
    int upperBound;
    while(!int.TryParse(Console.ReadLine(), out upperBound) || upperBound <= lowerBound)
    {
        Console.Write("Nezadali jste celé číslo! Zadejte horní mez znovu (celé číslo): ");
    }

    // Rekapitulace zadaných hodnot 
    Console.WriteLine();
    Console.WriteLine("============================================");
    // Výpis zadaných hodnot do jednoho řádku
    Console.WriteLine($"Počet generovaných čísel: {n}; Dolní mez: {lowerBound}; Horní mez: {upperBound}");
    Console.WriteLine("============================================");
    Console.WriteLine();
    // Jádro algoritmu 
    int[] myRandNumbs = new int[n];
    Random myRandNumb = new Random();
    Console.WriteLine("Generovaná pseudonáhodná čísla: ");
    for (int i = 0; i < myRandNumbs.Length; i++)
    {
        myRandNumbs[i] = myRandNumb.Next(lowerBound, upperBound + 1);
        Console.Write ($"{myRandNumbs[i]}; ");
    }
    
    long numberCompare = 0;
    long numberChange = 0;
    Stopwatch myStopwatch = new Stopwatch();
    myStopwatch.Start();
    Console.WriteLine("******************************************");
    for (int i = 0; i < n - 1; i ++)
    {
        for (int j = 0; j < n - 1 - i; j ++)
        {   
            numberCompare++;
            if(myRandNumbs[j] < myRandNumbs[j + 1])
            {
                int tmp = myRandNumbs[j + 1];
                myRandNumbs[j + 1] = myRandNumbs [j];
                myRandNumbs[j] = tmp;
                numberChange++;
             }
        }
    }
    int max = myRandNumbs[0];
    int druheMax = max;
    for (int i = 1; i < n; i++) 
    {
        if (myRandNumbs[i] < max) 
        {
        druheMax = myRandNumbs[i];
        break;
        }
    }
    int vyska = druheMax;
    int sirka = 10; // Můžete změnit podle zadání
    for (int i = 0; i < vyska; i++) 
    {
        for (int j = 0; j < sirka; j++) 
        {
            if (i < 2 || i >= vyska - 2 || j == 0 || j == sirka - 1) 
            {
            Console.Write("*");
            } 
            else 
            {
            Console.Write(" ");
            }
        }
    Console.WriteLine(); // Odřádkování na konci řádku
    }
    myStopwatch.Stop();
    Console.WriteLine("******************************************");
    for (int i = 0; i < n; i ++)
    {
        Console.Write ($"{myRandNumbs[i]}; ");
    }
    Console.WriteLine("Analýza bubble sort algoritmu:");
    Console.WriteLine($"Čas provedení: {myStopwatch.ElapsedMilliseconds} ms");
    Console.WriteLine($"Počet porovnání: {numberCompare}");
    Console.WriteLine($"Počet výměn: {numberChange}");

    // Jádro algoritmu
    
    // Dotaz směrem k uživateli na opakování
    Console.WriteLine();
    Console.WriteLine();
    Console.WriteLine("Pro opakování programu stislněte klávesu a. Následně potvrďte klávesou Enter. ");
    Console.WriteLine("Jakokouli jinou klávesou program ukončíte.");
    Console.WriteLine();
    Console.Write("Chcete program spustit znovu? ");
    again = Console.ReadLine() ?? "";

} 