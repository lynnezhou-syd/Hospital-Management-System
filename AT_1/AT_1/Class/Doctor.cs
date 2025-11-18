using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AT_1.Managers;

namespace AT_1.Class
{
    public class Doctor
    {
        public static int NextId { get; set; } = 1;
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public int StreetNumber { get; set; }
        public string Street { get; set; }
        public string City { get; set; }
        public string State { get; set; }

        public List<Patient> Patients { get; private set; } = new List<Patient>();

        public List<Appointment> Appointments { get; private set; } = new List<Appointment>();

        public Doctor(int id, string firstName, string lastName, string email, string phone, int streetNumber, string street, string city, string state)
        {
            Id = id;
            FirstName = firstName;
            LastName = lastName;
            Email = email;
            Phone = phone;
            StreetNumber = streetNumber;
            Street = street;
            City = city;
            State = state;
        }

        public void ListDoctors(List<Doctor> doctors)
        {
            foreach (Doctor doctor in doctors)
            {
                Console.WriteLine(doctor.Id);
            }
        }

        // Method to list all patients associated with the doctor.
        public void ListPatients()
        {
            Console.WriteLine($"Doctor {FirstName} {LastName} - Patient List:");
            if (Patients.Count == 0)
            {
                Console.WriteLine("No patients registered.");
            }
            else
            {
                foreach (var patient in Patients)
                {
                    Console.WriteLine(patient.ToString());
                }
            }
        }

        // Method to list all appointments involving the doctor.
        public void ListAppointments()
        {
            Console.WriteLine($"Doctor {FirstName} {LastName} - Appointment List:");
            if (Appointments.Count == 0)
            {
                Console.WriteLine("No appointments found.");
            }
            else
            {
                foreach (var appointment in Appointments)
                {
                    Console.WriteLine(appointment.ToString());
                }
            }
        }
        public override string ToString()
        {
            return $"Doctor ID: {Id}\n" +
               $"Name: {FirstName} {LastName}\n" +
               $"Email: {Email}\n" +
               $"Phone: {Phone}\n" +
               $"Address: {StreetNumber} {Street}, {City}, {State}";
        }

        // Read all doctors from a .txt file
        public static List<Doctor> ReadDoctorsFromFile(string filePath)
        {
            List<Doctor> doctors = new List<Doctor>();

            try
            {
                // Read each line from the file
                string[] lines = File.ReadAllLines(filePath);
                foreach (string line in lines)
                {
                    // Split the line into fields by the delimiter (comma)
                    string[] fields = line.Split(',');

                    // Create a new Doctor object using the fields
                    Doctor doctor = new Doctor(
                        int.Parse(fields[0]),       // Id
                        fields[1],                  // FirstName
                        fields[2],                  // LastName
                        fields[3],                  // Email
                        fields[4],                  // Phone
                        int.Parse(fields[5]),       // StreetNumber
                        fields[6],                  // Street
                        fields[7],                  // City
                        fields[8]                   // State
                    );

                    // Add the doctor to the list
                    doctors.Add(doctor);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error reading file: {ex.Message}");
            }

            return doctors;
        }

        // Save a doctor list to a .txt file
        public static void WriteDoctorsToFile(string filePath, List<Doctor> doctors)
        {
            try
            {
                using (StreamWriter writer = new StreamWriter(filePath))
                {
                    foreach (Doctor doctor in doctors)
                    {
                        writer.WriteLine($"{doctor.Id},{doctor.FirstName},{doctor.LastName},{doctor.Email},{doctor.Phone},{doctor.StreetNumber},{doctor.Street},{doctor.City},{doctor.State}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error writing to file: {ex.Message}");
            }
        }

        internal static void ListDoctorDetails(int id)
        {
            throw new NotImplementedException();
        }

        internal static void ListDoctors()
        {
            throw new NotImplementedException();
        }
    }
}
