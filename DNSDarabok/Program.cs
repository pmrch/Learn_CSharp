namespace DNSDarabok;

class Program {
    static void Main(string[] args) {
        string? buffer = Console.ReadLine();
        if (buffer == null) return;

        string[] read_buffer = buffer.Trim().Split(' ');
        int len = int.Parse(read_buffer[0]);
        int num_read = int.Parse(read_buffer[1]);

        char[] dns_buffer = new char[len];
        Array.Fill(dns_buffer, ' ');

        for (int i = 0; i < num_read; i++) {
            string? measure_buf= Console.ReadLine();
            if (measure_buf == null) return;

            string[] measures = measure_buf.Trim().Split(' ');
            int index = int.Parse(measures[0]);
            string segment = measures[1];

            int prog = 0;
            for (int j = index - 1; j < (index - 1 + segment.Length); j++) {
                if (dns_buffer[j] != ' ' && dns_buffer[j] != segment[prog]) {
                    Console.WriteLine("Hiba!");
                    return;
                }

                dns_buffer[j] = segment[prog];
                prog++;
            }
        }

        for (int i = 0; i < dns_buffer.Length; i++) {
            dns_buffer[i] = dns_buffer[i] == ' ' ? '?' : dns_buffer[i];
        }

        Console.WriteLine(string.Join("", dns_buffer));
    }
}
