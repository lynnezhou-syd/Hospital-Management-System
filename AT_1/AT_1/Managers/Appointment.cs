using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AT_1.Class;

namespace AT_1.Managers
{
    public class Appointment
    {
        public Doctor Doctor { get; set; }
        public Patient Patient { get; set; }
        public string Description { get; set; }

        public Appointment(Doctor doctor, Patient patient, string description)
        {
            Doctor = doctor;
            Patient = patient;
            Description = description;
        }

    }
}
