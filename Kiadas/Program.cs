using System.Runtime.ExceptionServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Konyvek;

struct Book {
    public uint year, quarterYear, sampleNum;
    public string origin, desc;
}

public class Program {
    private static List<Book> releases = new List<Book>();

    static void First() {
        string[] lines = File.ReadAllLines("kiadas.txt");

        foreach (string line in lines) {    
            string[] splitted = line.Split(';');
            releases.Add(new Book {
                year = uint.Parse(splitted[0]),
                quarterYear = uint.Parse(splitted[1]),
                origin = splitted[2],
                desc = splitted[3],
                sampleNum = uint.Parse(splitted[4])
            });
        }
    }

    static void Second() {
        Console.Write("\n2. feladat\nSzerző: ");
        string input = Console.ReadLine()!;
        int release = releases.Count(x => x.desc.Contains(input));

        if (release <= 0) {
            Console.WriteLine("Nem adtak ki");
            return;
        } 

        Console.WriteLine($"{release} könyvkiadás");
    }

    static void Third() {
        Console.WriteLine("\n3. feladat");
        uint maxRel = releases.Max(x => x.sampleNum);
        int sample = releases.Count(y => y.sampleNum == maxRel);
        Console.WriteLine($"Legnagyobb példányszám: {maxRel}, előfordult {sample} alkalommal");
    }

    static void Fourth() {
        Console.WriteLine("\n4. feladat");
        Book first = releases.First(x => x.sampleNum >= 40000 && x.origin == "kf");
        Console.WriteLine($"{first.year}/{first.quarterYear}. {first.desc}");
    }

    static void Fifth() {
        Console.WriteLine("\n5. feladat");
        Console.WriteLine("Év\tMagyar kiadás\tMagyar példányszám\tKülföldi kiadás\tKülföldi példányszám");
        var years = releases.GroupBy(x => x.year);

        StringBuilder sb = new StringBuilder("<table>\n");
        sb.Append("<tr><th>Év</th><th>Magyar kiadás</th><th>Magyar példányszám</th><th>Külföldi kiadás</th><th>Külföldi példányszám</th></tr>\n");
    
        foreach (var year in years) {
            sb.Append("<tr>");
            int hunReleases = year.Count(y => y.origin == "ma");
            int foreignReleases = year.Count(y => y.origin == "kf");
            uint yearYear = year.First().year;

            long hunSamples = year.Where(x => x.origin == "ma").Sum(y => y.sampleNum);
            long foreignSamples = year.Where(x => x.origin == "kf").Sum(y => y.sampleNum);

            Console.WriteLine($"{yearYear}\t\t{hunReleases}\t\t{hunSamples}\t\t{foreignReleases}\t\t{foreignSamples}");
            sb.Append($"<td>{yearYear}</td><td>{hunReleases}</td><td>{hunSamples}</td><td>{foreignReleases}</td><td>{foreignSamples}</td>");
            sb.Append("</tr>\n");
        }

        sb.Append("</table>");
        File.WriteAllText("tabla.html", sb.ToString());
    }

    static void Sixth() {
        Console.WriteLine("\n6. feladat");
        Dictionary<string, List<uint>> releaseSuccess = new Dictionary<string, List<uint>>();
        List<string> correctBooks = new List<string>();

        releases.ForEach(x => {
            if (!releaseSuccess.ContainsKey(x.desc)) {
                releaseSuccess.Add(x.desc, new List<uint>());
            }
                
            releaseSuccess[x.desc].Add(x.sampleNum);
        });

        
    }

    static void Main(string[] _) {
        First();
        Second();
        Third();
        Fourth();
        Fifth();
        Sixth();
    }
}