using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Javito;

struct C {
    public uint sm, sd, em, ed;
    public string s, t;
}

class Program {
    static void Main(string[] args) {
        List<C> c = new List<C>();

        // 1. Feladat
        foreach (var i in File.ReadAllLines("taborok.txt")) {
            string[] s = i.Split('\t');
            c.Add(new C { 
                sm=uint.Parse(s[0]), sd=uint.Parse(s[1]),
                em=uint.Parse(s[2]), ed=uint.Parse(s[3]),
                s=s[4], t=s[5]
            });
        }

        // 2. Feladat
        Console.WriteLine("2. Feladat");
        Console.WriteLine($"Az adatsorok száma: {c.Count()}");
        Console.WriteLine($"Az először rögzített tábor témája: {c.First().t}");
        Console.WriteLine($"Az utoljára rögzített tábor témája: {c.Last().t}");

        // 3. Feladat
        Console.WriteLine("\n3. Feladat");

        IEnumerable<C> t = c.Where(x => x.t == "zenei");
        foreach (var s in t) {
            Console.WriteLine($"Zenei tábor kezdődik: {s.sm}. hó {s.sd}. napján.");
        }

        // 4. Feladat
        Console.WriteLine("\n4. Feladat");
        Dictionary<C, int> kv = new Dictionary<C, int>();

        c.ForEach(x => {
            if (kv.Keys.Contains(x)) kv[x] += x.s.Length;
            else kv[x] = x.s.Length;
        });

        Console.WriteLine("Legnépszerűbbek:");
        
        int o = kv.Max(y => y.Value);
        foreach ((C k, _) in kv.Where(x => x.Value == o)) {
            Console.WriteLine($"{k.sm} {k.sd} {k.t}");
        }

        Console.WriteLine(sorszam(6, 16));

        // 6. Feladat
        Console.WriteLine("\n6. Feladat");


        Console.Write("hó: ");
        uint h = uint.Parse(Console.ReadLine()!);

        Console.Write("nap: ");
        uint n = uint.Parse(Console.ReadLine()!);

        List<C> r = c.Where(x => 
            sorszam(x.em, x.ed) >= sorszam(h, n) && 
            sorszam(x.sm, x.sd) <= sorszam(h, n)
        ).ToList();

        Console.WriteLine($"Ekkor éppen {r.Count()} tábor tart.");

        // 7. Feladat
        Console.WriteLine("\n7. Feladat");
        
        Console.Write("Adja meg egy tanuló betűjelét: ");
        char na = char.Parse(Console.ReadLine()!);
        
        var si = c.Where(x => x.s.Contains(na))
            .OrderBy(y => sorszam(y.sm, y.sd)).ToList();
        
        using (StreamWriter sw = new StreamWriter("egytanulo.txt")) {
            foreach (var item in si) {
                sw.WriteLine($"{item.sm}.{item.sd}-{item.em}.{item.ed}. {item.t}");
            }
        }

        bool cpia = true;
        for (int i = 0; i < si.Count() - 1; i++) {
            if (sorszam(si[i].em, si[i].ed) < sorszam(si[i+1].sm, si[i+1].sd)) {
                cpia = false;
                break;
            }
        }

        if (cpia == false) Console.WriteLine("Nem mehet el mindegyik táborba.");
    }

    // 5. Feladat
    static long sorszam(uint month, uint day) {
        if (month == 6) { return Math.Abs(day - 16) + 1; }
        if (month - 1 == 6) { return 30 - 16 + day + 1; }
        return 30 - 16 + 31 + day + 1;
    }
}
