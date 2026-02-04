namespace Acds.Core.Cryptography
{
	using Microsoft.Extensions.Logging;
	using System;
	using System.IO;
	using System.Security.Cryptography;
	using System.Text;

	namespace Acds.Core.Cryptography
	{
		/// <summary>
		/// Enhanced encryption service with improved security and flexibility
		/// </summary>
		public class EnhancedEncryptionService : IEnhancedEncryptionService
		{
			#region Enums

			/// <summary>
			/// Supported hash algorithm types
			/// </summary>
			public enum HashAlgorithmType
			{
				SHA256,
				SHA384,
				SHA512
			}

			#endregion

			#region Fields

			private readonly ILogger<EnhancedEncryptionService> _logger;
			private readonly SecuritySettings _securitySettings;
			private const int KeyDerivationIterations = 10000;
			private const int IvLength = 16;
			private const int KeyLength = 32; // AES-256 
			private const int KeySize = 32; // AES-256 key size
			private const int IvSize = 16;  // AES block size

			#endregion

			#region Constructor

			/// <summary>
			/// Initializes a new instance of the encryption service
			/// </summary>
			/// <param name="securitySettings">Security configuration settings</param>
			/// <param name="logger">Logger for security-related events</param>
			public EnhancedEncryptionService(
				SecuritySettings securitySettings,
				ILogger<EnhancedEncryptionService> logger)
			{
				_securitySettings = securitySettings
					?? throw new ArgumentNullException(nameof(securitySettings));
				_logger = logger
					?? throw new ArgumentNullException(nameof(logger));
			}

			#endregion

			#region Utility Methods

			/// <summary>
			/// Derives a cryptographically strong key from the input key
			/// </summary>
			private byte[] DeriveKey(string inputKey)
			{
				if (string.IsNullOrWhiteSpace(inputKey))
					throw new ArgumentNullException(nameof(inputKey));

				using (var deriveBytes = new Rfc2898DeriveBytes(
					Encoding.UTF8.GetBytes(inputKey),
					Encoding.UTF8.GetBytes(CreateSaltKey(16)),
					KeyDerivationIterations))
				{
					return deriveBytes.GetBytes(KeyLength);
				}
			}

			/// <summary>
			/// Derives a consistent key from the input key
			/// </summary>
			private byte[] DeriveConsistentKey(string inputKey)
			{
				if (string.IsNullOrWhiteSpace(inputKey))
					inputKey = _securitySettings.EncryptionKey;

				// Use SHA256 to create a consistent key derivation
				using (var sha256 = SHA256.Create())
				{
					byte[] keyBytes = Encoding.UTF8.GetBytes(inputKey);
					byte[] hashBytes = sha256.ComputeHash(keyBytes);

					// Ensure we have exactly 32 bytes for AES-256
					return hashBytes;
				}
			}
			/// <summary>
			/// Validates Base64 string with enhanced checks
			/// </summary>
			/// <param name="input">Base64 string to validate</param>
			/// <returns>True if valid Base64, false otherwise</returns>
			public bool IsValidBase64(string input)
			{
				if (string.IsNullOrWhiteSpace(input))
					return false;

				try
				{
					// More comprehensive Base64 validation
					Convert.FromBase64String(input);
					return true;
				}
				catch (FormatException ex)
				{
					_logger.LogWarning(ex, "Invalid Base64 string detected");
					return false;
				}
			}

			#endregion

			#region Cryptographic Methods

			/// <summary>
			/// Prepare a consistent encryption key
			/// </summary>
			private byte[] PrepareKey(string inputKey)
			{
				// Use input key or fallback to default
				string keyToUse = string.IsNullOrWhiteSpace(inputKey)
					? _securitySettings.EncryptionKey
					: inputKey;

				// Ensure key is exactly 32 bytes for AES-256
				using (var sha256 = SHA256.Create())
				{
					byte[] keyBytes = Encoding.UTF8.GetBytes(keyToUse);
					return sha256.ComputeHash(keyBytes);
				}
			}


			/// <summary>
			/// Creates a cryptographically secure salt key
			/// </summary>
			/// <param name="size">Size of the salt key in bytes</param>
			/// <returns>Base64 encoded salt key</returns>
			public virtual string CreateSaltKey(int size)
			{
				if (size <= 0)
					throw new ArgumentException("Salt key size must be positive", nameof(size));

				using (var provider = new RNGCryptoServiceProvider())
				{
					var buff = new byte[size];
					provider.GetBytes(buff);

					_logger.LogInformation($"Salt key created with size {size} bytes");
					return Convert.ToBase64String(buff);
				}
			}

			/// <summary>
			/// Creates a password hash with enhanced security
			/// </summary>
			/// <param name="password">Password to hash</param>
			/// <param name="saltkey">Salt to use in hashing</param>
			/// <param name="algorithmType">Hash algorithm to use</param>
			/// <returns>Hashed password</returns>
			public virtual string CreatePasswordHash(
				string password,
				string saltkey,
				HashAlgorithmType algorithmType = HashAlgorithmType.SHA256)
			{
				// Validate inputs
				password = password?.Trim()
					?? throw new ArgumentNullException(nameof(password));
				saltkey = saltkey?.Trim()
					?? throw new ArgumentNullException(nameof(saltkey));

				// Combine password and salt
				byte[] passwordBytes = Encoding.UTF8.GetBytes(password + saltkey);

				// Use key derivation with configurable hash algorithm
				using (var deriveBytes = new Rfc2898DeriveBytes(
					passwordBytes,
					Encoding.UTF8.GetBytes(saltkey),
					KeyDerivationIterations))
				{
					byte[] hash = algorithmType switch
					{
						HashAlgorithmType.SHA256 => deriveBytes.GetBytes(32),
						HashAlgorithmType.SHA384 => deriveBytes.GetBytes(48),
						HashAlgorithmType.SHA512 => deriveBytes.GetBytes(64),
						_ => throw new ArgumentException("Unsupported hash algorithm", nameof(algorithmType))
					};

					_logger.LogInformation($"Password hash created using {algorithmType}");
					return Convert.ToBase64String(hash);
				}
			}

			public virtual string CreatePasswordHash(string password, string saltkey, string passwordFormat)
			{
				return CreateHash(Encoding.UTF8.GetBytes(string.Concat(password, saltkey)), passwordFormat);
			}


			/// <summary>
			/// Create a data hash
			/// </summary>
			/// <param name="data">The data for calculating the hash</param>
			/// <param name="hashAlgorithm">Hash algorithm</param>
			/// <returns>Data hash</returns>
			public virtual string CreateHash(byte[] data, string hashAlgorithm)
			{
				if (string.IsNullOrEmpty(hashAlgorithm))
					throw new ArgumentNullException(nameof(hashAlgorithm));

				var algorithm = (HashAlgorithm)CryptoConfig.CreateFromName(hashAlgorithm);
				if (algorithm == null)
					throw new ArgumentException("Unrecognized hash name");

				var hashByteArray = algorithm.ComputeHash(data);
				return BitConverter.ToString(hashByteArray).Replace("-", string.Empty);
			}

			/// <summary>
			/// Encrypts text with improved key derivation and logging
			/// </summary>
			/// <param name="plainText">Text to encrypt</param>
			/// <param name="encryptionPrivateKey">Optional encryption key</param>
			/// <returns>Encrypted text as Base64</returns>
			public virtual string EncryptText(string plainText, string encryptionPrivateKey = "")
			{
				if (string.IsNullOrEmpty(plainText))
					return plainText;

				try
				{
					// Prepare key and IV
					byte[] key = PrepareKey(encryptionPrivateKey);

					using (var aes = Aes.Create())
					{
						aes.Key = key;
						aes.GenerateIV(); // Generate a random IV each time
						aes.Mode = CipherMode.CBC;
						aes.Padding = PaddingMode.PKCS7;

						// Encrypt the text
						using (var encryptor = aes.CreateEncryptor())
						using (var ms = new MemoryStream())
						{
							// Write IV first (for later decryption)
							ms.Write(aes.IV, 0, aes.IV.Length);

							using (var cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
							{
								byte[] plainTextBytes = Encoding.UTF8.GetBytes(plainText);
								cs.Write(plainTextBytes, 0, plainTextBytes.Length);
								cs.FlushFinalBlock();
							}

							// Convert entire stream to Base64
							return Convert.ToBase64String(ms.ToArray());
						}
					}
				}
				catch (Exception ex)
				{
					// Log the exception in a real-world scenario
					throw new CryptographicException("Encryption failed", ex);
				}
			}

			/// <summary>
			/// Decrypts text with improved error handling
			/// </summary>
			/// <param name="cipherText">Encrypted text to decrypt</param>
			/// <param name="encryptionPrivateKey">Optional decryption key</param>
			/// <returns>Decrypted text</returns>
			public virtual string DecryptText(string cipherText, string encryptionPrivateKey = "")
			{
				if (string.IsNullOrEmpty(cipherText))
					return cipherText;

				try
				{
					// Prepare key
					byte[] key = PrepareKey(encryptionPrivateKey);

					// Decode Base64
					byte[] fullCipher = Convert.FromBase64String(cipherText);

					// Extract IV (first 16 bytes)
					byte[] iv = new byte[IvSize];
					Array.Copy(fullCipher, 0, iv, 0, iv.Length);

					// Extract actual cipher text
					byte[] cipherBytes = new byte[fullCipher.Length - iv.Length];
					Array.Copy(fullCipher, iv.Length, cipherBytes, 0, cipherBytes.Length);

					using (var aes = Aes.Create())
					{
						aes.Key = key;
						aes.IV = iv;
						aes.Mode = CipherMode.CBC;
						aes.Padding = PaddingMode.PKCS7;

						// Decrypt
						using (var decryptor = aes.CreateDecryptor())
						using (var ms = new MemoryStream(cipherBytes))
						using (var cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read))
						using (var sr = new StreamReader(cs, Encoding.UTF8))
						{
							return sr.ReadToEnd();
						}
					}
				}
				catch (Exception ex)
				{
					// Log the exception in a real-world scenario
					throw new CryptographicException("Decryption failed", ex);
				}
			}

			/// <summary>
			/// Derives a consistent IV from the key
			/// </summary>
			private byte[] DeriveConsistentIV(byte[] key)
			{
				// Use first 16 bytes of SHA256 hash of the key as IV
				using (var sha256 = SHA256.Create())
				{
					byte[] hashBytes = sha256.ComputeHash(key);
					byte[] iv = new byte[IvSize];
					Array.Copy(hashBytes, iv, IvSize);
					return iv;
				}
			}

			// Additional methods like EncryptGuidToBase64 and DecryptBase64ToGuid 
			// would be similarly enhanced with logging, error handling, and key derivation
			#endregion
		}
	}
}
