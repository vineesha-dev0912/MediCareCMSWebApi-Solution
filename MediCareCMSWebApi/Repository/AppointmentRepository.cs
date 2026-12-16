using MediCareCMSWebApi.Models;
using MediCareCMSWebApi.ViewModel;
using Microsoft.EntityFrameworkCore;

namespace MediCareCMSWebApi.Repository
{
    public class AppointmentRepository : IAppointmentRepository
    {
        private readonly MediCareDbContext _context;

        public AppointmentRepository(MediCareDbContext context)
        {
            _context = context;
        }

        // Fetch all appointments by a given patient ID
        public async Task<IEnumerable<AppointmentDto>> GetAppointmentsByPatientIdAsync(int patientId)
        {
            return await _context.Appointments
                                 .Where(a => a.PatientId == patientId)
                                 .Include(a => a.Patient)
                                 .Select(a => new AppointmentDto
                                 {
                                     AppointmentId = a.AppointmentId,
                                     AppointmentDate = a.AppointmentDate,
                                     PatientName = a.Patient != null
                                         ? a.Patient.FirstName + " " + a.Patient.LastName
                                         : "Unknown",
                                     TokenNumber = a.TokenNumber,
                                     AppointmentTime = a.AppointmentTime
                                     // Add other fields if needed
                                 })
                                 .ToListAsync();
        }


        // Find appointment by primary key (assuming int, change to string if AppointmentId is string)
        public async Task<Appointment?> GetAppointmentByIdAsync(int appointmentId)
        {
            return await _context.Appointments
                .Include(a => a.Doctor)   // load doctor details
                .Include(a => a.Patient)  // load patient details
                .FirstOrDefaultAsync(a => a.AppointmentId == appointmentId);
        }


        // Schedules a new appointment (using Appointment entity)
        // The token number is picked inside a serializable transaction, so two receptionists booking
        // the same doctor at the same moment cannot get the same token.
        private const int MaxTokensPerDoctorPerDay = 30;

        public async Task<int> ScheduleAppointmentAsync(Appointment appointment)
        {
            var dayStart = appointment.AppointmentDate.Date;
            var dayEnd = dayStart.AddDays(1);

            await using var tx = await _context.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);

            var maxToken = await _context.Appointments
                .Where(a => a.DoctorId == appointment.DoctorId
                            && a.AppointmentDate >= dayStart && a.AppointmentDate < dayEnd)
                .MaxAsync(a => (int?)a.TokenNumber) ?? 0;

            if (maxToken >= MaxTokensPerDoctorPerDay)
                throw new InvalidOperationException("All tokens for the doctor are booked for this day.");

            appointment.TokenNumber = maxToken + 1;
            _context.Appointments.Add(appointment);
            await _context.SaveChangesAsync();
            await tx.CommitAsync();
            return appointment.AppointmentId;
        }

        // Update existing appointment
        public async Task<bool> UpdateAppointmentAsync(int appointmentId, AppointmentUpdateViewModel update)
        {
            var existing = await _context.Appointments.FindAsync(appointmentId);
            if (existing == null) return false;

            if (update.AppointmentDate.HasValue) existing.AppointmentDate = update.AppointmentDate.Value.Date;
            if (!string.IsNullOrWhiteSpace(update.AppointmentTime)) existing.AppointmentTime = update.AppointmentTime;
            if (update.IsConsulted.HasValue) existing.IsConsulted = update.IsConsulted.Value;

            await _context.SaveChangesAsync();
            return true;
        }

        // Delete appointment
        public async Task<bool> DeleteAppointmentAsync(int appointmentId)
        {
            var appointment = await _context.Appointments.FindAsync(appointmentId);
            if (appointment == null) return false;

            _context.Appointments.Remove(appointment);
            return await _context.SaveChangesAsync() > 0;
        }

        // Get appointment summary for a doctor
        public async Task<List<AppointmentDto>> GetAppointmentsForDoctorAsync(int doctorId)
        {
            return await _context.Appointments
                .Include(a => a.Patient) // Ensure navigation property exists.
                .Where(a => a.DoctorId == doctorId)
                .Select(a => new AppointmentDto
                {
                    AppointmentId = a.AppointmentId,
                    PatientName = a.Patient.FirstName + " " + a.Patient.LastName,
                    AppointmentNumber = a.AppointmentNumber,
                    AppointmentDate = a.AppointmentDate,
                    AppointmentTime = a.AppointmentTime,
                    TokenNumber = a.TokenNumber,
                    CreatedDate = a.CreatedDate,
                    PatientId = a.PatientId,
                    DoctorId = a.DoctorId,
                    ReceptionistId = a.ReceptionistId,
                    IsConsulted = a.IsConsulted
                })
                .ToListAsync();
        }

        //vineesha
        // Add appointment with token generation logic (from DTO)
        public async Task<int> AddAsync(AppointmentViewModel dto)
        {
            var appointment = new Appointment
            {
                AppointmentDate = DateTime.Now, // Use system time
                DoctorId = dto.DoctorId,
                PatientId = dto.PatientId,
                ReceptionistId = dto.ReceptionistId,
                AppointmentNumber = dto.AppointmentNumber ?? Guid.NewGuid().ToString(), // Generate a unique appointment number if not provided
                AppointmentTime = DateTime.Now.ToString("HH:mm:ss") // optionally store time if this property exists and is string
            };

            return await ScheduleAppointmentAsync(appointment);
        }

      
    }
}
