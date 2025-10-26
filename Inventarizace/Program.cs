using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventarizace
{
    class Program
    {
        static void Main(string[] args)
        {
            List<Majetek> majeteky = new List<Majetek>();
            string[] radky = File.ReadAllLines("majetek.csv");
            bool prvni = true;
            foreach (string s in radky) 
            {
                if (prvni) { 
                    prvni = false;
                }
                else
                {
                    string[] data = s.Split(',');
                    int id = Convert.ToInt32(data[0]);
                    string name = data[1];
                    string category = data[2];
                    string location = data[3];
                    string purchaseDate = data[4];
                    int price = Convert.ToInt32(data[5]);
                    majeteky.Add(new Majetek (id,name, category,location, purchaseDate, price));
                }
            }
            while (true)
            {
                int opt = 0;
                Console.WriteLine("vitejte v programu na inventarizace majetku (pouzivejte anglictinu)");
                Console.WriteLine("chcete (1) zobrazit vsechny polozky, (2) pridat novou polozku, (3) smazat polozku podle id");
                Console.Write("> ");
                opt = Convert.ToInt32(Console.ReadLine());

                if (opt == 1)
                {
                    foreach (Majetek majetek in majeteky)
                    {
                        Console.WriteLine(majetek);
                    }
                    Console.WriteLine("doporucuji roztahnout konzoli pro lepsi citelnost");
                }
                else if (opt == 2)
                {
                    Console.WriteLine("zadejte id");
                    int id = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine("zadejte nazev");
                    string name = Console.ReadLine();
                    Console.WriteLine("zadejte kategorii");
                    string category = Console.ReadLine();
                    Console.WriteLine("zadejte lokaci");
                    string location = Console.ReadLine();
                    Console.WriteLine("zadejte datum nakupu");
                    string purchaseDate = Console.ReadLine();
                    Console.WriteLine("zadejte cenu");
                    int price = Convert.ToInt32(Console.ReadLine());
                    majeteky.Add(new Majetek(id, name, category, location, purchaseDate, price));
                    using (StreamWriter sw = new StreamWriter("majetek.csv"))
                    {
                        sw.WriteLine("id,name,category,location,purchase_date,price");
                        for (int i = 0; i < majeteky.Count; i++)
                        {
                            sw.WriteLine($"{majeteky[i].Id},{majeteky[i].Name},{majeteky[i].Category},{majeteky[i].Location},{majeteky[i].PurchaseDate}, {majeteky[i].Price} ");
                        }
                    }
                }
                else if (opt == 3) {
                    int usrId = 0;
                    Console.WriteLine("jakou polozku by jste si pral smazat");
                    Console.WriteLine("zadejte id");
                    Console.Write("> ");
                    usrId = Convert.ToInt32(Console.ReadLine());
                    int count = 0;
                    for (int i = 0;i < majeteky.Count; i++)
                    {
                        if (majeteky[i].Id == usrId)
                        {
                            majeteky.Remove(majeteky[i]);
                            count++;
                        }
                    }
                    if (count == 0)
                    {
                        Console.WriteLine("id neexistuje");
                        break;
                    }
                        
                    using (StreamWriter sw = new StreamWriter("majetek.csv"))
                        {
                            sw.WriteLine("id,name,category,location,purchase_date,price");
                            for (int n = 0; n < majeteky.Count; n++)
                            {
                                sw.WriteLine($"{majeteky[n].Id},{majeteky[n].Name},{majeteky[n].Category},{majeteky[n].Location},{majeteky[n].PurchaseDate},{majeteky[n].Price}");
                            }
                            

                        
                    }
                }


                    int opt2 = 0;
                Console.WriteLine("pral by jste si (1) pokracovat, (2) skoncit :(");
                Console.Write("> ");
                opt2 = Convert.ToInt32(Console.ReadLine());
                if (opt2 == 2) {
                    break; 
                }

            }

            Console.WriteLine("pro ukonceni stisknete klavesu a dejte mi jednicku");
            Console.ReadKey();
        }
    }
}
