namespace SecureFileEncryptionTool.Services;

public class MenuService
{
    public void Run()
    {
        bool isRunning = true;

        while (isRunning)
        {
            Console.Clear();

            Console.WriteLine("==============================");
            Console.WriteLine("  SECURE FILE ENCRYPTION TOOL");
            Console.WriteLine("==============================");
            Console.WriteLine();
            Console.WriteLine("1. Encrypt File");
            Console.WriteLine("2. Decrypt File");
            Console.WriteLine("3. Exit");
            Console.WriteLine();
            Console.Write("Choose an option: ");

            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.WriteLine("Encryption selected.");
                    break;      
                case "2":
                    Console.WriteLine("Decryption selected.");
                    break;
                case "3":
                    isRunning = false;
                    Console.WriteLine("Goodbye!");
                    break;
                default:
                    Console.WriteLine("Invalid option. Try again.");
                    break;  
            
            }
            if (isRunning)
            {
                Console.WriteLine();
                Console.WriteLine("Press any key to continue");
                Console.ReadKey();
            }
        }
    }
}