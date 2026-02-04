using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Acds.RevPayClient.Qore.Requests
{
	public class InterBankRequest
	{
		public string Amount { get; set; }
		public string AppzoneAccount { get; set; }
		public string Payer { get; set; }
		public string PayerAccountNumber { get; set; }
		public string ReceiverAccountNumber { get; set; }
		public string ReceiverAccountType { get; set; }
		public string ReceiverBankCode { get; set; }
		public string ReceiverPhoneNumber { get; set; }
		public string ReceiverName { get; set; }
		public string ReceiverBVN { get; set; }
		public string ReceiverKYC { get; set; }
		public string Narration { get; set; }
		public string TransactionReference { get; set; }
		public string NIPSessionID { get; set; }
		public string Token { get; set; }

        public InterBankRequest ()
        {
        }

        public InterBankRequest ( string amount, string appzoneAccount, string payer, string payerAccountNumber, string receiverAccountNumber, string receiverAccountType, string receiverBankCode, string receiverPhoneNumber, string receiverName, string receiverBVN, string receiverKYC, string narration, string transactionReference, string nipSessionID, string token )
		{
			this.Amount = amount;
            this.AppzoneAccount = appzoneAccount;
            this.Payer = payer;
            this.PayerAccountNumber = payerAccountNumber;
            this.ReceiverAccountNumber = receiverAccountNumber;
            this.ReceiverAccountType = receiverAccountType;
            this.ReceiverBankCode = receiverBankCode;
            this.ReceiverPhoneNumber = receiverPhoneNumber;
            this.ReceiverName = receiverName;
            this.ReceiverBVN = receiverBVN;
            this.ReceiverKYC = receiverKYC;
            this.Narration = narration;
            this.TransactionReference = transactionReference;
            this.NIPSessionID = nipSessionID;
            this.Token = token;

        }

        public override string ToString ()
        {
            return $"InterBankRequest: Amount={Amount}, AppzoneAccount={AppzoneAccount}, Payer={Payer}, PayerAccountNumber={PayerAccountNumber}, ReceiverAccountNumber={ReceiverAccountNumber}, ReceiverAccountType={ReceiverAccountType}, ReceiverBankCode={ReceiverBankCode}, ReceiverPhoneNumber={ReceiverPhoneNumber}, ReceiverName={ReceiverName}, ReceiverBVN={ReceiverBVN}, ReceiverKYC={ReceiverKYC}, Narration={Narration}, TransactionReference={TransactionReference}, NIPSessionID={NIPSessionID}, Token={Token}";
        }
    }
}
