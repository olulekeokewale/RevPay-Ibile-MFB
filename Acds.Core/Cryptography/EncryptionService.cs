namespace Acds.Core.Cryptography
{
	using System;
	using System.IO;
	using System.Security.Cryptography;
	using System.Text;
	using System.Text.RegularExpressions;



	/// <summary>
	/// Encryption service
	/// </summary>
	public partial class EncryptionService : IEncryptionService
	{
		#region Fields

		private readonly SecuritySettings _securitySettings;

		#endregion

		#region Ctor

		public EncryptionService(SecuritySettings securitySettings)
		{
			this._securitySettings = securitySettings;
		}

		#endregion

		#region Utilities

		private byte[] EncryptTextToMemory(string data, byte[] key, byte[] iv)
		{
			using (var ms = new MemoryStream())
			{
				using (var cs = new CryptoStream(ms, new TripleDESCryptoServiceProvider().CreateEncryptor(key, iv), CryptoStreamMode.Write))
				{
					var toEncrypt = Encoding.Unicode.GetBytes(data);
					cs.Write(toEncrypt, 0, toEncrypt.Length);
					cs.FlushFinalBlock();
				}

				return ms.ToArray();
			}
		}

		private string DecryptTextFromMemory(byte[] data, byte[] key, byte[] iv)
		{
			using (var ms = new MemoryStream(data))
			{
				using (var cs = new CryptoStream(ms, new TripleDESCryptoServiceProvider().CreateDecryptor(key, iv), CryptoStreamMode.Read))
				{
					using (var sr = new StreamReader(cs, Encoding.Unicode))
					{
						return sr.ReadToEnd();
					}
				}
			}
		}

		private bool IsBase64String(string input)
		{
			if (string.IsNullOrEmpty(input) || input.Length % 4 != 0)
				return false;

			string base64Pattern = @"^[A-Za-z0-9+/]*={0,2}$";
			if (!Regex.IsMatch(input, base64Pattern))
				return false;

			try
			{
				Convert.FromBase64String(input);
				return true;
			}
			catch
			{
				return false;
			}
		}

		#endregion

		#region Methods

		/// <summary>
		/// Create salt key
		/// </summary>
		/// <param name="size">Key size</param>
		/// <returns>Salt key</returns>
		public virtual string CreateSaltKey(int size)
		{
			//generate a cryptographic random number
			using (var provider = new RNGCryptoServiceProvider())
			{
				var buff = new byte[size];
				provider.GetBytes(buff);

				// Return a Base64 string representation of the random number
				return Convert.ToBase64String(buff);
			}
		}

		/// <summary>
		/// Create a password hash
		/// </summary>
		/// <param name="password">Password</param>
		/// <param name="saltkey">Salk key</param>
		/// <param name="passwordFormat">Password format (hash algorithm)</param>
		/// <returns>Password hash</returns>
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
		/// Encrypt text
		/// </summary>
		/// <param name="plainText">Text to encrypt</param>
		/// <param name="encryptionPrivateKey">Encryption private key</param>
		/// <returns>Encrypted text</returns>
		public virtual string EncryptText(string plainText, string encryptionPrivateKey = "")
		{
			if (string.IsNullOrEmpty(plainText))
				return plainText;

			if (string.IsNullOrEmpty(encryptionPrivateKey))
				encryptionPrivateKey = _securitySettings.EncryptionKey;

			using (var provider = new TripleDESCryptoServiceProvider())
			{
				provider.Key = Encoding.ASCII.GetBytes(encryptionPrivateKey.Substring(0, 16));
				provider.IV = Encoding.ASCII.GetBytes(encryptionPrivateKey.Substring(8, 8));

				var encryptedBinary = EncryptTextToMemory(plainText, provider.Key, provider.IV);
				return Convert.ToBase64String(encryptedBinary);
			}
		}

		/// <summary>
		/// Decrypt text
		/// </summary>
		/// <param name="cipherText">Text to decrypt</param>
		/// <param name="encryptionPrivateKey">Encryption private key</param>
		/// <returns>Decrypted text</returns>
		public virtual string DecryptText(string cipherText, string encryptionPrivateKey = "")
		{
			if (string.IsNullOrEmpty(cipherText))
				return cipherText;

			if (string.IsNullOrEmpty(encryptionPrivateKey))
				encryptionPrivateKey = _securitySettings.EncryptionKey.Trim();

			using (var provider = new TripleDESCryptoServiceProvider())
			{
				provider.Key = Encoding.ASCII.GetBytes(encryptionPrivateKey.Substring(0, 16));
				provider.IV = Encoding.ASCII.GetBytes(encryptionPrivateKey.Substring(8, 8));

				var buffer = Convert.FromBase64String(cipherText);
				return DecryptTextFromMemory(buffer, provider.Key, provider.IV);
			}
		}

		/// <summary>
		/// Encrypt a string using dual encryption method. Return a encrypted cipher Text
		/// </summary>
		/// <param name="cipherText">string to be encrypted</param>
		/// <param name="useHashing">use hashing? send to for extra secirity</param>
		/// <returns></returns>
		public virtual string Encrypt(string plainText, string encryptionPrivateKey = "", bool useHashing = false)
		{
			byte[] keyArray;
			byte[] toEncryptArray = UTF8Encoding.UTF8.GetBytes(plainText);
			if (string.IsNullOrEmpty(plainText))
				return plainText;

			if (string.IsNullOrEmpty(encryptionPrivateKey))
				encryptionPrivateKey = _securitySettings.EncryptionKey.Trim();

			//System.Windows.Forms.MessageBox.Show(key);
			if (useHashing)
			{
				MD5CryptoServiceProvider hashmd5 = new MD5CryptoServiceProvider();
				keyArray = hashmd5.ComputeHash(UTF8Encoding.UTF8.GetBytes(encryptionPrivateKey));
				hashmd5.Clear();
			}
			else
				keyArray = UTF8Encoding.UTF8.GetBytes(encryptionPrivateKey);



			TripleDESCryptoServiceProvider tdes = new TripleDESCryptoServiceProvider();
			tdes.Key = keyArray;
			tdes.Mode = CipherMode.ECB;
			tdes.Padding = PaddingMode.PKCS7;

			ICryptoTransform cTransform = tdes.CreateEncryptor();
			byte[] resultArray = cTransform.TransformFinalBlock(toEncryptArray, 0, toEncryptArray.Length);
			tdes.Clear();
			return Convert.ToBase64String(resultArray, 0, resultArray.Length);
		}
		/// <summary>
		/// DeCrypt a string using dual encryption method. Return a DeCrypted clear string
		/// </summary>
		/// <param name="cipherString">encrypted string</param>
		/// <param name="useHashing">Did you use hashing to encrypt this data? pass true is yes</param>
		/// <returns></returns>
		public virtual string Decrypt(string cipherString, string encryptionPrivateKey = "", bool useHashing = false)
		{
			byte[] keyArray;
			byte[] toEncryptArray = Convert.FromBase64String(cipherString);

			if (string.IsNullOrEmpty(cipherString))
				return cipherString;

			if (string.IsNullOrEmpty(encryptionPrivateKey))
				encryptionPrivateKey = _securitySettings.EncryptionKey;

			if (useHashing)
			{
				MD5CryptoServiceProvider hashmd5 = new MD5CryptoServiceProvider();
				keyArray = hashmd5.ComputeHash(UTF8Encoding.UTF8.GetBytes(encryptionPrivateKey));
				hashmd5.Clear();
			}
			else
				keyArray = UTF8Encoding.UTF8.GetBytes(encryptionPrivateKey);
			TripleDESCryptoServiceProvider tdes = new TripleDESCryptoServiceProvider();
			tdes.Key = keyArray;
			tdes.Mode = CipherMode.ECB;
			tdes.Padding = PaddingMode.PKCS7;

			ICryptoTransform cTransform = tdes.CreateDecryptor();
			byte[] resultArray = cTransform.TransformFinalBlock(toEncryptArray, 0, toEncryptArray.Length);

			tdes.Clear();
			return UTF8Encoding.UTF8.GetString(resultArray);
		}

		public string GenerateEncryptedString()
		{
			string token = Guid.NewGuid().ToString().Replace("-", "");
			var encryptedToken = this.EncryptText(token);
			while (!IsBase64String(encryptedToken))
			{
				token = Guid.NewGuid().ToString().Replace("-", "");
				encryptedToken = this.EncryptText(token);
			}
			return encryptedToken;
		}
		#endregion

	}


}

