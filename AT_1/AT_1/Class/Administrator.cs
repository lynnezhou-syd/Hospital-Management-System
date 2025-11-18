using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace AT_1.Class
{
    public class Administrator
    {
        public int id;
        public string userName;
        public string address;
        private string email;
        private int phone;


        public Administrator(int adminId, string adminUerName, string adminAddress, string adminEmail, int adminPhone)
        
        {
            id = adminId;
            userName = adminUerName;
            address = adminAddress;
            email = adminEmail;
            phone = adminPhone;


        }

        public int Id
        {
            get { return id; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("ID must be a non-negative integer.");
                }
                id = value;
            }
        }

        public string UserName
        {
            get { return userName; }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    throw new ArgumentException("Username cannot be empty.");
                }
                userName = value;
            }
        }

        public string Email
        {
            get { return email; }
            set { email = value; }
        }

        public int Phone
        {
            get { return phone; }
            set { phone = value; }
        }

        // Method to list all doctors
        public void ListAllDoctors(List<Doctor> doctors)
        {
            foreach (var doctor in doctors)
            {
                Console.WriteLine(doctor.ToString());
            }
        }

        // Method to list all patients
        public void ListAllPatients(List<Patient> patients)
        {
            foreach (var patient in patients)
            {
                Console.WriteLine(patient.ToString());
            }
        }


        // ToString method to return the administrator details in a formatted string
        public override string ToString()
        {
            return $"Administrator ID: {id}\n" +
                   $"Name: {userName}\n" +
                   $"Email: {email}\n" +
                   $"Phone: {phone}\n" +
                   $"Address: {address}";
        }
    }
}
