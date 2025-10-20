using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace uzenetrogzito
{
    internal class Program
    {
        class hivott
        {
            public int tipus {  get; set; }
            public int sorsz {  get; set; }
            public string nev { get; set; }
            public string uzenet { get; set;}
            public string tel { get; set; }
            public DateTime datum { get; set;}

            public hivott(int tipus, int sorsz, string nev, string uzenet, string tel)
            {
                this.tipus = tipus;
                this.sorsz = sorsz;
                this.nev = nev;
                this.uzenet = uzenet;
                this.tel = tel;
                datum = DateTime.Now;
            }
        }


        static void Main(string[] args)
        {
            List<hivott> list = new List<hivott>();
            Console.Write("Telefonáló vagy hívott fél (telefonalo/hivott): ");
            string type = Console.ReadLine();
            switch (type)
            {
                case "telefonalo":
                    int val;
                    do
                    {
                        Random rnd = new Random();
                        string nev, uzenet, tel;
                        Console.Write("Válasszon egy melléket: ");
                        val = Convert.ToInt32(Console.ReadLine());
                        if(val == 0) Environment.Exit(0);
                        Console.Write("Név: ");
                        nev = Console.ReadLine();
                        tel = $"+36{rnd.Next(10, 100)}{rnd.Next(100, 1000)}{rnd.Next(1000, 10000)}";
                        Console.Write("Üzenet: ");
                        uzenet = Console.ReadLine();
                        var uj = new hivott(val, +1, nev, uzenet, tel);
                        list.Add(uj);
                        switch (val)
                        {
                            case 11:
                                StreamWriter sw = new StreamWriter("11.txt", false, Encoding.UTF8);
                                sw.WriteLine($"{uj.sorsz};{uj.nev};{uj.uzenet};{uj.tel};{uj.datum}");
                                sw.Close();
                                break;
                            case 14:
                                StreamWriter sw2 = new StreamWriter("14.txt", false, Encoding.UTF8);
                                sw2.WriteLine($"{uj.sorsz};{uj.nev};{uj.uzenet};{uj.tel};{uj.datum}");
                                sw2.Close();
                                break;
                            case 15:
                                StreamWriter sw3 = new StreamWriter("15.txt", false, Encoding.UTF8);
                                sw3.WriteLine($"{uj.sorsz};{uj.nev};{uj.uzenet};{uj.tel};{uj.datum}");
                                sw3.Close();
                                break;
                            case 16:
                                StreamWriter sw4 = new StreamWriter("16.txt", false, Encoding.UTF8);
                                sw4.WriteLine($"{uj.sorsz};{uj.nev};{uj.uzenet};{uj.tel};{uj.datum}");
                                sw4.Close();
                                break;
                            case 1:
                                foreach (var item in list)
                                {
                                    Console.WriteLine($"{item.sorsz};{item.nev};{item.uzenet};{item.tel};{item.datum}");
                                }
                                break;
                        }
                    } while (val != 0);
                    break;
                case "hivott":
                    Console.Write("Válasszon egy melléket: ");
                    val = Convert.ToInt32(Console.ReadLine());
                    string sor;
                    if (val == 0) Environment.Exit(0);
                    do
                    {
                        switch (val)
                        {
                            case 1:
                                foreach (var item in list)
                                {
                                    Console.WriteLine($"{item.sorsz};{item.nev};{item.uzenet};{item.tel};{item.datum}");
                                }
                                break;
                            case 11:
                                StreamReader sr = new StreamReader("11.txt", false);
                                while(!sr.EndOfStream)
                                {
                                    sor = sr.ReadLine();
                                    Console.WriteLine(sor);
                                }
                                File.Delete("11.txt");
                                break;
                            case 14:
                                StreamReader sr2 = new StreamReader("14.txt", false);
                                while (!sr2.EndOfStream)
                                {
                                    sor = sr2.ReadLine();
                                    Console.WriteLine(sor);
                                }
                                File.Delete("14.txt");
                                break;
                            case 15:
                                StreamReader sr3 = new StreamReader("15.txt", false);
                                while (!sr3.EndOfStream)
                                {
                                    sor = sr3.ReadLine();
                                    Console.WriteLine(sor);
                                }
                                File.Delete("15.txt");
                                break;
                            case 16:
                                StreamReader sr4 = new StreamReader("16.txt", false);
                                while (!sr4.EndOfStream)
                                {
                                    sor = sr4.ReadLine();
                                    Console.WriteLine(sor);
                                }
                                File.Delete("16.txt");
                                break;
                        }
                        break;
                    } while (val != 0);
                    break;
            }

            
            Console.ReadKey();
        }
    }
}
