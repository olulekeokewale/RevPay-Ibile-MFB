using Acds.Core.Cryptography.Acds.Core.Cryptography;

namespace Acds.Core.Cryptography
{
	public interface IEnhancedEncryptionService
	{
		/// <summary>
		/// Creates a cryptographically secure salt key
		/// </summary>
		/// <param name="size">Size of the salt key in bytes</param>
		/// <returns>Base64 encoded salt key</returns>
		string CreateSaltKey(int size);
		string CreatePasswordHash(string password, string saltkey, string passwordFormat);

		/// <summary>
		/// Creates a password hash with enhanced security
		/// </summary>
		/// <param name="password">Password to hash</param>
		/// <param name="saltkey">Salt to use in hashing</param>
		/// <param name="algorithmType">Hash algorithm to use</param>
		/// <returns>Hashed password</returns>
		string CreatePasswordHash(
			string password,
			string saltkey,
			EnhancedEncryptionService.HashAlgorithmType algorithmType = EnhancedEncryptionService.HashAlgorithmType.SHA256);

		/// <summary>
		/// Validates if the input string is a valid Base64 representation
		/// </summary>
		/// <param name="input">String to validate</param>
		/// <returns>True if valid Base64, false otherwise</returns>
		bool IsValidBase64(string input);

		/// <summary>
		/// Encrypts plain text using a specified or default encryption key
		/// </summary>
		/// <param name="plainText">Text to encrypt</param>
		/// <param name="encryptionPrivateKey">Optional encryption key</param>
		/// <returns>Encrypted text as Base64</returns>
		string EncryptText(string plainText, string encryptionPrivateKey = "");

		/// <summary>
		/// Decrypts encrypted text using a specified or default decryption key
		/// </summary>
		/// <param name="cipherText">Encrypted text to decrypt</param>
		/// <param name="encryptionPrivateKey">Optional decryption key</param>
		/// <returns>Decrypted plain text</returns>
		string DecryptText(string cipherText, string encryptionPrivateKey = "");
	}
}
