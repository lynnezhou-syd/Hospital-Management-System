using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AT_1.Class;

namespace AT_1.Managers
{
    public class Registration
    {
        public Doctor Doctor { get; private set; }
        public Patient Patient { get; private set; }

        public Registration(Doctor doctor, Patient patient)
        {
            Doctor = doctor;
            Patient = patient;
        }

        public Registration(Patient patient, Doctor doctor)
        {
            Patient = patient;
            Doctor = doctor;
        }

        public bool RegisterDoctor(Doctor doctor, Patient patient)
        {
            // Check if the patient is already registered with this doctor
            if (doctor.Patients.Contains(patient))
            {
                Console.WriteLine("This patient is already registered with the doctor.");
                return false; // Registration failed
            }

            // Register the patient to the doctor
            doctor.Patients.Add(patient);
            patient.Registrations.Add(new Registration(doctor, patient)); // Add the registration

            Console.WriteLine($"Patient {patient.FirstName} {patient.LastName} has been successfully registered with Doctor {doctor.FirstName} {doctor.LastName}.");
            return true; // Registration successful
        }

    }
}
