using System.Text;

namespace Autok;

struct Car {
    public string plate;
    public uint hour, min, speed;
}

internal class Program {
    private readonly static List<Car> cars = [];
    static void Main(string[] _) {
        Feladat1();
        Feladat2();
        Feladat3();
        Feladat4();
        Feladat5();
        Feladat6();
        Feladat7();
    }

    static void Feladat1() {
        string[] lines = File.ReadAllLines("jeladas.txt");

        foreach (string line in lines) {
            string[] splitted = line.Split('\t');
            cars.Add(new Car {
                plate=splitted[0], hour=uint.Parse(splitted[1]),
                min=uint.Parse(splitted[2]), speed=uint.Parse(splitted[3]) 
            });
        }
    }

    static void Feladat2() {
        // 2. Feladat
        Console.WriteLine("2. feladat");
        Car last = cars.Last();
        Console.WriteLine($"Az utolsó jeladás időpontja {last.hour}:{last.min}, a jármű rendszáma {last.plate}");
    }

    static void Feladat3() {
        // 3. Feladat
        Console.WriteLine("3. feladat");

        Car first = cars.First();
        var times = cars.Where(x => x.plate == first.plate);

        Console.WriteLine($"Az első jármű: {first.plate}");
        Console.Write("Jeladásainak időpontjai: ");
        foreach (var item in times) {
            Console.Write($"{item.hour}:{item.min} ");
        }
    }

    static void Feladat4() {
        // 4. Feladat
        Console.WriteLine("\n4. feladat");

        Console.Write("Kérem, adja meg az órát: ");
        string? inHour = Console.ReadLine();

        Console.Write("Kérem, adja meg a percet: ");
        string? inMinute = Console.ReadLine();

        int passes = cars.Count(x => x.hour == uint.Parse(inHour!) && x.min == uint.Parse(inMinute!));
        Console.WriteLine($"A jeladások száma: {passes}");
    }

    static void Feladat5() {
        // 5. Feladat
        Console.WriteLine("5. feladat");
        Car fastest = cars.MaxBy(x => x.speed);
        var fastestCars = cars.Where(x => x.speed == fastest.speed);

        Console.WriteLine($"A legnagyobb sebesség km/h: {fastest.speed}");
        Console.Write("A járművek: ");

        foreach (var item in fastestCars) {
            Console.Write($"{item.plate} ");
        }
    }

    static void Feladat6() {
        // 6. Feladat
        Console.WriteLine("\n6. feladat");
        Console.Write("Kérem, adja meg a rendszámot: ");

        string? plate = Console.ReadLine();
        var passed = cars.Where(x => x.plate == plate).ToList();
        Car firstPass = passed.First();

        double distance = 0;
        TimeSpan initialTime = TimeSpan.FromHours(firstPass.hour + (double)firstPass.min / 60);

        for (int i = 0; i < passed.Count; i++) {
            double hours = passed[i].hour + passed[i].min / 60.0;
            TimeSpan diff = TimeSpan.FromHours(hours).Subtract(initialTime);

            if (i >= 1) {
                double curDist = passed[i - 1].speed / 60.0 * diff.TotalMinutes;
                distance += curDist;

                string distStr = Math.Round(distance, 1).ToString("F1").Replace(',', '.');
                Console.WriteLine($"{passed[i].hour}:{passed[i].min} {distStr} km");
            } else {
                double curDist = passed[i].speed / 60.0 * diff.TotalMinutes;
                Console.WriteLine($"{passed[i].hour}:{passed[i].min} {curDist} km");
            }

            initialTime = TimeSpan.FromHours(hours);
        }
    }

    static void Feladat7() {
        // 7. Feladat
        StringBuilder output = new();
        foreach (var item in cars.DistinctBy(x => x.plate)) {
            var correctCars = cars.Where(p => p.plate == item.plate);
            Car firstCheck = correctCars.MinBy(p => TimeSpan.FromHours(p.hour + p.min / 60.0));
            Car lastCheck = correctCars.MaxBy(p => TimeSpan.FromHours(p.hour + p.min / 60.0));

            output.Append($"{item.plate} {firstCheck.hour} {firstCheck.min} {lastCheck.hour} {lastCheck.min}\n");
        }

        File.WriteAllText("ido.txt", output.ToString());
    }
}