namespace projekt1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            byte oszlopMeret;
            byte sorMeret;
            int aknakSzama;
            bool oszlopHelyes = false;
            bool sorHelyes = false;
            while (true)
            {
                Console.Write("Az oszlopok száma (5-70): ");
                oszlopMeret = Convert.ToByte(Console.ReadLine());
                if (oszlopMeret > 70 || oszlopMeret < 5)
                {
                    Console.WriteLine("HIBA! Érvénytelen tartomány.");
                }
                else { oszlopHelyes = true; }
                Console.Write("Az sorok száma (5-20): ");
                sorMeret = Convert.ToByte(Console.ReadLine());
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

            }
            //lehelyezhető aknák:
            //AI használva: az intervallum bekérésének megvalósítása
            double osszesAkna = Convert.ToDouble(oszlopMeret * sorMeret * 0.1);
            byte minimumAknak = 1;
            byte maximumAknak = Convert.ToByte(Math.Max(1, osszesAkna / 10));
            Console.Write($"Megengedett aknák: 1-{maximumAknak}. Válassz egy mennyiséget: ");
            aknakSzama = Convert.ToByte(Console.ReadLine());


            //megjelenített
            int[,] palyaFrontend = new int[sorMeret, oszlopMeret];

            //backend
            int[,] palyaBackend = new int[sorMeret, oszlopMeret];

            byte aknakTelepitve = 0;
            Random veletlen = new Random();

            //byte i = 0;
            //byte j = 0;
            //while (i < sorMeret)
            //{
            //    veletlen.Next(0, 3);
            //    palyaFrontend[i, j] = 0;
            //    i++; j++;
            //}
            //while (i < sorMeret)
            //{
            //    if (veletlen.Next(0,3) == 0)
            //    {
            //        palyaBackend[i,j] = 1;
            //    }
            //    else
            //    {
            //        palyaBackend[i, j] = 0;
            //    }
            //}
            for (int sorValtozo = 0; sorValtozo < sorMeret; sorValtozo+=1)
            {
                for (int oszlopValtozo = 0; oszlopValtozo < oszlopMeret; oszlopValtozo+=1)
                {
                    palyaBackend[sorValtozo, oszlopValtozo] = 0;
                    palyaFrontend[sorValtozo, oszlopValtozo] = 0;
                }
            }
            while (aknakTelepitve < aknakSzama)
            {
                int sorValtozoAkna = veletlen.Next(0, sorMeret);
                int oszlopValtozoAkna = veletlen.Next(0, oszlopMeret);

                if (palyaBackend[sorValtozoAkna, oszlopValtozoAkna] == 0)
                {
                    palyaBackend[sorValtozoAkna, oszlopValtozoAkna] = 1;
                    aknakTelepitve+=1;
                }
            }
        }
    }
}
