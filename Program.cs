namespace Generisk_Jämförelse
{
    public class Program
    {
        static void Main(string[] args)
        {
            // Test med tal
            bool result1 = AreEqual<int>(5, 5);
            Console.WriteLine(result1); // true

            // Test med text
            bool result2 = AreEqual<string>("hej", "hej");
            Console.WriteLine(result2); // true

            // Test med olika värden
            bool result3 = AreEqual<double>(3.14, 2.14);
            Console.WriteLine(result3); // false
        }

        // 🔹 Generisk metod som jämför två värden
        static bool AreEqual<T>(T a, T b)
        {
            // Använder Equals för att jämföra värdena
            return a.Equals(b);
        }
    }
}
    

