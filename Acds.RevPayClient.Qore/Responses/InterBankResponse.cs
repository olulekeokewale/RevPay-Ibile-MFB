using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Acds.RevPayClient.Qore.Responses
{
	public class InterBankResponse
	{
		public string Status  { get; set; }
		public string StatusDescription { get; set; }
		public string ReferenceID { get; set; }
		public string UniqueIdentifier { get; set; }
		public bool IsSuccessFul { get; set; }
		public string ResponseMessage { get; set; }
		public string ResponseCode { get; set; }
		public string Reference { get; set; }
		public string SessionID { get; set; }
		public bool RequestStatus { get; set; }
		public string ResponseDescription { get; set; }
		public string ResponseStatus { get; set; }
		public string StatusMessage { get; set; }
	}
}
