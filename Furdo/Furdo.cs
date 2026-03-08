/* A sor első értéke egy háromjegyű szám, ami a vendég azonosítója.
 A sor második értéke a fürdőrészleg azonosítója.
 A sor harmadik értéke 0, ha a vendég az adott
részlegre belépett; és 1, ha kilépett a részlegből.
 A sor negyedik, ötödik és hatodik értéke az adott
részlegbe való belépés vagy kilépés időpontja óra perc másodperc formában,
24 órás alakban.*/
namespace Furdo;

public class Bath {
    public uint id, partition;
    public bool entered;
    public TimeSpan time;

    public Bath(string[] one_line) {
        id = uint.Parse(one_line[0]);
        partition = uint.Parse(one_line[1]);
        entered = uint.Parse(one_line[2]) == 0;
        time = TimeSpan.Parse($"{uint.Parse(one_line[3])}:{uint.Parse(one_line[4])}:{uint.Parse(one_line[5])}");
    }

    public override string ToString() {
        string res = $"id: {id}\npartition: {partition}\nentered: {entered}\ntime: {time}\n";
        return res;
    }
}
