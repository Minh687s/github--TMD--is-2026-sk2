Console.Clear();
string again = "a";
// .ToLower() převede vstup na malá písmena, takže program bude pokračovat při zadávání "a" tak i "A"
while (again.ToLower() == "a")
{
    Console.Clear();
    Console.WriteLine("******************************************");
    Console.WriteLine("***** Generátor pseudonáhodných čísel ****");
    Console.WriteLine("******************************************");

    Console.Write("Zadejte počet generovaných čísel (celé číslo): ");
    int n;
    while (!int.TryParse(Console.ReadLine(), out n) || n <= 0)
    {
        Console.Write("Nezadali jste platné celé číslo! Zadejte počet generovaných čísel znovu: ");
    }

    Console.Write("Zadejte dolní mez (celé číslo): ");
    int lowerBound;
    while (!int.TryParse(Console.ReadLine(), out lowerBound))
    {
        Console.Write("Nezadali jste celé číslo! Zadejte dolní mez znovu: ");
    }

    Console.Write("Zadejte horní mez (větší nebo rovno dolní mezi): ");
    int upperBound;
    while (!int.TryParse(Console.ReadLine(), out upperBound) || upperBound <= lowerBound)
    {
        Console.Write("Nezadali jste platnou horní mez! Zadejte horní mez znovu: ");
    }

    Console.WriteLine();
    Console.WriteLine($"Počet: {n}; Dolní mez: {lowerBound}; Horní mez: {upperBound}");
    Console.WriteLine("Generovaná pseudonáhodná čísla:");

    int[] myRandNumbs = new int[n];
    Random myRandNumb = new Random();

    for (int i = 0; i < myRandNumbs.Length; i++)
    {
        myRandNumbs[i] = myRandNumb.Next(lowerBound, upperBound + 1);
        Console.Write($"{myRandNumbs[i]}; ");
    }

    Console.WriteLine();
    Console.WriteLine();
    Console.Write("Chcete program spustit znovu? (a/n): ");
    again = Console.ReadLine() ?? "";
}

Console.WriteLine();
Console.WriteLine("=== Malá hra: Kostky ===");

Random random = new Random();
int playerScore = 0;
int computerScore = 0;
string gameAgain = "a";

while (gameAgain.ToLower() == "a")
{
    int playerRoll = random.Next(1, 7);
    int computerRoll = random.Next(1, 7);

    Console.WriteLine($"Vy: {playerRoll}  |  Pocitac: {computerRoll}");

    if (playerRoll > computerRoll)
    {
        playerScore++;
        Console.WriteLine("Toto kolo vyhrál hráč.");
    }
    else if (playerRoll < computerRoll)
    {
        computerScore++;
        Console.WriteLine("Toto kolo vyhrál počítač.");
    }
    else
    {
        Console.WriteLine("Remíza.");
    }

    Console.WriteLine($"Skóre - Vy: {playerScore}; Počítač: {computerScore}");
    Console.Write("Hrát další kolo? (a/n): ");
    gameAgain = Console.ReadLine() ?? "";
}

Console.WriteLine();
Console.WriteLine("=== Malá hra: Hádání čísla ===");

int secretNumber = random.Next(1, 11);
int tip = 0;

while (tip != secretNumber)
{
    Console.Write("Hádej číslo od 1 do 10: ");

    while (!int.TryParse(Console.ReadLine(), out tip))
    {
        Console.Write("Zadejte celé číslo: ");
    }

    if (tip < secretNumber)
    {
        Console.WriteLine("Hledané číslo je větší.");
    }
    else if (tip > secretNumber)
    {
        Console.WriteLine("Hledané číslo je menší.");
    }
}

Console.WriteLine($"Správně, tajné číslo bylo {secretNumber}!");