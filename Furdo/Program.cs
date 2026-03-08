namespace Furdo;

internal class Program {
    static void Main(string[] args) {
        // 1. Feladat
        List<Bath> baths = new List<Bath>();
        foreach (string line in File.ReadAllLines("furdoadat.txt")) {
            baths.Add(new Bath(line.Split(' ')));
        }

        // 2. Feladat
        Console.WriteLine("2. Feladat");
        Bath first = baths.First(x => !x.entered && x.partition == 0);
        Bath last = baths.Last(x => !x.entered && x.partition == 0);

        Console.WriteLine($"Az első vendég: {first.time}-kor lépett ki az öltözőből.");
        Console.WriteLine($"Az utolsó vendég {last.time}-kor lépett ki az öltözőből.");

        // 3. Feladat
        Console.WriteLine("\n3. Feladat");
        SortedDictionary<uint, HashSet<uint>> num_of_enters_per_guest =
            new SortedDictionary<uint, HashSet<uint>>();

        baths.ForEach(x =>{
            if (!num_of_enters_per_guest.Keys.Contains(x.id)){
                num_of_enters_per_guest.Add(x.id, new HashSet<uint>());
                num_of_enters_per_guest[x.id].Add(x.partition);
            } else {
                num_of_enters_per_guest[x.id].Add(x.partition);
            }
        });

        var only_one = num_of_enters_per_guest.Where(x => x.Value.Count == 2);
        Console.WriteLine($"A fürdőben {only_one.Count()} vendég járt csak egy részlegen.");

        // 4. Feladat
        Console.WriteLine("\n4. Feladat");
        Dictionary<TimeSpan, uint> stayed_per_guests = new Dictionary<TimeSpan, uint>();

        foreach (uint key in num_of_enters_per_guest.Keys) {
            Bath fst = baths.First(x => x.id == key);
            Bath lst = baths.Last(x => x.id == key);

            stayed_per_guests.Add(lst.time - fst.time, key);
        }

        TimeSpan highest = stayed_per_guests.Max(x => x.Key);
        Console.WriteLine(
            $"A legtöbb időt eltöltő vendég:\n{stayed_per_guests[highest]}. vendég {highest}"
        );

        // 5. Feladat
        Console.WriteLine("\n5. Feladat");
        Dictionary<uint, HashSet<uint>> stats = new Dictionary<uint, HashSet<uint>>() {
            { 0, new HashSet<uint>() },
            { 1, new HashSet<uint>() },
            { 2, new HashSet<uint>() },
        };

        TimeSpan[] times = {
            TimeSpan.Parse("6:00"), TimeSpan.Parse("9:00"),
            TimeSpan.Parse("16:00"), TimeSpan.Parse("20:00"),
        };

        Dictionary<uint, TimeSpan> time_spent_in_sauna = new Dictionary<uint, TimeSpan>();

        baths.ForEach(bath => {
            if (bath.partition == 0 && !bath.entered) {
                if (bath.time >= times[0] && bath.time < times[1]) stats[0].Add(bath.id);
                else if (bath.time >= times[1] && bath.time < times[2]) stats[1].Add(bath.id);
                else if (bath.time >= times[2] && bath.time < times[3]) stats[2].Add(bath.id);
            }

            if (bath.partition == 2) {
                var start_sauna = baths.Where(x => x == bath);
            }
        });

        Console.WriteLine($"""
        6-9 óra között {stats[0].Count} vendég
        9-16 óra között {stats[1].Count} vendég
        16-20 óra között {stats[2].Count} vendég
        """);

        // 6. Feladat
        
    }
}
