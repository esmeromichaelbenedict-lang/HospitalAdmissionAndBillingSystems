using HospitalPRAC.BusinessLogic.Repository;
using HospitalPRAC.Model;
using System.Collections.Generic;

namespace HospitalPRAC.BusinessLogic.Controller
{
    public class AvailableRoomController
    {
        private readonly IAvailableRoomRepository _repository = new AvailableRoomRepository();

        public List<AvailableRoomModel> GetAvailableRooms()
        {
            return _repository.GetAvailableRooms();
        }
    }
}