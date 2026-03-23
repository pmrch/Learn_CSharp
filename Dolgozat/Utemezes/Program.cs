using System.Security.Claims;

namespace Utemezes;

struct Camp {
    public uint start_month, start_day;
    public uint end_month, end_day;
    public string student;
    public string theme;
}

class Program {
    static void Main(string[] args) {
        List<Camp> camps = new List<Camp>();
        
        foreach (string line in File.ReadAllLines("taborok.txt")) {
            string[] s = line.Split('\t');
            camps.Add(new Camp { 
                start_month=uint.Parse(s[0]),  start_day=uint.Parse(s[1]), 
                end_month=uint.Parse(s[2]), end_day=uint.Parse(s[3]),
                student=s[4], theme=s[5] 
            });
        }

        Console.WriteLine("2. Feladat");
        Console.WriteLine($"Az adatsorok száma: {camps.Count()}");
        Console.WriteLine($"Az először rögzített tábor témája: {camps.First().theme}");
        Console.WriteLine($"Az utoljára rögzített tábor témája: {camps.Last().theme}");

        // 3. Feladat
        Console.WriteLine("\n3. Feladat");

        List<Camp> music_camps = camps.Where(x => x.theme == "zenei").ToList();

        if (music_camps.Count() == 0) {
            Console.WriteLine("Nem volt zenei tábor.");
        } else {
            music_camps.ForEach(x => {
                Console.WriteLine($"Zenei tábor kezdődik {x.start_month}. hó {x.start_day}. napján"); 
            });
        }

        // 4. Feladat
        Console.WriteLine("\n4. Feladat");
        
        Dictionary<Camp, int> camp_groups = new Dictionary<Camp, int>();
        camps.ForEach(x => {
            if (!camp_groups.Keys.Contains(x)) {
                camp_groups.Add(x, x.student.Length);
            } else camp_groups[x] += x.student.Length;
        });

        Console.WriteLine("Legnépszerűbbek: ");
        int max = camp_groups.MaxBy(y => y.Value).Value;
        foreach ((Camp key, int value) in camp_groups.Where(x => x.Value == max)) {
            Console.WriteLine($"{key.start_month} {key.start_day} {key.theme}");
        }

        Console.WriteLine("\n6. feladat");
        
        Console.Write("hó: ");
        uint month = uint.Parse(Console.ReadLine());
        
        Console.Write("nap: ");
        uint day = uint.Parse(Console.ReadLine());
    }

    // 5. Feladat
    static long sorszam(uint month, uint day) {
        if (month == 6) { return Math.Abs(day - 16); }
        

        if (month - 1 == 6) { return 30 - 16 + day; }
        return 30 - 16 + 31 + day;
    }
}
