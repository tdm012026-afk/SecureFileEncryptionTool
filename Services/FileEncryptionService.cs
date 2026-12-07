namespace SecureFileEncryptionTool.Services;

using System.Security.Cryptography;

public class FileEncryptionService
{
    private readonly KeyDerivationService _keyDerivationService;
    private readonly EncryptionService _encryptionService;

    public FileEncryptionService(
        KeyDerivationService keyDerivationService,
        EncryptionService encryptionService)
    {
        _keyDerivationService = keyDerivationService;
        _encryptionService = encryptionService;
    }
    public void EncryptFile(string filePath, string password)
    {
        byte [] fileData = File.ReadAllBytes(filePath);
        byte [] salt = RandomNumberGenerator.GetBytes(16);
        byte [] key = _keyDerivationService.DeriveKey(password, salt);
        byte [] nonce = _encryptionService.GenerateNonce();
        var result = _encryptionService.Encrypt(fileData, key, nonce); // 
        string encryptedFilePath = filePath + ".encrypted";  // Create a new file path for the encrypted file by appending ".encrypted" to the original file path.
        
        byte [] encryptedFileData = new byte[            // Calculate the total size of the encrypted file data.
            salt.Length + nonce.Length + result.Tag.Length + result.Ciphertext.Length
        ];

        Buffer.BlockCopy(salt, 0, encryptedFileData, 0, salt.Length);       // Copy Salt to the beginning of the array.
        Buffer.BlockCopy(nonce, 0, encryptedFileData, salt.Length, nonce.Length);   // Copy Nonce after Salt.
        Buffer.BlockCopy(result.Tag, 0, encryptedFileData, salt.Length + nonce.Length, result.Tag.Length);   // Copy Authentication Tag after Nonce.
        Buffer.BlockCopy(result.Ciphertext, 0, encryptedFileData, salt.Length + nonce.Length + result.Tag.Length, result.Ciphertext.Length);    // Copy encrypted data after Salt, Nonce and Tag.

        File.WriteAllBytes(encryptedFilePath, encryptedFileData);   // WriteAllBytes - Save encrypted data to a new file.
                                                                    //encryptedFilePath - describe a locasjon of a new file
        Console.WriteLine("File encrypted successfully");
        Console.WriteLine($" Encrypted File : {encryptedFilePath}");

    }
    public void DecryptFile(string filePath, string password)
    {
        byte[] encryptedFileData = File.ReadAllBytes(filePath); // // Read the encrypted file as a byte array.

        byte[] salt = new byte[16];     // Extract Salt from the encrypted file data.
        Buffer.BlockCopy(encryptedFileData, 0, salt, 0, salt.Length);

        byte[] nonce = new byte[12];    //  // Extract Nonce immediately after Salt.
        Buffer.BlockCopy(encryptedFileData, salt.Length, nonce, 0, nonce.Length);

        byte[] tag = new byte[16];      // Extract Authentication Tag after Salt and Nonce.
        Buffer.BlockCopy(encryptedFileData, salt.Length + nonce.Length, tag , 0, tag.Length);

        int ciphertextOffset = salt.Length + nonce.Length + tag.Length;      // // Extract Ciphertext after Salt, Nonce and Authentication Tag.

        int ciphertextLength = encryptedFileData.Length - ciphertextOffset;

        byte[] ciphertext = new byte[ciphertextLength];
        Buffer.BlockCopy(encryptedFileData, ciphertextOffset, ciphertext, 0, ciphertextLength);

        byte[] key = _keyDerivationService.DeriveKey(password, salt);       // Derive the encryption key using the password and extracted Salt.

        byte[] decryptedData = _encryptionService.Decrypt(ciphertext, key, nonce, tag);     // Decrypt the ciphertext using the derived key, Nonce and Authentication Tag.

        string decryptedFilePath = filePath.EndsWith(".encrypted", StringComparison.OrdinalIgnoreCase)     // Create a new file path for the decrypted file.
        ? filePath[..^10]
        : filePath + ".decrypted";

        File.WriteAllBytes(decryptedFilePath, decryptedData);

        Console.WriteLine("File decrypted successfully");
        Console.WriteLine($"Decrypted file: {decryptedFilePath}");
    }

}