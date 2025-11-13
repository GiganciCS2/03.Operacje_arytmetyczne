namespace zadania;
using System;
class Program
{
    static void Main(string[] args)
    {
        /* --------ZADANIE 1.-------- 
        Napisz program, który wyliczy wartość wyrażenia:
            𝒙 = 𝟒𝒅 + 𝟑 − 𝟕𝒆 − 𝑭
        
        Niewiadome d oraz e powinny być zmiennymi, których wartości są podawane przez użytkownika. Niewiadoma F to stała, której wartość nie ulegnie zmianie.
        */

        float d, e;
        const float F = 3.14f;

        Console.WriteLine("Podaj wartość niewiadomej d:");
        d = float.Parse(Console.ReadLine());


        Console.WriteLine("Podaj wartość niewiadomej e:");
        e = float.Parse(Console.ReadLine());

        float x = 4 * d + 3 - 7 * e - F;
        Console.WriteLine($"Wynik: x = 4 * {d} + 3 - 7 * {e} - {F} =  {x} \n\n");

        Console.ReadKey();

        /* --------ZADANIE 2.-------- 
            Napisz program, który będzie obliczać pole trapezu (a + b)*h / 2 Zmienne h, a i b mają być wprowadzane przez użytkownika podczas wykonywania programu.
        */

        Console.WriteLine("Podaj długość podstawy a: ");
        double a = double.Parse(Console.ReadLine());

        Console.WriteLine("Podaj długość podstawy b: ");
        double b = double.Parse(Console.ReadLine());

        Console.WriteLine("Podaj wysokość h: ");
        double h = double.Parse(Console.ReadLine());

        double Pt = (a + b) * h / 2;

        Console.WriteLine($"Pole trapezu wynosi: {Pt} \n\n");

        Console.ReadKey();

        /* --------ZADANIE 3.-------- 
            Napisz program, który policzy czas pobierania pliku. Użytkownik będzie wpisywać 2 informacje: wielkość pliku w Gigabajtach oraz prędkość internetu w Megabitach.
        */
        Console.WriteLine("Podaj wagę pliku (w GB):");
        float file = float.Parse(Console.ReadLine());

        Console.WriteLine("Podaj prędkość internetu (w Mb/s):");
        float internetSpeedMbs = float.Parse(Console.ReadLine());

        float InternetSpeedMB = internetSpeedMbs / 8;
        float fileMB = file * 1024;

        float downloadTime = fileMB / InternetSpeedMB / 60;

        Console.WriteLine($"Do pobrania pliku o wadze {file} GB ({fileMB} MB) przy prędkości internetu {internetSpeedMbs} Mb/s potrzeba {downloadTime} minut");

        Console.ReadKey();


        /* --------ZADANIE 4.-------- 
            Napisz program obliczający pole koła. Użyj do tego metod i stałych z klasy Math.
        */

        Console.WriteLine("Podaj promień koła:");
        float r = float.Parse(Console.ReadLine());

        double pole = Math.PI * Math.Pow(r, 2);

        Console.WriteLine($"Pole koła wynosi: {pole}");


        Console.ReadKey();

        /* --------ZADANIE 5.-------- 
            Napisz program obliczający objętość kuli z wykorzystaniem klasy Math, gdzie promień kuli zostanie pobrany od użytkownika  z konsoli.
        */

        Console.WriteLine("Podaj promień kuli:");
        double r_kuli = double.Parse(Console.ReadLine());

        double objetosc_kuli = 4 / 3 * Math.PI * Math.Pow(r_kuli, 3);

        Console.WriteLine($"Objętość kuli wynosi: {objetosc_kuli}");


        Console.ReadKey();


        /* --------ZADANIE 6.-------- 
            Napisz program przeliczający stopnie Fahrenheita na Celsjusza.
        */

        Console.WriteLine("Podaj temperaturę w stopniach Fahrenheita:");
        double T_fahrenheit = double.Parse(Console.ReadLine());

        double T_celsjusz = (T_fahrenheit - 32) * ((double)5 / 9);

        Console.WriteLine($"Temperatura {T_fahrenheit} st. F jest równa temperaturze {Math.Round(T_celsjusz, 2)} st. C");


    }
}
