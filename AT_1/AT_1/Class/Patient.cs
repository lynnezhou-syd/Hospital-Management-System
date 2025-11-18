using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using AT_1.Managers;

namespace AT_1.Class
{
    public class Patient
    {
        private static int idCounter = 10000;
        public static int nextId { get; set; } = 1;
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public int StreetNumber { get; set; }
        public string Street { get; set; }
        public string City { get; set; }
        public string State { get; set; }



        public List<Appointment> Appointments { get; private set; } = new List<Appointment>();
        public List<Registration> Registrations { get; private set; } = new List<Registration>();

        // Constructor to initialize a Patient object
        public Patient(int id, string firstName, string lastName, string email, string phone, int streetNumber, string street, string city, string state)
        {
            Id = id; // Auto-increment patient ID
            FirstName = firstName;
            LastName = lastName;
            Email = email;
            Phone = phone;
            StreetNumber = streetNumber;
            Street = street;
            City = city;
            State = state;
        }

        public static int GenerateUniqueID()
        {
            return ++idCounter;
        }

        // Method to add an appointment for the patient
        public void AddAppointment(Appointment appointment)
        {
            Appointments.Add(appointment);
        }

        // Method to add a doctor registration for the patient
        public void AddRegistration(Doctor doctor)
        {
            // Check if the doctor and patient are already registered
            if (!Registrations.Any(reg => reg.Doctor == doctor && reg.Patient == this))
            {
                Registration newRegistration = new(this, doctor);
                Registrations.Add(newRegistration);
                Console.WriteLine($"Added registration for patient {FirstName} {LastName} with doctor {doctor.FirstName} {doctor.LastName}");
            }
            else
            {
                Console.WriteLine($"Registration already exists for patient {FirstName} {LastName} with doctor {doctor.FirstName} {doctor.LastName}");
            }
        }


        public override string ToString()
        {
            return $"Patient ID: {Id}\n" +
               $"Name: {FirstName} {LastName}\n" +
               $"Email: {Email}\n" +
               $"Phone: {Phone}\n" +
               $"Address: {StreetNumber} {Street}, {City}, {State}";

        }

        // Static method to read patients from a .txt file
        public static List<Patient> ReadPatientsFromFile(string filePath)
        {
            List<Patient> patients = new List<Patient>();

            try
            {
                // Read all lines from the file
                string[] lines = File.ReadAllLines(filePath);

                // Parse each line into a Patient object
                foreach (var line in lines)
                {
                    string[] fields = line.Split(',');

                    // Ensure the line has the correct number of fields
                    if (fields.Length == 9)
                    {
                        Patient patient = new Patient(
                            int.Parse(fields[0]),     // Id
                            fields[1],                // FirstName
                            fields[2],                // LastName
                            fields[3],                // Email
                            fields[4],                // Phone
                            int.Parse(fields[5]),     // StreetNumber
                            fields[6],                // Street
                            fields[7],                // City
                            fields[8]                 // State
                        );

                        patients.Add(patient);
                    }
                    else
                    {
                        Console.WriteLine($"Skipping line due to incorrect format: {line}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error reading file: {ex.Message}");
            }

            return patients;
        }

        internal static void ListPatients()
        {
            throw new NotImplementedException();
        }

        internal static void ListPatientDetails(int id)
        {
            throw new NotImplementedException();
        }
    }


}

