using BusinessLogic.Repository;
using HospitalPRAC.BusinessLogic.Repository;
using Model;
using System;
using System.Collections.Generic;

namespace BusinessLogic.Controller   // CHECK
{
    public class ServiceController
    {
        // CHECK: itugma sa DbConfig.cs
        private readonly ServiceRepository _repository =
            new ServiceRepository(DbConfig.ConnectionString);

        public List<ServicePatientModel> SearchPatients(string keyword) =>
            _repository.SearchPatients((keyword ?? "").Trim());

        public List<ServiceModel> GetServices(string category) =>
            _repository.GetServices(category);

        public void AddServices(int admissionId, List<int> serviceIds)
        {
            if (admissionId <= 0)
                throw new ArgumentException("Select a patient first.");
            if (serviceIds == null || serviceIds.Count == 0)
                throw new ArgumentException("Choose at least one service.");

            _repository.AddServices(admissionId, serviceIds);
        }
    }
}