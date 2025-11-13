namespace konwersje;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Podaj liczbę:");
        int DajInt = int.Parse(Console.ReadLine());

        Console.WriteLine($"1: Wartość: {DajInt} Typ: {DajInt.GetType().Name} ");

        string JednakString = DajInt.ToString();

        Console.WriteLine($"2: Wartość: {JednakString} Typ: {JednakString.GetType()} ");

        float DajFloata = (float)DajInt;

        int JednakInt = (int)DajFloata;

        Console.WriteLine($"3: Wartość: {DajFloata} Typ: {DajFloata.GetType().Name} ");
        Console.WriteLine($"4: Wartość: {JednakInt} Typ: {JednakInt.GetType().Name} ");
    }
}
