using System.Collections.Generic;
using HospitalPRAC.Model;

namespace HospitalPRAC.BusinessLogic.Repository
{
    public interface IDischargeRepository
    {
        List<DischargedPatientRecord> SearchDischargedPatients(string keyword);
        List<PatientDiagnosisRecord> GetDiagnoses(int admissionId);
    }
}