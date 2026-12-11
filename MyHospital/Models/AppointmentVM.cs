namespace MyHospital.Models
{
    public class AppointmentVM
    {
        public int AppointmentId { get; set; }

        public string PatientName { get; set; }

        public string DoctorName { get; set; }

        public DateTime AppointmentDate { get; set; }
    }
}
