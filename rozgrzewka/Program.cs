namespace rozgrzewka;

class Program
{
    static void Main(string[] args)
    {
        
        string game = "Red Dead Redemption 2";
        string hero = "Arthur Morgan";
        int age = 41;
        float height = 1.80f;
        decimal wallet = 345.78m;
        char plec = 'm';
        bool canShooting = true;

        Console.WriteLine($"Nazwa gry: {game} \n Postać: {hero} \n Wiek: {age} \n Wzrost: {height} \n Stan konta: {wallet} \n Płeć: {plec} \n Czy potrafi strzelać? {canShooting}");
        Console.ReadKey(); 
    }
}
