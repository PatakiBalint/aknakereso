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
                //    //lehelyezhető aknák:
                //    double maxAknak = Convert.ToDouble(oszlopMeret * sorMeret * 0.1);
                //    Math.Floor(maxAknak);
                //Console.WriteLine(maxAknak);
            }

        }
    }
}
