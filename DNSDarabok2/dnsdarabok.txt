namespace DNSDarabok2 {
    class Program {
        static void Main(string[] args) {
            char[] chars = {};
            using StreamReader sr = new StreamReader("be.txt");

            while (!sr.EndOfStream) {
                string[] splitted = sr.ReadLine()!.Trim().Split(' ');
                if (uint.TryParse(splitted[1], out _)) {
                    uint m = uint.Parse(splitted[0]);
                    uint n = uint.Parse(splitted[1]);

                    chars = new char[m];
                    Array.Fill(chars, ' ');
                    for (int j = 0; j < n; j++) {
                        string[] insertion = sr.ReadLine()!.Trim().Split(' ');
                        int index = int.Parse(insertion[0]);
                        string seq = insertion[1];


                        for (int i = 0; i < seq.Length; i++) {
                            int pos = index - 1 + i;
                            if (chars[pos] != ' ' && chars[pos] != seq[i]) {
                                Console.WriteLine("Hiba!");
                                return;
                            }

                            chars[pos] = seq[i];
                        }
                    }
                }

                Console.WriteLine(string.Join("", chars).Replace(' ', '?'));
            }
        }
    }
}
