namespace Menetrend;

class Program
{
    static void Main(string[] args)
    {
        List<Menetrend> schedules = new List<Menetrend>();

        foreach (string line in File.ReadAllLines("vonat.txt"))
        {
            string[] splitted = line.Split('\t');
            schedules.Add(new Menetrend(
                int.Parse(splitted[0]), int.Parse(splitted[1]),
                int.Parse(splitted[2]), int.Parse(splitted[3]),
                splitted[4][0]
                )
            );
        }

        HashSet<int> stations = new HashSet<int>();
        HashSet<int> trains = new HashSet<int>();

        foreach (Menetrend item in schedules)
        {
            stations.Add(item.iStationID);
            trains.Add(item.iVonatID);
        }

        Console.WriteLine($"Az állomások száma: {stations.Count()}");
        Console.WriteLine($"A vonatok száma: {trains.Count()}");
    }
}
