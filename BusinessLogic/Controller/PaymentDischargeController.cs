using System;
using HospitalPRAC.BusinessLogic.Repository;
using HospitalPRAC.Model;

namespace HospitalPRAC.BusinessLogic.Controller
{
    // Resulta ng pag-discharge
    public class PaymentDischargeResult
    {
        public bool Success { get; set; }
        public string Message { get; set; } = "";
        public bool AlreadyDischarged { get; set; }
    }

    public class PaymentDischargeController
    {
        // Mga value na isinasave sa database
        public const string StatusDischarged = "Discharged";
        public const string BedOpen = "Available";   // palitan kung iba ang "open" na value ng Beds.status mo

        private readonly PaymentDischargeRepository _repository = new PaymentDischargeRepository();

        // Ididischarge lang kung bayad na lahat
        public PaymentDischargeResult Discharge(BillSummary bill, DateTime when)
        {
            if (bill == null || !bill.HasAdmission || bill.AdmissionId < 0)
                return new PaymentDischargeResult { Success = false, Message = "No admission to discharge." };

            decimal remaining = Math.Round(bill.TotalBill - bill.Paid, 2);
            if (remaining > 0m)
                return new PaymentDischargeResult
                {
                    Success = false,
                    Message = "Cannot discharge: there is still a remaining balance of " +
                              BillingController.Money(remaining) + "."
                };

            try
            {
                int updated = _repository.DischargeAdmission(bill.AdmissionId, when, StatusDischarged, BedOpen);

                if (updated == 0)
                    return new PaymentDischargeResult
                    {
                        Success = true,
                        AlreadyDischarged = true,
                        Message = "This patient was already discharged."
                    };

                return new PaymentDischargeResult { Success = true, Message = "Patient discharged." };
            }
            catch (Exception ex)
            {
                return new PaymentDischargeResult { Success = false, Message = ex.Message };
            }
        }

        public bool IsDischarged(int admissionId)
        {
            if (admissionId < 0) return false;
            return _repository.IsDischarged(admissionId, StatusDischarged);
        }
    }
}