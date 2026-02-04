namespace Acds.RevPayClient.RevPayApis.Payers
{
	public class Payer
	{
		//        "ResponseCode": "SUCCESS",
		//"ResponseDesc": "Valid Pid",
		//"State": "xxsg",
		//"Pid": "N-7699206",
		//"Fullname": "Mr OLULEKE JEFF MARABA", 
		//"Status": "SUCCESS", 
		//"StatusMessage": "Valid Pid"

		public string ResponseCode { get; set; }
		public string ResponseDesc { get; set; }
		public string State { get; set; }
		public string Pid { get; set; }
		public string Fullname { get; set; }
		public string Status { get; set; }
		public string StatusMessage { get; set; }


	}
}