namespace SecureFileEncryptionTool.Services;

public class MenuService
{
    public void Run()
    {
        bool isRunning = true;

        FileService fileService = new FileService();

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
                        Console.WriteLine($" Select file : {fileToEncrypt}");  // If a valid file was selected, print the selected file path to the console.
                    }
                    break;      

                case "2":
                    Console.WriteLine("Decryption selected.");

                    string? fileToDecrypt = fileService.SelectFile(); // Call the SelectFile method from the FileService class to prompt the user for a file path and return the selected file path.
                    if(fileToDecrypt != null)   // Check if the returned file path is not null (i.e., a valid file was selected).
                    {
                        Console.WriteLine($" Select file : {fileToDecrypt}");  // If a valid file was selected, print the selected file path to the console.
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