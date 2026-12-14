namespace projekt1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool oszlopHelyes = false;
            bool sorHelyes = false;
            while (true)
            {
                Console.Write("Az oszlopok száma (5-70): ");
                byte oszlopMeret = Convert.ToByte(Console.ReadLine());
                if (oszlopMeret > 70 || oszlopMeret < 5)
                {
                    Console.WriteLine("HIBA! Érvénytelen tartomány.");
                }
                else { oszlopHelyes = true; }
                Console.Write("Az sorok száma (5-20): ");
                byte sorMeret = Convert.ToByte(Console.ReadLine());
                if (sorMeret > 20 || sorMeret < 5)
                {
                    Console.WriteLine("HIBA! Érvénytelen tartomány.");
                }
                else { sorHelyes = true; }
                if (sorHelyes && oszlopHelyes)
                {
                    //Console.WriteLine($"{oszlopMeret} {sorMeret}");
                    Console.WriteLine("Sikeres input. Adatok elmentve.");
                    break;
                }
                //lehelyezhető aknák:
                //AI használva: az intervallum bekérésének megvalósítása
                double osszesAkna = Convert.ToDouble(oszlopMeret * sorMeret * 0.1);
                byte minimumAknak = 1;
                byte maximumAknak = Convert.ToByte(Math.Max(1, osszesAkna / 10));
                Console.Write($"Megengedett aknák: 1-{maximumAknak}. Válassz egy mennyiséget: ");
                byte aknakSzama = Convert.ToByte(Console.ReadLine());

            }

        }
    }
}
