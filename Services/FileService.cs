namespace SecureFileEncryptionTool.Services;

public class FileService
{
    public string? SelectFile()
    {
        Console.WriteLine();
        Console.Write("Enter file Path: ");

        string? filePath = Console.ReadLine(); // Read the file path input from the user. The '?' indicates that the variable can be null.

        if (string.IsNullOrWhiteSpace(filePath)) // Check if the input is null, empty, or consists only of whitespace characters.
        {
            Console.WriteLine("File path cannot be empty.");
            return null;   
        }

        filePath = filePath.Trim();  // .Trim() removes any leading or trailing whitespace(empty spaces) from the input string.

        if (File.Exists(filePath))  // Check if the file exists at the specified path. If it does, return the file path; otherwise, return null.
        {
            Console.WriteLine("File found successfully");
            return filePath;
        }
        Console.WriteLine("File does not exist.");
        return null;
    }
}