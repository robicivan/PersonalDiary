using System.Security.Cryptography;
using System.Text;

namespace PersonalDiary.Services
{
    public class EncryptionService
    {
        private const string CurrentVersionPrefix = "v2:";
        private const int NonceSize = 12;
        private const int TagSize = 16;

        /// Encrypts plain text with AES-GCM using the provided user-specific key.
        /// The IV parameter is retained so existing callers and legacy records stay compatible.
        public string Encrypt(string plainText, string keyBase64, string ivBase64)
        {
            if (string.IsNullOrEmpty(plainText))
                return plainText;

            _ = ivBase64;
            var key = Convert.FromBase64String(keyBase64);
            ValidateKey(key);

            var nonce = RandomNumberGenerator.GetBytes(NonceSize);
            var plainBytes = Encoding.UTF8.GetBytes(plainText);
            var cipherBytes = new byte[plainBytes.Length];
            var tag = new byte[TagSize];

            using var aes = new AesGcm(key, TagSize);
            aes.Encrypt(nonce, plainBytes, cipherBytes, tag);

            var payload = new byte[NonceSize + TagSize + cipherBytes.Length];
            Buffer.BlockCopy(nonce, 0, payload, 0, NonceSize);
            Buffer.BlockCopy(tag, 0, payload, NonceSize, TagSize);
            Buffer.BlockCopy(cipherBytes, 0, payload, NonceSize + TagSize, cipherBytes.Length);

            return CurrentVersionPrefix + Convert.ToBase64String(payload);
        }

        /// Decrypts cipher text using the provided user-specific key and IV (both base64-encoded).
        public string Decrypt(string cipherText, string keyBase64, string ivBase64)
        {
            if (string.IsNullOrEmpty(cipherText))
                return cipherText;

            var key = Convert.FromBase64String(keyBase64);
            ValidateKey(key);

            if (cipherText.StartsWith(CurrentVersionPrefix, StringComparison.Ordinal))
                return DecryptCurrent(cipherText[CurrentVersionPrefix.Length..], key);

            return DecryptLegacy(cipherText, key, ivBase64);
        }

        private static string DecryptCurrent(string payloadBase64, byte[] key)
        {
            var payload = Convert.FromBase64String(payloadBase64);
            if (payload.Length < NonceSize + TagSize)
                throw new CryptographicException("Šifrirani zapis nije valjan.");

            var nonce = payload.AsSpan(0, NonceSize);
            var tag = payload.AsSpan(NonceSize, TagSize);
            var cipherBytes = payload.AsSpan(NonceSize + TagSize);
            var plainBytes = new byte[cipherBytes.Length];

            using var aes = new AesGcm(key, TagSize);
            aes.Decrypt(nonce, cipherBytes, tag, plainBytes);
            return Encoding.UTF8.GetString(plainBytes);
        }

        private static string DecryptLegacy(string cipherText, byte[] key, string ivBase64)
        {
            var iv = Convert.FromBase64String(ivBase64);

            using Aes aes = Aes.Create();
            aes.Key = key;
            aes.IV = iv;

            ICryptoTransform decryptor = aes.CreateDecryptor(aes.Key, aes.IV);

            using MemoryStream ms = new MemoryStream(Convert.FromBase64String(cipherText));
            using CryptoStream cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read);
            using StreamReader sr = new StreamReader(cs);
            return sr.ReadToEnd();
        }

        private static void ValidateKey(byte[] key)
        {
            if (key.Length is not (16 or 24 or 32))
                throw new CryptographicException("AES ključ nije valjan.");
        }

        /// Generates a cryptographically random AES-256 key (32 bytes) as a base64 string.
        public static string GenerateKey()
        {
            var key = new byte[32];
            RandomNumberGenerator.Fill(key);
            return Convert.ToBase64String(key);
        }

        /// Generates a cryptographically random AES IV (16 bytes) as a base64 string.
        public static string GenerateIV()
        {
            var iv = new byte[16];
            RandomNumberGenerator.Fill(iv);
            return Convert.ToBase64String(iv);
        }
    }
}
