namespace ASCII;

class Program {
    static void Main(string[] args) {
        string[] a = File.ReadAllLines("konyv.txt");

        // 1. Feladat
        Console.WriteLine("1. Feladat");
        foreach (var s in a) Console.WriteLine(s);

        // 2. Feladat
        Console.WriteLine("\n2. Feladat");
        Console.Write("Kérem adja meg az ismétlések számát: ");
        uint b = uint.Parse(Console.ReadLine()!);

        for (uint i = 0; i < b; i++) {
        int ml = a.Max(x => x.Length);
            foreach (var s in a) Console.WriteLine($"{string.Join("", s)} |");
        }
    }
}
