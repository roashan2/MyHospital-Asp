using System.ComponentModel.DataAnnotations;

namespace MyHospital.Models
{
         public class Doctor
        {
            
            public int Id { get; set; }

            [Required]
            public string Name { get; set; }

            public string Specialization { get; set; }

            public string Phone { get; set; }

             public string Email { get; set; }
    }
    }

