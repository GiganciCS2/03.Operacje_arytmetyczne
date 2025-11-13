namespace operacje_arytmetyczne;

class Program
{
    static void Main(string[] args)
    {
        int a = 5;
        int b = 10;
        int c = 4;

        // 1. DODAWANIE
        int suma = a + b + c;
        Console.WriteLine($"Suma: {suma}"); // 5 + 10 + 4 = 19

        // 2. ODEJMOWANIE
        int roznica = a - b - c;
        Console.WriteLine($"Różnica: {roznica}"); // 5 - 10 - 4 = -9

        // 3. MNOŻENIE
        int iloczyn = a * b;
        Console.WriteLine($"Iloczyn: {iloczyn}"); // 5 * 10 = 50

        // 4. DZIELENIE
        int iloraz = a / c;
        Console.WriteLine($"Iloraz: {iloraz}"); // 5 / 4 = 1 (DLACZEGO NIE 1,25?)

        // 5. MODULO
        int mod = b % c;
        Console.WriteLine($"Reszta z dzielenia: {mod}");
        // 10 % 4 = 2 (bo 10/4 = 2 reszty 2 => 2 * 4 + 2 = 8 + 2 = 10)

        // 6. Która operacja pierwsza?
        int kwd = (a + b * c) / c;
        Console.WriteLine($"Wynik: {kwd}"); 
        // Najpierw nawias, a w nim -> pierwsze mnożenie, więc b * c =  10 * 4 do tego dodajemy a = 5, więc => 40 + 5 = 45. Na końcu dzielimy przez 4, otrzymujemy 11,25. Dzielenie liczb całkowitych doprowadza do utraty precyzji, dlatego w konsoli zobaczymy 11.

        Console.ReadKey();
    }
}
