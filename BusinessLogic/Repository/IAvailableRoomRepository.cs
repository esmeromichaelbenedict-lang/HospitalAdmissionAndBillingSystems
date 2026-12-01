using HospitalPRAC.Model;
using System.Collections.Generic;

namespace HospitalPRAC.BusinessLogic.Repository
{
    public interface IAvailableRoomRepository
    {
        List<AvailableRoomModel> GetAvailableRooms();
    }
}