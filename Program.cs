namespace LakokCL_1
{
    internal class Program
    {
        static List<Lakok> lakoks = new List<Lakok>();
        static void Main(string[] args)
        {
            foreach (var item in File.ReadAllLines("lakok.csv").Skip(1))
            {
                lakoks.Add(new Lakok(item));
            }

            
            foreach (var item in lakoks)
            {
                if (item.TulZsufolt())
                {
                    Console.WriteLine($"{item.cim} {item.lakokSzama} fő");
                }
            }

        }
    }
}
