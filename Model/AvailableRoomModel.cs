namespace HospitalPRAC.Model
{
    public class AvailableRoomModel
    {
        public string RoomNumber { get; set; } = "";
        public int TotalBeds { get; set; }
        public int OccupiedBeds { get; set; }
        public int AvailableBeds { get; set; }
        public string AvailableBedNumbers { get; set; } = "";
    }
}