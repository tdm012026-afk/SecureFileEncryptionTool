using SecureFileEncryptionTool.Services;
using System.Security.Cryptography;

KeyDerivationService keyService = new KeyDerivationService(); // Create an instance of the KeyDerivationService class to handle key derivation operations.
EncryptionService encryptionService = new EncryptionService(); // Create an instance of the EncryptionService class to handle encryption operations.

string password = "MyTestPassword123!"; // Define a password string that will be used for key derivation. In a real application, this should be securely obtained from the user and not hardcoded.

byte[] salt = RandomNumberGenerator.GetBytes(16); // Generate a random 16-byte salt using the RandomNumberGenerator class.
byte[] key = keyService.DeriveKey(password, salt); // Derive a cryptographic key from the password and salt using the KeyDerivationService class.   

byte[] plaintext = System.Text.Encoding.UTF8.GetBytes("Hello, Secure World!"); // Convert the plaintext string into a byte array using UTF-8 encoding.

byte[] nonce = encryptionService.GenerateNonce(); // Generate a random nonce (number used once) using the EncryptionService class.

var result = encryptionService.Encrypt(plaintext, key, nonce); // Encrypt the plaintext using the derived key and generated nonce, returning a tuple containing the ciphertext and authentication tag.

byte[] decryptedData = encryptionService.Decrypt(
    result.Ciphertext,
    key,
    nonce,
    result.Tag
); // Decrypt the ciphertext using the same key, nonce, and authentication tag, returning the original plaintext data.

bool isMatch = plaintext.SequenceEqual(decryptedData); // Compare the original plaintext with the decrypted data to verify that they match, indicating successful encryption and decryption.

byte[] tamperedCiphertext = (byte[])result.Ciphertext.Clone(); // Create a copy of the ciphertext to simulate tampering.
tamperedCiphertext[0] ^= 1; // Modify the first byte of the copied ciphertext to simulate tampering.

try 
{
    byte[] temperedData = encryptionService.Decrypt(
        tamperedCiphertext,
        key,
        nonce,
        result.Tag // Attempt to decrypt the tampered ciphertext using the same key, nonce, and authentication tag. This should fail and throw a CryptographicException due to the tampering.

    );
}
catch (CryptographicException)
{
    Console.WriteLine($"Tampring detected : Data integrity check failed ! "); // Catch the CryptographicException thrown during decryption of the tampered ciphertext and print a message indicating that tampering was detected.
}

Console.WriteLine($"Decryption successful: {isMatch}");
Console.WriteLine($"Decrypted data : {System.Text.Encoding.UTF8.GetString(decryptedData)}"); // Convert the decrypted byte array back to a string and print it to the console.

Console.WriteLine("Encryption successful!"); // Print a message indicating that the encryption process was successful.
Console.WriteLine($"Original data {System.Text.Encoding.UTF8.GetString(plaintext)}"); // Convert the original plaintext byte array back to a string and print it to the console.
Console.WriteLine($"Encrypted data length: {result.Ciphertext.Length}"); // Print the length of the encrypted data (ciphertext) to the console.
Console.WriteLine($"Authentication tag Length: {result.Tag.Length}"); // Print the length of the authentication tag to the console.
