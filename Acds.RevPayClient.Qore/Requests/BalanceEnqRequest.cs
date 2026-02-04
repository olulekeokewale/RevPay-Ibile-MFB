namespace Acds.RevPayClient.Qore.Requests
{
	public class BalanceEnqRequest
	{
		//        authtoken 
		//accountNumber 
		//Customer's account number 
		//computewithdrawableBalance 

		public string AuthToken { get; set; }
		public string AccountNumber { get; set; }
		public bool ComputeWithdrawableBalance { get; set; }

		public BalanceEnqRequest()
		{
			AuthToken = "";
			AccountNumber = "";
			ComputeWithdrawableBalance = false;
		}

		public BalanceEnqRequest(string accountNo, string authToken, bool computeWithdrawableBal)
		{
			AuthToken = authToken;
			AccountNumber = accountNo;
			ComputeWithdrawableBalance = computeWithdrawableBal;
		}

	}
}
