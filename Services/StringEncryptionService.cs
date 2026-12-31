using System.Security.Cryptography;
using System.Text;

namespace GranolaSyncBot.Services;


public class StringEncryptionService(IConfiguration configuration)
{
    private const int SaltSize = 16;   // 128 bits
    private const int NonceSize = 12;  // Recommended size for GCM
    private const int TagSize = 16;    // 128-bit authentication tag
    private const int KeySize = 32;    // 256-bit AES key
    private const int Iterations = 100_000;

    public string Encrypt(string plaintext)
    {
        var password = configuration["ApiEncryptionKey"];
        ArgumentNullException.ThrowIfNull(plaintext);
        ArgumentNullException.ThrowIfNull(password);

        byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
        byte[] nonce = RandomNumberGenerator.GetBytes(NonceSize);
        byte[] key = DeriveKey(password, salt);

        byte[] plaintextBytes = Encoding.UTF8.GetBytes(plaintext);
        byte[] ciphertext = new byte[plaintextBytes.Length];
        byte[] tag = new byte[TagSize];

        using (var aes = new AesGcm(key, TagSize))
        {
            aes.Encrypt(
                nonce,
                plaintextBytes,
                ciphertext,
                tag);
        }

        // Store salt, nonce, tag, and ciphertext together.
        byte[] result = new byte[
            salt.Length +
            nonce.Length +
            tag.Length +
            ciphertext.Length];

        Buffer.BlockCopy(salt, 0, result, 0, salt.Length);
        Buffer.BlockCopy(nonce, 0, result, salt.Length, nonce.Length);
        Buffer.BlockCopy(tag, 0, result, salt.Length + nonce.Length, tag.Length);
        Buffer.BlockCopy(
            ciphertext,
            0,
            result,
            salt.Length + nonce.Length + tag.Length,
            ciphertext.Length);

        return Convert.ToBase64String(result);
    }

    public string Decrypt(string encryptedText)
    {
        var password = configuration["ApiEncryptionKey"];
        ArgumentNullException.ThrowIfNull(encryptedText);
        ArgumentNullException.ThrowIfNull(password);

        byte[] data = Convert.FromBase64String(encryptedText);

        int minimumSize = SaltSize + NonceSize + TagSize;
        if (data.Length < minimumSize)
            throw new CryptographicException("Invalid encrypted data.");

        byte[] salt = data[..SaltSize];
        byte[] nonce = data[SaltSize..(SaltSize + NonceSize)];
        byte[] tag = data[
            (SaltSize + NonceSize)..(SaltSize + NonceSize + TagSize)];

        byte[] ciphertext = data[(SaltSize + NonceSize + TagSize)..];
        byte[] key = DeriveKey(password, salt);
        byte[] plaintext = new byte[ciphertext.Length];

        using (var aes = new AesGcm(key, TagSize))
        {
            aes.Decrypt(
                nonce,
                ciphertext,
                tag,
                plaintext);
        }

        return Encoding.UTF8.GetString(plaintext);
    }

    private static byte[] DeriveKey(string password, byte[] salt)
    {
        return Rfc2898DeriveBytes.Pbkdf2(
            password,
            salt,
            Iterations,
            HashAlgorithmName.SHA256,
            KeySize);
    }
}