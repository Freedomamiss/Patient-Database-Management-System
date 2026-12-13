using System;

namespace homework_2_aballinger1
{
    public class Patient
    { 
         public int PatientId { get; set; } // Primary Key
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public int Age { get; set; }
        public string Gender { get; set; } = string.Empty;
        public DateTime AdmittanceDate { get; set; }
        public bool HadExam { get; set; }
    }
}
