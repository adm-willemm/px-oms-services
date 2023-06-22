using System.Security.Cryptography;

namespace OMS.WMS.Document.Support;

public class FileEncryption
{
    //static void EncryptFile(string filePath, byte[] salt)
    //{
    //    // Create a new Aes instance
    //    using (Aes aes = Aes.Create())
    //    {
    //        // Set the key size
    //        aes.KeySize = 256;

    //        // Generate a new key and initialization vector (IV)
    //        var kdf = new Scrypt();
    //        aes.Key = kdf.GetBytes(aes.KeySize / 8);
    //        aes.IV = kdf.GetBytes(aes.BlockSize / 8);

    //        // Create a new file stream for the encrypted file
    //        using (FileStream fsEncrypted = new FileStream(filePath + ".enc", FileMode.Create))
    //        {
    //            // Create a new crypto stream for encryption
    //            using (CryptoStream cs = new CryptoStream(fsEncrypted, aes.CreateEncryptor(), CryptoStreamMode.Write))
    //            {
    //                // Create a new file stream for the original file
    //                using (FileStream fsOriginal = new FileStream(filePath, FileMode.Open))
    //                {
    //                    // Copy the original file to the crypto stream
    //                    fsOriginal.CopyTo(cs);
    //                }
    //            }
    //        }
    //    }
    //}

    //static void DecryptFile(string filePath, byte[] salt)
    //{
    //    // Create a new Aes instance
    //    using (Aes aes = Aes.Create())
    //    {
    //        // Set the key size
    //        aes.KeySize = 256;

    //        // Generate a new key and initialization vector (IV)
    //        var kdf = new Scrypt();
    //        aes.Key = kdf.GetBytes(aes.KeySize / 8);
    //        aes.IV = kdf.GetBytes(aes.BlockSize / 8);

    //        // Create a new file stream for the encrypted file
    //        using (FileStream fsEncrypted = new FileStream(filePath + ".enc", FileMode.Open))
    //        {
    //            // Create a new crypto stream for decryption
    //            using (CryptoStream cs = new CryptoStream(fsEncrypted, aes.CreateDecryptor(), CryptoStreamMode.Read))
    //            {
    //                // Create a new file stream for the decrypted file
    //                using (FileStream fsDecrypted = new FileStream(filePath + ".dec", FileMode.Create))
    //                {
    //                    // Copy the decrypted file to the new file stream
    //                    cs.CopyTo(fsDecrypted);
    //                }
    //            }
    //        }
    //    }
    //}
}
