namespace Acds.Core
{
	public class AcdsException : Exception
	{
		public AcdsException() { }
		public AcdsException(string message) { }

		public AcdsException(string? message, Exception? innerException) : base(message, innerException)
		{
		}

		public AcdsException(string message, string property, Type type) { }
	}
}
