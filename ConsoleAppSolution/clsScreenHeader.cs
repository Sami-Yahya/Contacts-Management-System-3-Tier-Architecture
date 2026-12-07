using System;

namespace ContactsSolution
{
    internal class clsScreenHeader
    {
        public static void DrawHeader(string Message)
        {
            Console.WriteLine("=================================");
            Console.WriteLine("\n\t" + Message + "\n");
            Console.WriteLine("=================================\n");
        }

    }
}
