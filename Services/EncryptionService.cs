using System.Security.Cryptography;

namespace SecureFileEncryptionTool.Services;

public class EncryptionService
{
    private const int NonceSize = 12; // Size of the nonce in bytes. 
    private const int TagSize = 16; // Size of the authentication tag in bytes. 
    private const int KeySize = 32; // Size of the key in 32 bytes

    public byte[] GenerateNonce()   // returns a array of bytes
    {
        return RandomNumberGenerator.GetBytes(NonceSize); // Generate a random nonce of 12 bytes
    }

    public (byte[] Ciphertext, byte[] Tag) Encrypt(byte[] plaintext, byte[] key, byte[] nonce)  // palintext - data before encryption.
    {
        if (plaintext == null)
        {
            throw new ArgumentNullException(nameof(plaintext)); // nameof - automaticlly gets the name of the variable.
        }

        if (key == null)
        {
            throw new ArgumentNullException(nameof(key));
        }

        if (nonce == null)
        {
            throw new ArgumentNullException(nameof(nonce));
        }

        if (key.Length != KeySize)
        {
            throw new ArgumentException("Key must be 32 bytes long");
        }

        if(nonce.Length != NonceSize)
        {
            throw new ArgumentException("Nonce must be 12 bytes long");
        }
        
        byte[] ciphertext = new byte[plaintext.Length];     // Create a byte array to hold the ciphertext, which will have the same length as the plaintext.
        using AesGcm aesGcm = new AesGcm(key, TagSize);    // Create an instance of the AesGcm class with the provided key and tag size.
        byte[] tag = new byte[TagSize];                    // Create a byte array to hold the authentication tag, which will have a length of 16 bytes.
        
        aesGcm.Encrypt(nonce, plaintext, ciphertext, tag);  // tag - in tag AES-GCm saves Authentication tag.
        return (ciphertext, tag);                           // Return the ciphertext and authentication tag as a tuple.
    
    }
    public byte[] Decrypt(byte[] ciphertext, byte[] key, byte[] nonce, byte[] tag) // Decrypts the ciphertext using the provided key, nonce, and authentication tag.
    {

        if (ciphertext == null)
        {
            throw new ArgumentNullException(nameof(ciphertext));
        }
        if (key == null)
        {
            throw new ArgumentNullException(nameof(key));
        }
        if (nonce == null)
        {
            throw new ArgumentNullException(nameof(nonce));
        }
        if (tag == null)
        {
            throw new ArgumentNullException(nameof(tag));
        }
        if (key.Length != KeySize)
        {
            throw new ArgumentException("Key must be 32 bytes long");
        }
        if (nonce.Length != NonceSize)
        {
            throw new ArgumentException("Nonce must be 12 bytes long");
        }
        if (tag.Length != TagSize)
        {
            throw new ArgumentException("Tag must be 16 bytes long ");
        }
        byte[] plaintext = new byte[ciphertext.Length]; // Create a byte array to hold the decrypted plaintext, which will have the same length as the ciphertext.

        using AesGcm aesGcm = new AesGcm(key, TagSize);   // Create an instance of the AesGcm class with the provided key and tag size.

        aesGcm.Decrypt(nonce, ciphertext, tag, plaintext);

        return plaintext; // Return the decrypted plaintext as a byte array.
    }
   
    
}