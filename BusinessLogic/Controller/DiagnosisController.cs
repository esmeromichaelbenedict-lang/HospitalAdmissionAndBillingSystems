using System;
using System.Collections.Generic;
using System.Linq;
using HospitalPRAC.BusinessLogic.Repository;
using HospitalPRAC.Model;

namespace HospitalPRAC.BusinessLogic.Controller
{
    public class DiagnosisController
    {
        public static readonly string[] DiagnosisTypes =
        {
            "Admitting Diagnosis",   // dahilan kung bakit na-admit
            "Principal Diagnosis",   // pangunahing ginagamot habang naka-admit
            "Secondary Diagnosis",   // kasabay na kondisyon ng main diagnosis
            "Clinical Diagnosis",    // base sa sintomas at physical exam
            "Discharge Diagnosis"    // nire-record pag na-discharge
        };
        public static readonly string[] Severities = { "Mild", "Moderate", "Severe", "Critical" };

        private readonly IDiagnosisRepository _repository;

        public DiagnosisController() : this(new DiagnosisRepository()) { }

        public DiagnosisController(IDiagnosisRepository repository)
        {
            _repository = repository;
        }

        public List<DiagnosisPatientRecord> SearchAdmittedPatients(string keyword)
        {
            return _repository.SearchAdmittedPatients(keyword);
        }

        public List<DiagnosisDoctorItem> GetAttendingDoctors()
        {
            return _repository.GetAttendingDoctors();
        }

        public OperationResult Add(DiagnosisInput input)
        {
            if (input.AdmissionId <= 0)
                return Fail("Please double-click a patient first.");

            if (string.IsNullOrWhiteSpace(input.Diagnosis))
                return Fail("Diagnosis is required.");

            if (input.Diagnosis.Trim().Length > 500)
                return Fail("Diagnosis must be 500 characters or less.");

            if (!DiagnosisTypes.Contains(input.DiagnosisType))
                return Fail("Please select a diagnosis type.");

            if (input.DoctorId <= 0)
                return Fail("Please select an attending physician.");

            if (!Severities.Contains(input.Severity))
                return Fail("Please select the severity.");

            if (input.Notes.Trim().Length > 1000)
                return Fail("Diagnosis notes must be 1000 characters or less.");

            try
            {
                if (!_repository.Add(input))
                    return Fail("Patient is no longer admitted.");

                return new OperationResult { Success = true, Message = "Diagnosis added successfully." };
            }
            catch (Exception ex)
            {
                return Fail("Failed to add diagnosis: " + ex.Message);
            }
        }

        private static OperationResult Fail(string message)
        {
            return new OperationResult { Success = false, Message = message };
        }
    }
}