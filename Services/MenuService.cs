namespace SecureFileEncryptionTool.Services;

public class MenuService
{
    public void Run()
    {
        bool isRunning = true;

        FileService fileService = new FileService();

        KeyDerivationService keyService = new KeyDerivationService();
        EncryptionService encryptionService = new EncryptionService();

        FileEncryptionService fileEncryptionService = new FileEncryptionService(
            keyService,
            encryptionService
        );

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

                    string? fileToEncrypt = fileService.SelectFile(); // Call the SelectFile method from the FileService class to prompt the user for a file path and return the selected file path.
                    if (fileToEncrypt != null)  // Check if the returned file path is not null (i.e., a valid file was selected).
                    {
                        Console.WriteLine("Enter password: "); 
                        string? password = Console.ReadLine();

                        if (!string.IsNullOrWhiteSpace(password))
                        {
                            fileEncryptionService.EncryptFile(fileToEncrypt, password);
                        }
                        else
                        {
                            Console.WriteLine("Password cannot be empty.");
                        }
                    }
                    break;


                case "2":
                    Console.WriteLine("Decrytion selected.");

                    string? fileToDecrypt = fileService.SelectFile();

                    if (fileToDecrypt != null)
                    {
                        Console.Write("Enter password: ");
                        string? password = Console.ReadLine();

                        if (!string.IsNullOrWhiteSpace(password))
                        {
                            fileEncryptionService.DecryptFile(fileToDecrypt, password);
                        }
                        else
                        {
                            Console.WriteLine("Password canot be empty.");
                        }
                    }
                    break;

                case "3":
                    isRunning = false;  // Set the isRunning flag to false to exit the loop and terminate the program.
                    Console.WriteLine("Goodbye!");
                    break;
                default:
                    Console.WriteLine("Invalid option. Try again."); 
                    break;  
            
            }
            if (isRunning)       // Check if the program is still running (i.e., the user has not chosen to exit). 
                                // If it is, prompt the user to press any key to continue before clearing the console and displaying the menu again.
            {
                Console.WriteLine();
                Console.WriteLine("Press any key to continue");
                Console.ReadKey();
            }
        }
    }
}