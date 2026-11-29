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
    

   
    int max = myRandNumbs[0];
    int min = myRandNumbs[0];
    int posMax = 0;
    int posMin = 0; 
    for (int i = 1; i < n; i++)
    {
    if (myRandNumbs[i] > max)
    {
        max = myRandNumbs[i];
        posMax = i;
    }
    if (myRandNumbs[i] < min)
    {
        min = myRandNumbs[i];
        posMin = i;
    }
    }
    Console.WriteLine ();
    Console.WriteLine ("********************************************");
    Console.WriteLine ($"Maximum: {max})");
    Console.WriteLine ($"Pozice: {posMax})");
    Console.WriteLine ($"Minimum: {min})");
    Console.WriteLine ($"Pozice: {posMin})");
    Console.WriteLine ("********************************************");

    Console.WriteLine($"Maximum: {max}");
    Console.Write("Pozice maximálních prvků: ");
    int countMax = 0;
    for (int i = 0; i < n; i++)
    {
    if (myRandNumbs[i] == max)
    {
        Console.Write($"{i}; ");
        countMax++;
    }
    }
    Console.WriteLine();
    if (countMax > 1)
    {
    Console.WriteLine($"Počet maximálních hodnot: {countMax}");
    }
    Console.WriteLine($"Minimum: {min}");

    Console.Write("Pozice minimálních prvků: ");
    int countMin = 0;
    for (int i = 0; i < n; i++)
    {
    if (myRandNumbs[i] == min)
    {
        Console.Write($"{i}; ");
        countMin++;
    }
    }
    Console.WriteLine();
    if (countMin > 1)
    {
    Console.WriteLine($"Počet minimálních hodnot: {countMin}");
    }

    if (max >= 3)
    {
        for (int i = 0; i < max; i ++)
        {
           int spaces = 0;
           int stars = 0; 
           if (i < max / 2)
            {
                spaces = i;
                stars = max - 2 * i;

            }
            else
            {
               spaces = max - i - 1;
               stars = 2 * i - max + 2;
            }
            for (int sp = 0; sp < spaces; sp++)
            {
               Console.Write(" ");
            }
            for (int st = 0; st < stars; st++)
            {
                Console.Write("*");
            }
            Console.WriteLine();
        }
        
    }
    else
    {
        Console.WriteLine ("Maximum je menší než 3, obrazec se nevykreslí."); 
    }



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