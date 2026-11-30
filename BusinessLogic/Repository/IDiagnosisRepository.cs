using System.Collections.Generic;
using HospitalPRAC.Model;

namespace HospitalPRAC.BusinessLogic.Repository
{
    public interface IDiagnosisRepository
    {
        List<DiagnosisPatientRecord> SearchAdmittedPatients(string keyword);
        List<DiagnosisDoctorItem> GetAttendingDoctors();
        bool Add(DiagnosisInput input);
    }
}