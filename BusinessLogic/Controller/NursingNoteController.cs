using HospitalPRAC.BusinessLogic.Repository;
using HospitalPRAC.Model;
using System;
using System.Collections.Generic;

namespace HospitalPRAC.BusinessLogic.Controller
{
    public class NursingNoteController
    {
        private readonly NursingNoteRepository _repo = new NursingNoteRepository();

        public List<NursingNoteRecord> GetNotes(int admissionId, DateTime date)
            => _repo.GetNotes(admissionId, date);

        public List<NurseOption> GetActiveNurses()
            => _repo.GetActiveNurses();

        public OperationResult AddNote(NursingNoteInput input)
        {
            if (input == null || input.AdmissionId <= 0)
                return OperationResult.Fail("No patient selected.");

            if (input.NurseId <= 0)
                return OperationResult.Fail("Please select a nurse.");

            if (input.NoteDateTime > DateTime.Now.AddMinutes(1))
                return OperationResult.Fail("Date/Time cannot be in the future.");

            if (string.IsNullOrWhiteSpace(input.FocusProblem) &&
                string.IsNullOrWhiteSpace(input.Data) &&
                string.IsNullOrWhiteSpace(input.Action) &&
                string.IsNullOrWhiteSpace(input.Response))
                return OperationResult.Fail("Please fill in at least the Focus or D/A/R.");

            try
            {
                _repo.AddNote(input);
                return OperationResult.Ok("Nursing note added successfully.");
            }
            catch (Exception ex)
            {
                return OperationResult.Fail("Failed to add note: " + ex.Message);
            }
        }
    }
}