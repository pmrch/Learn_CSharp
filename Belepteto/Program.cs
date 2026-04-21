using System.ComponentModel.DataAnnotations;
using System.Runtime.InteropServices;
using System.Xml;

namespace Belepteto;

struct EntryCard {
    public string id;
    public TimeSpan entryTime;
    public uint eventId;
}

internal class Program {
    static List<EntryCard> entryCards = [];
    static uint numEaten = 0;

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
        // 1. Feladat
        foreach (string line in File.ReadAllLines("bedat.txt")) {
            string[] splittedLine = line.Split(' ');
            entryCards.Add(new EntryCard {
                id = splittedLine[0],
                entryTime = TimeSpan.Parse(splittedLine[1]),
                eventId = uint.Parse(splittedLine[2])
            });
        }
    }

    static void Feladat2() {
        // 2. Feladat
        Console.WriteLine("2. feladat");

        var firstEntry = entryCards.First();
        var lastEntry = entryCards.Last();

        Console.WriteLine($"Az első tanuló {firstEntry.entryTime.Hours:00}:{firstEntry.entryTime.Minutes:00}-kor lépett be a főkapun.");
        Console.WriteLine($"Az utolsó tanuló {lastEntry.entryTime.Hours:00}:{lastEntry.entryTime.Minutes:00}-kor lépett ki a főkapun.");
    }

    static void Feladat3() {
        // 3. Feladat
        var lateStudents = entryCards.Where(x => x.entryTime > TimeSpan.Parse("7:50") 
            && x.entryTime <= TimeSpan.Parse("8:15")
            && x.eventId == 1
           );

        using StreamWriter sw = new("kesok.txt");
        foreach (var item in lateStudents) {
            sw.WriteLine($"{item.entryTime.Hours:00}:{item.entryTime.Minutes:00} {item.id}");
        }
    }

    static void Feladat4() {
        // 4. Feladat
        Console.WriteLine("4. feladat");

        var studentsFed = entryCards.Where(x => x.eventId == 3).DistinctBy(x => x.id).Count();
        numEaten = (uint)studentsFed;
        Console.WriteLine($"A menzán aznap {studentsFed} tanuló ebédelt.");
    }

    static void Feladat5() {
        // 5. Feladat
        Console.WriteLine("5. feladat");

        var studentsGotBooks = entryCards.Where(x => x.eventId == 4).DistinctBy(x => x.id);
        Console.WriteLine($"Aznap {studentsGotBooks.Count()} tanuló kölcsönzött a könyvtárban.");

        string moreGotBooks = "Többen voltak, mint a menzán";
        string moreHasEaten = "Nem voltak többen, mint a menzán.";
        
        Console.WriteLine(studentsGotBooks.Count() < numEaten ? moreHasEaten : moreGotBooks);
    }

    static void Feladat6() {
        // 6. Feladat
        Console.WriteLine("6. feladat");

        TimeSpan breakStarted = TimeSpan.Parse("10:50");
        TimeSpan breakEnded = TimeSpan.Parse("11:00");

        var studentsOutsideAccounting = entryCards.Where(x => 
            x.eventId == 1 &&
            x.entryTime > breakStarted &&
            x.entryTime < breakEnded
        );

        var studentsLeftOnce = entryCards.Where(x =>
            studentsOutsideAccounting.Contains(x)
            && entryCards.Count(y => y.id == x.id && y.eventId == 2) != 
            entryCards.Count(y => y.id == x.id && y.eventId == 1)
        );

        foreach (var item in studentsLeftOnce) {
            Console.Write($"{item.id} ");
        }
    }

    static void Feladat7() {
        // 7. Feladat

    }
}

