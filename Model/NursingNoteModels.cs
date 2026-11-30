using System;

namespace HospitalPRAC.Model
{
    // Isang row sa listahan ng notes
    public class NursingNoteRecord
    {
        public int NoteId { get; set; }
        public DateTime NoteDateTime { get; set; }
        public string FocusProblem { get; set; }
        public string Data { get; set; }
        public string Action { get; set; }
        public string Response { get; set; }
        public string Status { get; set; }
        public string NurseName { get; set; }
    }

    // Input galing sa Add Nursing Notes popup
    public class NursingNoteInput
    {
        public int AdmissionId { get; set; }
        public int NurseId { get; set; }
        public DateTime NoteDateTime { get; set; }
        public string FocusProblem { get; set; }
        public string Data { get; set; }
        public string Action { get; set; }
        public string Response { get; set; }
        public string Status { get; set; }
    }
}