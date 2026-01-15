using System;
using ServerConfiguration;

namespace ServerConfiguration
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Server Configuration Demo ===\n");

            // 1. Základní konfigurace s povinnými parametry (vše ostatní defaultní)
            var basicConfig = ServerConfig.Create()
                .AtAddress("127.0.0.1")
                .OnPort(80)
                .Build();

            Console.WriteLine("Základní konfigurace:");
            Console.WriteLine(basicConfig);
            Console.WriteLine();

            // 2. Rozšířená konfigurace (fluentské rozhraní - čte se jako věta)
            var customConfig = ServerConfig.Create()
                .AtAddress("staging.server.com")
                .OnPort(443)
                .WithEncryption()
                .WithMaxConnections(500)
                .WithTimeout(60)
                .WithLogging()
                .Build();

            Console.WriteLine("Rozšířená konfigurace (Staging):");
            Console.WriteLine(customConfig);
            Console.WriteLine();

            // 3. Pokus o vytvoření neplatné konfigurace (vynucení povinných prvků kompilátorem)
            // ServerConfig.Create().OnPort(80); // CHYBA: Metoda OnPort není v IAddressStep dostupná.

            Console.WriteLine("Demo dokončeno.");
        }
    }
}
