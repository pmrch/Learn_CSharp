using System.ComponentModel;

namespace Menetrend 
{
    public class Menetrend
    {
        public int iVonatID, iStationID;
        public int iOra, iPerc;
        public char cIrany;

        public Menetrend(int vID, int sID, int hour, int minute, char dir)
        {
            this.iVonatID = vID;
            this.iStationID = sID;
            this.iOra = hour;
            this.iPerc = minute;
            this.cIrany = dir;
        }
    }
}