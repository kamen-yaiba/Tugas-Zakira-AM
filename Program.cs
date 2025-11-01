
internal class Program
{
    private static void Main(string[] args)
    {
        // Perulangan dari 2 sampai dengan 10
        for (int i = 2; i <= 10; i++)
        {
            Console.WriteLine($"Tinggi pohon = {i}");
            CreateTree(i);
            Console.WriteLine();
        }

        void CreateTree(int height)
        {
            int leafHeight = height + 1;
            int baseWidth = 2 * leafHeight - 1;

            // Daun segitiga sama sisi
            for (int row = 0; row < leafHeight; row++)
            {
                int stars = 2 * row + 1;
                int spaces = (baseWidth - stars) / 2;
                Console.WriteLine(new string(' ', spaces) + new string('*', stars));
            }

            // Batang dari bintang tunggal di tengah
            int trunkSpace = (baseWidth - 1) / 2;
            for (int t = 0; t < height; t++)
            {
                Console.WriteLine(new string(' ', trunkSpace) + "*");
            }
        }
    }
}