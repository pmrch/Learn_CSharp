namespace Sebesseg;

internal class Program {
    private static int totalDistanceMeters = 0;
    private static readonly Dictionary<int, string> entries = [];

    static void Main(string[] _) {
        using StreamReader streamReader = new("ut.txt");

        bool first = false;
        while (!streamReader.EndOfStream) {
            if (!first) {
                first = true;
                totalDistanceMeters = int.Parse(streamReader.ReadLine()!.Trim());
            }

            string line = streamReader.ReadLine()!;
            string[] splittedLine = line.Split(" ");
            entries.Add(int.Parse(splittedLine[0]), splittedLine[1]);
        }

        Feladat2();
        Feladat3();
        Feladat4();
        Feladat5();
    }

    private static void Feladat2() {
        Console.WriteLine("\n2. feladat");
        foreach ((int _, string value) in entries) {
            if (value.Length >= 4 && value.Length <= 30) {
                Console.WriteLine(value);
            }
        }
    }
    private static void Feladat3() {
        Console.WriteLine("\n3. feladat");
        Console.Write("Adja meg a vizsgált szakasz hosszát kilométerben! ");

        string lengthKmString = Console.ReadLine()!;
        double lengthKm = double.Parse(lengthKmString.Replace('.', ','));
        var speedLimit = entries.MaxBy(x => x.Key <= lengthKm * 1000);

        Console.WriteLine($"Az első {lengthKmString} km-en {speedLimit.Value} km/h volt a legalacsonyabb megengedett sebesség.");
    }

    private static void Feladat4() {
        Console.WriteLine("\n4. feladat");

        long travelInTown = 0;
        int lastOne = 0;
        bool inTown = false;

        foreach (var item in entries) {
            // Entered town
            if (item.Value.Contains("Varos")) { 
                inTown = true;
                lastOne = item.Key; 
            }

            // Left town
            if (item.Value.Contains(']')) { 
                travelInTown += item.Key - lastOne;
                inTown = false; 
            }

            // Count if in town
            if (inTown) {
                travelInTown += item.Key - lastOne;
                lastOne = item.Key;
            }
        }

        string percentageString = Math.Round(100 * ((double)travelInTown / totalDistanceMeters), 2).ToString().Replace(',', '.');
        Console.WriteLine($"Az út {percentageString} százaléka vezet településen belül.");
    }

    static void Feladat5() {
        Console.WriteLine("\n5. feladat");

        Console.Write("Adja meg a település nevét! ");
        string readString = Console.ReadLine()!;

        int totalTravel = 0;
        int speedLimitCount = 0;
        int lastDistance = 0;
        bool inTown = false;

        foreach (var item in entries) {
            if (item.Value.Contains(readString)) {
                inTown = true;
                lastDistance = item.Key;
            }

            if (item.Value.Contains(']') && inTown) {
                totalTravel += item.Key - lastDistance; 
                inTown = false;
                break;
            }

            if (inTown) {
                if (int.TryParse(item.Value, out _)) { speedLimitCount ++; }
                totalTravel += item.Key - lastDistance;
                lastDistance = item.Key;
            }
        }

        Console.WriteLine($"A sebességkorlázó táblák száma: {speedLimitCount}");
        Console.WriteLine($"Az út hossza a településen belül: {totalTravel} méter.");

        Feladat6(readString);
    }

    static void Feladat6(string townName) {
        Console.WriteLine("\n6. feladat");

        Dictionary<string, int> townMarks = [];
        var townToCheck = entries.Where(x => x.Value == townName).MinBy(y => y.Key);

        (string, int)? otherTown = null;  
        (string?, int) nearestTown = ("", 0);

        try {
            var prevTown = entries.Last(x => x.Key < townToCheck.Key && x.Value.Contains("Varos"));
            var prevTownEnd = entries.First(x => x.Key > prevTown.Key && x.Value.Contains(']'));
            nearestTown = (prevTown.Value, prevTownEnd.Key);

            var nextTown = entries.First(x => x.Key > townToCheck.Key && x.Value.Contains("Varos"));
            otherTown = (nextTown.Value, nextTown.Key);        
        } catch (InvalidOperationException) {
            if (nearestTown.Item1 == "" && nearestTown.Item2 == 0) {
                var nextTown = entries.First(x => x.Key > townToCheck.Key && x.Value.Contains("Varos"));
                nearestTown = (nextTown.Value, nextTown.Key);
            }
        }

        string nearestTownName = otherTown?.Item2 - townToCheck.Key > nearestTown.Item2 - townToCheck.Key
            ? nearestTown.Item1!
            : otherTown?.Item1 
            ?? nearestTown.Item1!;

        Console.WriteLine($"A legközelebbi település: {nearestTownName}");
    }
}