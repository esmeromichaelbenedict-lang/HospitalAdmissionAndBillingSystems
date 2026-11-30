
using System;
using System.Collections.Generic;
using HospitalPRAC.BusinessLogic.Repository;
using HospitalPRAC.Model;

namespace HospitalPRAC.BusinessLogic.Controller
{
    public class DischargeResult
    {
        public bool Success { get; set; }
        public string Message { get; set; } = "";
        public bool AlreadyDischarged { get; set; }
    }

    public class DischargeController
    {
        public const string StatusDischarged = "Discharged";
        public const string BedOpen = "Available";

        private readonly DischargeRepository _repository =
            new DischargeRepository();

        // Search discharged patients
        public List<DischargedPatientRecord> SearchDischargedPatients(
            string keyword)
        {
            return _repository.SearchDischargedPatients(keyword);
        }

        // Get patient diagnoses
        public List<PatientDiagnosisRecord> GetDiagnoses(int admissionId)
        {
            return _repository.GetDiagnoses(admissionId);
        }

        // Discharge patient
        public DischargeResult Discharge(BillSummary bill, DateTime when)
        {
            if (bill == null || !bill.HasAdmission || bill.AdmissionId < 0)
            {
                return new DischargeResult
                {
                    Success = false,
                    Message = "No admission to discharge."
                };
            }

            decimal remaining = Math.Round(bill.TotalBill - bill.Paid, 2);

            if (remaining > 0)
            {
                return new DischargeResult
                {
                    Success = false,
                    Message = "Cannot discharge. Remaining balance: " +
                        BillingController.Money(remaining)
                };
            }

            try
            {
                int updated = _repository.DischargeAdmission(
                    bill.AdmissionId,
                    when,
                    StatusDischarged,
                    BedOpen
                );

                if (updated == 0)
                {
                    return new DischargeResult
                    {
                        Success = true,
                        AlreadyDischarged = true,
                        Message = "This patient was already discharged."
                    };
                }

                return new DischargeResult
                {
                    Success = true,
                    Message = "Patient discharged successfully."
                };
            }
            catch (Exception ex)
            {
                return new DischargeResult
                {
                    Success = false,
                    Message = ex.Message
                };
            }
        }

        public bool IsDischarged(int admissionId)
        {
            if (admissionId < 0)
                return false;

            return _repository.IsDischarged(
                admissionId,
                StatusDischarged
            );
        }
    }
}
