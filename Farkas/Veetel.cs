public class Veetel {
    public int iNap { get; set; }
    public int iAmator { get; set; }
    public string sFeljegyes { get; set; }

    public Veetel(string sor1, string sor2) {
        iNap = int.Parse(sor1.Split(' ')[0]);
        iAmator = int.Parse(sor1.Split(' ')[1]);
        sFeljegyes = sor2;
    }

    // 6. Feladat
    public static bool Szame(string? szo) {
        bool valasz = true;

        for (ushort i = 0; i < szo?.Length; i++) {
            if (szo[i] < '0' || szo[i] > '9') {
                valasz = false;
            }
        }

        return valasz;
    }
    
    public int EgyedSzam() {
        int db = -1;
        string[]? eszleles = sFeljegyes.Split(' ')[0].Split('/');

        if (eszleles.Length == 2 && Szame(eszleles[0]) && Szame(eszleles[1])) {
            db = int.Parse(eszleles[0]) + int.Parse(eszleles[1]);
        }

        return db;
    }

    public static void CheckNote(char[]? ca1, string? s2) {
            if (ca1 != null && s2 != null) {
                for (int i = 0; i < ca1.Length; i++) {
                    if ((ca1[i] == '#' && s2[i] != '#') || (ca1[i] == s2[i])) {
                        ca1[i] = s2[i];
                    }
                    else if (ca1[i] != s2[i] && s2[i] != '#') {
                        ca1[i] = s2[i];
                    }
                    else if (ca1[i] == '\0') {
                        ca1[i] = s2[i];
                    }
                }
            }
        }
    public static bool IsTheSameDay(Veetel? v1, Veetel? v2, List<Veetel>? l1) {
        bool value = v1?.iNap == v2?.iNap;

        if (v1?.iNap == l1?.Last().iNap) {
            if (v2 == l1?.Last()) {
                value = false;
            }
        }

        return value;
    }
}