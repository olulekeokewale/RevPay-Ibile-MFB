namespace Acds.RevPayClient.Qore
{
    public class QoreSetting
    {
        //Token/Authentication Key: 405a3250-6758-4f16-a1a2-021029ed8bfb
        //Institution Code: 100321

        public QoreSetting () { }

        public string AuthenticationKey { get; set; }
        public string InstitutionCode { get; set; }
        public string CrGLAccount { get; set; }
        public string DrGLAccount { get; set; }//Bank Teller GL
        public string SourceAccount { get; set; } //Bank Teller GL
        public string DestinationAccount { get; set; } // Lagos State Account
        public string CommercialBanksUrl { get; set; } // Lagos State Account
        public string InterBankNameEnqUrl { get; set; } // Lagos State Account
        public string InterBankTransferUrl { get; set; } // Lagos State Account
        public string Url { get; set; }

        //Debit Trxn Enquiry Url
        public string DebitTrxnUrl { get; set; }

        //Credit Trxn Enquiry Url
        public string CreditTrxnUrl { get; set; }

        //Transaction Status Enquiry Url
        public string TransactionStatusUrl { get; set; }
        //Reversal Url
        public string ReversalUrl { get; set; }

        //Balance Enquiry
        public string BalanceEnquiryUrl { get; set; }
        //Statement
        public string StatementEnquiryUrl { get; set; }
        public string SourceGL { get; set; }
        public string NibssCode { get; set; }
    }
}
