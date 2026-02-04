using Acds.Core.CommonHelper;
using Acds.Core.Persistence;
using Acds.RevPayClient.Domain.BusinessObjects.Bills;
using Acds.RevPayClient.Domain.Repositories.Bills;

namespace Acds.RevPayClient.Services.BillManagement
{
	public class BillMgmtService : IBillMgmtService
	{
		public readonly IBillRepository _billRepository;
		private readonly IUnitOfWork _unitOfWork;
		public BillMgmtService(IBillRepository billRepository, IUnitOfWork unitOfWork)
		{
			_billRepository = billRepository;
			_unitOfWork = unitOfWork;
		}
		public BillResponse AddBill(string payerType, string billRefNo, string payerName, string assessmentRefno, string payerID, string agencyCode, string revenueCode, string appliedDate, string currency, string billType, decimal amount, string createdBy)
		{
			var response = new BillResponse();
			//Check if Request Existtry{

			try
			{
				var exist = _billRepository.Table.Where(
													b => b.BillReferenceNo.Equals(billRefNo)
											).FirstOrDefault() != null;

				if (exist == true)
				{
					response.Status = "Failed";
					response.StatusMessage = "Bill already exist";

					return response;
				}
			 

				var bill = new Bill(payerType,payerID, payerName, billRefNo, assessmentRefno, agencyCode, revenueCode, appliedDate, currency, billType, amount, createdBy);
				try
				{
					bill.BillStatus = "Generated";
					_billRepository.Insert(bill);
					_unitOfWork.Save();
					response.StatusMessage = "Bill Generated";
					response.Status = "Success";
					response.AssessmentRefNo = assessmentRefno;
					response.BillReferenceNo = billRefNo;
					response.BillType = billType;
					response.Currency = currency;

				}
				catch (Exception ex)
				{

				}
			}
			catch (Exception ex)
			{

			}

			return response;
		}


        public BillResponse UpdateBill (Int64 billId, string billRefNo, string payerName, string assessmentRefno, string payerID, string agencyCode, string revenueCode, string appliedDate, string currency, string billType, decimal amount, string createdBy )
        {
            var response = new BillResponse();
            //Check if Request Existtry{

            try
            {
                var exist = _billRepository.Table.Where(
                                                    b => b.Id.Equals(billId)
                                            ).FirstOrDefault() != null;

                if (exist != true)
                {
                    response.Status = "Failed";
                    response.StatusMessage = "Bill does not exist"; 
                    return response;
                }


                var bill = _billRepository.Table.Where(
                                                    b => b.Id.Equals(billId)
                                            ).FirstOrDefault() ;

				bill.PayerID = payerID;
				bill.PayerName = payerName;
				bill.BillReferenceNo = billRefNo;
				bill.AssessmentRefNo = assessmentRefno;
				bill.AgencyCode = agencyCode;
				bill.RevenueCode = revenueCode;
				bill.AppliedDate = appliedDate;
				bill.Currency = currency;
				bill.BillType = billType;
				bill.BillAmount=amount;
                try
                {
                    bill.BillStatus = "Generated";
                    _billRepository.Update(bill);
                    _unitOfWork.Save();

                    response.StatusMessage = "Bill Generated";
                    response.Status = "Success";
                    response.AssessmentRefNo = assessmentRefno;
                    response.BillReferenceNo = billRefNo;
                    response.BillType = billType;
                    response.Currency = currency;

                }
                catch (Exception ex)
                {

                }
            }
            catch (Exception ex)
            {

            }

            return response;
        }

        public BillResponse GenerateBillReference(string payerID, string payerName, string agencyCode, string revenueCode, string appliedDate, string currency, string billType, decimal amount, string createdBy)
		{
			var response = new BillResponse();
			//Check if Request Existtry{

			try
			{
				var exist = _billRepository.Table.Where(
													b => b.PayerID.Equals(payerID) &&
													b.AgencyCode.Equals(agencyCode) &&
													b.RevenueCode.Equals(revenueCode) &&
													b.AppliedDate.Equals(appliedDate) &&
													b.BillAmount.Equals(amount)
											).FirstOrDefault() != null;

				if (exist == true)
				{
					response.Status = "Failed";
					response.StatusMessage = "Bill already exist";

					return response;
				}
				var assessmentRefNo = CommonHelper.GenerateRandomDigitCode(6);
				string payerType = "";
				if (payerID.StartsWith("N-")) payerType = "N";  
                if (payerID.StartsWith("J-")) payerType = "J";   
                if (payerID.StartsWith("C-")) payerType = "C"; 

                payerID = payerID.Replace("C-", "").Replace("N-", "");
				var billRefNo = payerID + assessmentRefNo + DateTime.Now.ToString("ddMMss");
                //string payerType,string payerId, string payerName, string billReferenceNo, string assessmentRefNo, string agencyCode, string revenueCode, string appliedDate, string currency, string billType, decimal amount, string createdBy
                var bill = new Bill(payerType,payerID, payerName, billRefNo, assessmentRefNo, agencyCode, revenueCode, appliedDate, currency, billType, amount, createdBy);
				try
				{
					_billRepository.Insert(bill);
					//_unitOfWork.Save();
					response.StatusMessage = "Bill Generation In-Progress";
					response.Status = "Success";
					response.AssessmentRefNo = assessmentRefNo;
					response.BillReferenceNo = billRefNo;
				}
				catch (Exception ex)
				{
					response.StatusMessage = "Error occured while Bill is being generated.";
					response.Status = "False";
				}
			}
			catch (Exception ex)
			{

			}

			return response;
		}

		public Bill? GetBillGenerated(string billRefNo)
		{
			return _billRepository.Table.Where(
								   b => b.BillReferenceNo.Equals(billRefNo)
						   )?.FirstOrDefault();
		}

		public IList<Bill>? GetBillsGenerated(string status)
		{
			return _billRepository.Table.Where(
								   b => b.BillStatus.Equals(status)
						   )?.ToList();
		}

		public IList<Bill>? GetBillsGenerated()
		{
			return (from b in _billRepository.TableNoTracking
					select new Bill()
					{
						AgencyCode = b.AgencyCode,
						AppliedDate = b.AppliedDate,
						AssessmentRefNo = b.AssessmentRefNo,
						BillReferenceNo = b.BillReferenceNo,
						BillType = b.BillType,
						CreatedBy = b.CreatedBy,
						BillAmount = b.BillAmount,
						Currency = b.Currency,
						LastModifiedBy = b.LastModifiedBy,
						PayerID = b.PayerID,
						//PayerName=b.PayerName,
						RevenueCode = b.RevenueCode,
						Created = b.Created,
						Updated = b.Updated,
						BillStatus = b.BillStatus
					}).OrderByDescending(d=>d.Created).ToList();
		}

		public BillResponse UpdateBillReferenceStatus(string billRefNo, string sysBillRefNo, string genStatus, string updatedBy)
		{
			var response = new BillResponse();
			var billExist = _billRepository.Table.Where(
									b => b.BillReferenceNo.Equals(billRefNo)
							).FirstOrDefault() != null;

			if (billExist)
			{
				var bill = _billRepository.Table.Where(
									b => b.BillReferenceNo.Equals(billRefNo)
							).FirstOrDefault();

				bill.BillReferenceNo = sysBillRefNo;
				bill.BillStatus = genStatus;
				bill.Updated = DateTime.Now;
				bill.LastModifiedBy = updatedBy;

				_billRepository.Update(bill);
				_unitOfWork.Save();
			}

			return response;
		}
	}
}
