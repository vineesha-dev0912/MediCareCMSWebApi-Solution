namespace MediCareCMSWebApi.ViewModel
{
    /// <summary>Only the fields a receptionist may change on an existing appointment.</summary>
    public class AppointmentUpdateViewModel
    {
        public DateTime? AppointmentDate { get; set; }
        public string? AppointmentTime { get; set; }
        public bool? IsConsulted { get; set; }
    }
}
