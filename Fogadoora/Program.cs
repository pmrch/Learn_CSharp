namespace Fogadoora {
    struct Teach {
        public string ln,fn;
        public TimeOnly at;
        public DateTime made;
    }

    class Program {
        static void Main(string[] args) {
            List<Teach> aps = new List<Teach>();
            
            // 1. Feladat
            foreach (string l in File.ReadAllLines("fogado.txt")) {
                string[] s = l.Split(' ');

                aps.Add(new Teach {
                    ln=s[0],fn=s[1], 
                    at=TimeOnly.Parse($"{s[2]}:00"),
                    made=DateTime.ParseExact(s[3], "yyyy.MM.dd-HH:mm", null)
                });
            }

            aps.ForEach(x => {
                
            });

            // 2. Feladat
            Console.WriteLine("\n2. Feladat");
            Console.WriteLine($"Foglalások száma: {aps.Count()}");

            // 3. Feladat
            Console.WriteLine("\n3. Feladat");
            
            Console.Write("Adjon meg egy nevet: ");
            string n = Console.ReadLine()!;

            int c = aps.Where(x => x.ln == n.Split(' ')[0] && x.fn == n.Split(' ')[1]).Count();
            if (c == 0) Console.WriteLine("A megadott néven nincs időpontfoglalás.");
            else Console.Write($"{n} néven {c} időpontfoglalás van.");

            // 4. Feladat
            Console.WriteLine("\n\n4. Feladat");
            Console.Write("Adjon meg egy érvényes időpontot (pl. 17:10): ");

            string read = Console.ReadLine()!;
            TimeOnly to = TimeOnly.Parse(read);
            List<Teach> ord = aps.OrderBy(y => y.ln).ToList();
            
            using (StreamWriter sw = new StreamWriter($"{read.Replace(":", "")}.txt")) {
                ord.ForEach(x => {
                    if (x.at == to) {
                        Console.WriteLine($"{x.ln} {x.fn}"); 
                        sw.WriteLine($"{x.ln} {x.fn}");
                    }
                });
            }

            // 5. Feladat
            Console.WriteLine("\n5. Feladat");
            
            Console.Write("Tanár neve: ");
            string t = Console.ReadLine()!;

            Teach f = aps.First(x => $"{x.ln} {x.fn}" == t);

            Console.WriteLine($"Foglalt időpont: {f.at}");
            Console.WriteLine($"Foglalás ideje: {f.made.Year}.{f.made.Month}.{f.made.Day}-{f.made.Hour}:{f.made.Minute}");

            // 6. Feladat
            Console.WriteLine("\n6. Feladat");

            List<Teach> woba = aps.Where(x => $"{x.ln} {x.fn}" == "Barna Eszter").ToList();
            List<TimeOnly> times = new List<TimeOnly>();

            TimeOnly start = TimeOnly.Parse("16:00:00");
            while (start < TimeOnly.Parse("18:00")) {
                times.Add(start);
                start = start.AddMinutes(10);
            }

            foreach (var item in woba) 
                if (times.Contains(item.at)) times.Remove(item.at);

            times.ForEach(x => { Console.WriteLine(x); });

            var last = times.Where(x => x < TimeOnly.Parse("17:50:00")).Last();
            Console.WriteLine($"Barna Eszter legkorábban távozhat: {last}");
        }
    }
}