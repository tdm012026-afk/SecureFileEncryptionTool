using System.Security.Cryptography;
namespace SecureFileEncryptionTool.Services;

public class KeyDerivationService
{
    private const int Iterations = 600_000; // Number of iterations for the key derivation function. A higher number increases security but also increases computation time.
    private const int KeySize = 32; // Size of the derived key in bytes. 32 bytes = 256 bits, which is a common key size for AES encryption.
    private const int SaltSize = 16; // Size of the salt in bytes. A salt is a random value added to the password before hashing to prevent rainbow table attacks.
    public byte[] DeriveKey(string password, byte[] salt)    // byte[] returns array with bytes. // byte[] salt - random salt added to method
    {
        if (salt.Length != SaltSize)    // checks if Salt has exactly 16 bytes. if not throws an exception.
        {
            throw new ArgumentException("Salt must be 16 bytes long."); // Stops method if salt is not correct.
        }

        return Rfc2898DeriveBytes.Pbkdf2(   // Use PBKDF2 derive key from the provided password and salt. 
            password,                   // users password input.
            salt,                    // Salt used during generation of the key.
            Iterations,                 // The number of iterations 600_000.
            HashAlgorithmName.SHA256,       // the function uses SHA256 as the underlying hash algorithm for the key derivation process.
            KeySize                     // desired output key size of 32 bytes (256 bits).
        );


    }
}