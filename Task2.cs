using System;

namespace NullCheckExample
{
    class NullOperations
    {
        public void PerformNullChecks()
        {
            string username = null;

            string result = (username == null) ? "Username is not available" : username;
            Console.WriteLine(result);

            Console.WriteLine(username ?? "Username is not available");

            username ??= "DefaultUser";
            Console.WriteLine(username);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            NullOperations no = new NullOperations();
            no.PerformNullChecks();
        }
    }
}
