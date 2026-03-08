using System.ComponentModel.DataAnnotations;
using System.IO.Pipes;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using Microsoft.VisualBasic;

namespace Das {
    internal class Program {
        static void Main(string[] args) {
            // 1. Feladat
            List<Veetel> vetelek = [];

            using (StreamReader sr = new("veetel.txt")) {
                while (!sr.EndOfStream) {
                    string? line1 = sr.ReadLine();
                    string? line2 = sr.ReadLine();

                    if (line1 != null && line2 != null) vetelek.Add(new Veetel(line1, line2));
                }
            }

            // 2. Feladat
            Console.WriteLine("2. Feladat");
            Console.WriteLine($"Az első üzenet rögzítője: {vetelek[0].iAmator}");
            Console.WriteLine($"Az utolsó üzenet rögzítője: {vetelek[vetelek.Count() - 1].iAmator}");

            // 3. Feladat
            Console.WriteLine("\n3. Feladat");

            var farkasok = vetelek.Where(p => p.sFeljegyes.Contains("farkas"));
            foreach (var item in farkasok) Console.WriteLine($"{item.iNap}. nap: {item.iAmator}. rádióamatőr");

            // 4. Feladat
            Console.WriteLine("\n4. Feladat");

            Dictionary<int, int> stats = new Dictionary<int, int>();
            for (int i = 1; i <= 11; i++) {
                int numOfAm = vetelek.Where(p => p.iNap == i).Count();
                stats.Add(i, numOfAm);
            }
            foreach (var item in stats) Console.WriteLine($"{item.Key}. nap: {item.Value} rádióamatőr");
            
            // 5. Feladat
            using (StreamWriter sw = new StreamWriter("adaas.txt")) {
                List<Veetel> rendezett = [.. vetelek.OrderBy(p => p.iNap).ToList()];
                char[] eredmeny = new char[90];
                
                for (int i = 0; i < rendezett.Count() - 1; i++) {
                    if (i == 0) { 
                        for (int j = 0; j < rendezett[i].sFeljegyes.Length; j++) {
                            eredmeny[j] = rendezett[i].sFeljegyes[j];
                        }
                    }

                    if (Veetel.IsTheSameDay(rendezett[i], rendezett[i + 1], rendezett)) {
                        Veetel.CheckNote(eredmeny, rendezett[i].sFeljegyes);
                    }

                    if (!Veetel.IsTheSameDay(rendezett[i], rendezett[i + 1], rendezett)) {
                        string? end = "";
                        foreach (char c in eredmeny) end += c;
                        sw.WriteLine(end);
                        
                        end = "";
                        eredmeny = new char[90];
                    }

                   // if ()
                    
                }
            }
        
            // 7. Feladat
            Console.WriteLine("\n7. Feladat");

            Console.Write("Adja meg a nap sorszámát! ");
            int? input = int.Parse(Console.ReadLine() ?? "0");

            Console.Write("Adja meg a rádióamatőr sorszámát! ");
            int? input2 = int.Parse(Console.ReadLine() ?? "0");

            int k = 0;
            while (k < vetelek.Count() && (vetelek[k].iNap != input || vetelek[k].iAmator != input2)) {
                k++;
            }

            if (k == vetelek.Count())
            {
                Console.WriteLine("Nincs ilyen feljegyzés");
            }
            else {
                Console.WriteLine(vetelek[k].EgyedSzam() == -1 ? "Nincs információ" : ("A megfigyelt egyedek száma: " +vetelek[k].EgyedSzam()));                
            }
        }
    }
}
