using MediCareCMSWebApi.Models;
using MediCareCMSWebApi.ViewModels;

namespace MediCareCMSWebApi.Repository
{
    public interface IPharmacistRepository
    {
        #region AddMedicine

        Task AddMedicineAsync(MedicineInventory medicine);

        #endregion

        #region GetMedicineById

        Task<MedicineInventory?> GetMedicineByIdAsync(int id);

        #endregion

        #region GetAllPrescriptions

        Task<IEnumerable<Prescription>> GetAllPrescriptionsAsync();

        #endregion

        #region GetPrescriptionById

        Task<Prescription?> GetPrescriptionByIdAsync(int id);

        #endregion

        #region GetPatientHistory

        Task<IEnumerable<PatientHistory>> GetPatientHistoryAsync(int patientId);

        #endregion

        #region GeneratePharmacyBill

        Task GeneratePharmacyBillAsync(PharmacyBill bill);

        #endregion

        Task<PrescribedMedicine?> GetPrescribedMedicineByIdAsync(int id);

        /// <summary>Marks the medicine issued and takes 1 from stock, atomically. False if already issued or out of stock.</summary>
        Task<bool> IssueMedicineAsync(int prescribedMedicineId);

        Task<List<PharmacyBillHistoryViewModel>> GetAllPharmacyBillsAsync();

        Task UpdatePrescribedMedicineAsync(PrescribedMedicine prescribedMedicine);
        Task UpdateMedicineInventoryAsync(MedicineInventory medicine);

        Task<IEnumerable<PatientHistory>> GetAllPatientHistoriesAsync();


        Task<IEnumerable<MedicineInventory>> GetAllMedicinesAsync();

        Task<PharmacyBillViewModel?> GetBillByPrescribedMedicineIdAsync(int pmId);
        Task AddPharmacyBillAsync(PharmacyBill bill);

    }
}
