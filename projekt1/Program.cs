namespace projekt1
{
    internal class Program
    {
        //ai használva: a palyaBackend és palyaFrontend tömbök kiírásának megvalósítása
        static void Main(string[] args)
        {
            static void PalyaKiiro(int[,] palyaBackend, int[,] palyaFrontend)
            {
                int sorMeret = palyaBackend.GetLength(0);
                int oszlopMeret = palyaBackend.GetLength(1);

                Console.WriteLine();

                for (int sor = 0; sor < sorMeret; sor++)
                {
                    for (int oszlop = 0; oszlop < oszlopMeret; oszlop++)
                    {
                        if (palyaFrontend[sor, oszlop] == -1)
                        {
                            Console.Write(0);
                        }
                        else if (palyaFrontend[sor, oszlop] == 1)
                        {
                            Console.Write(1);
                        }
                        else
                        {
                            Console.Write($"{palyaFrontend[sor, oszlop]}");
                        }
                    }

                    Console.WriteLine();
                }

                Console.WriteLine();
            }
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
            for (int sorValtozo = 0; sorValtozo < sorMeret; sorValtozo += 1)
            {
                for (int oszlopValtozo = 0; oszlopValtozo < oszlopMeret; oszlopValtozo += 1)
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
                    aknakTelepitve += 1;
                }
            }
            string oszlopLoves;
            string sorLoves;
            int lovesekSzamaOsszesen = 0;
            byte kilottAknakSzamaOsszesen = 0;
            while (true)
            {

                Console.WriteLine($"A bal felső mező az (1, 1). Az oszlopszám jobbra, a sorszám lefelé nő.\n|Lövések száma: {lovesekSzamaOsszesen}" +
                    $"| Még meglévő aknák száma: {aknakSzama - kilottAknakSzamaOsszesen} |Pontosság: ");
                {//kilottAknakSzamaOsszesen/lovesekSzamaOsszesen*100}%");



                    //itt kérem be az Y koordinátát (így is átláthatatlan a kód)
                    Console.Write("Add meg az oszlop Y koordinátát, ahova lőni szeretnél:  ");
                    oszlopLoves = Convert.ToString(Console.ReadLine()).ToLower();

                    if (oszlopLoves == "exit")
                    {
                        break;
                    }
                    else if (oszlopLoves == "map")
                    {
                        PalyaKiiro(palyaBackend, palyaFrontend);
                        continue;
                    }


                    //itt van az X koordináta:
                    Console.Write("Add meg a sor X koordinátát, ahova lőni szeretnél:  ");
                    sorLoves = Convert.ToString(Console.ReadLine()).ToLower();
                    lovesekSzamaOsszesen++;
                    if (sorLoves == "exit")
                    {
                        break;
                    }
                    else if (sorLoves == "map")
                    {
                        PalyaKiiro(palyaBackend, palyaFrontend);
                        continue;
                    }

                    byte kilottAkank = 0;
                    int oszlop = Convert.ToInt32(oszlopLoves) - 1;
                    int sor = Convert.ToInt32(sorLoves) - 1;
                    if (palyaBackend[sor, oszlop] == 1)
                    {
                        Console.WriteLine("Találat! Az akna semlegesítve.");
                        palyaFrontend[sor, oszlop] = 1;
                        kilottAknakSzamaOsszesen++;
                        PalyaKiiro(palyaBackend, palyaFrontend);
                        kilottAkank++;
                        if (kilottAkank == aknakSzama)
                        {
                            Console.WriteLine("Gratulálok! Minden akna semlegesítve.");
                            break;
                        }
                    }
                    else
                    {
                        Console.WriteLine("Mellé lőttél! Nincs akna ezen a mezőn.");
                        palyaFrontend[sor, oszlop] = 2;
                        PalyaKiiro(palyaBackend, palyaFrontend);
                        //if (palyaBackend[sor + 1, oszlop] == 1)
                        //{
                        //    Console.WriteLine("Akna keletre");
                        //}
                        //else if (palyaBackend[sor - 1, oszlop] == 1)
                        //{
                        //    Console.WriteLine("Akna nyugatra");
                        //}
                        //else if (palyaBackend[sor, oszlop + 1] == 1)
                        //{
                        //    Console.WriteLine("Akna délre");
                        //}
                        //else if (palyaBackend[sor, oszlop - 1] == 1)
                        //{
                        //    Console.WriteLine("Akna északra");
                        //}
                    }
                }
            }
        }
    }
}
