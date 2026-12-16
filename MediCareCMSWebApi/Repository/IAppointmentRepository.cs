using MediCareCMSWebApi.Models;
using MediCareCMSWebApi.ViewModel;

namespace MediCareCMSWebApi.Repository
{
    public interface IAppointmentRepository
    {
        Task<IEnumerable<AppointmentDto>> GetAppointmentsByPatientIdAsync(int patientId);
        Task<List<AppointmentDto>> GetAppointmentsForDoctorAsync(int doctorId);
        Task<Appointment> GetAppointmentByIdAsync(int appointmentId);
        Task<int> ScheduleAppointmentAsync(Appointment appointment);
        Task<bool> UpdateAppointmentAsync(int appointmentId, AppointmentUpdateViewModel update);

        Task<bool> DeleteAppointmentAsync(int appointmentId);
        // for add appointment
        Task<int> AddAsync(AppointmentViewModel dto);
        
    }
}
