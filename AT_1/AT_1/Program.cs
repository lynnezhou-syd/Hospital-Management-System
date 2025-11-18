using System.Numerics;
using System.IO;
using System.Text;
using AT_1.Class;

namespace AT_1
{
    class Program
    {
        static void Main(string[] args)
        {
            Login();
        }
            



        static void Login()
        {
            Console.Clear();
            Console.WriteLine("DOTNET Hospital Management System");
            Console.WriteLine("-------------------------------");
            Console.WriteLine("Login");


            Console.WriteLine("Welcome to the Hospital Management System");
            Console.WriteLine("ID:");
            string userId = Console.ReadLine();

            Console.WriteLine("Password:");
            string password = ReadPassword();

            if (ValidateCredentials(userId, password))
            {
                Console.WriteLine(("\nValid Credentials");
            }
            else
            {
                Console.WriteLine("\n Invalid Credentials. Please try again.");
                Login();
            }

            static string ReadPassword()
            {
                string password = string.Empty;
                ConsoleKey key;
                do
                {
                    var keyInfo = Console.ReadKey(intercept: true);
                    key = keyInfo.Key;

                    if (key == ConsoleKey.Backspace && password.Length > 0)
                    {
                        // Remove the last character from password
                        password = password.Substring(0, password.Length - 1);
                        Console.Write("\b \b");  // Erase the last '*' from the console
                    }
                    else if (!char.IsControl(keyInfo.KeyChar))
                    {
                        password += keyInfo.KeyChar;
                        Console.Write("*");  // Replace typed character with '*'
                    }
                } while (key != ConsoleKey.Enter);

                return password;
            }

            static bool ValidateCredentials(string userId, string password)
            {
                // This is a placeholder for actual credential validation
                // You should load and validate from a .txt file containing valid IDs and passwords
                string filePath = "credentials.txt";  // Replace with your actual file
                if (File.Exists(filePath))
                {
                    var lines = File.ReadAllLines(filePath);
                    foreach (var line in lines)
                    {
                        var parts = line.Split(',');
                        if (parts.Length == 2 && parts[0] == userId && parts[1] == password)
                        {
                            return true;
                        }
                    }
                }
                return false;
            }


        }

     

        // admin menu
        public static void RunAdministratorMenu( Administrator admin)
        {
            bool running = true;

            while (running)
            {
                Console.Clear();
                Console.WriteLine("Welcome to DOTNET Hospital Management System userName");
                Console.WriteLine();
                Console.WriteLine("1. List all doctors");
                Console.WriteLine("2. Check doctor details");
                Console.WriteLine("3. List all patients");
                Console.WriteLine("4. Check patient details");
                Console.WriteLine("5. Add doctor");
                Console.WriteLine("6. Add patient");
                Console.WriteLine("7. Logout");
                Console.WriteLine("8. Exit");


                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        // List all doctors
                        Console.WriteLine("All doctors registered in the system:");
                        Doctor.ListDoctors();
                        Console.WriteLine("\nPress Enter to return to the menu.");
                        Console.ReadLine();  // Pause for user to return
                        break;

                    case "2":
                        // Check doctor details by ID
                        Console.Write("Enter the ID of the doctor: ");
                        if (int.TryParse(Console.ReadLine(), out int doctorId))
                        {
                            if (Doctor.ListDoctorDetails(doctorId))  // Assume this method returns true/false
                            {
                                Console.WriteLine("Doctor details shown above.");
                            }
                            else
                            {
                                Console.WriteLine("No doctor found with that ID.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Invalid input. Please enter a valid numeric ID.");
                        }
                        Console.WriteLine("Press Enter to return to the menu.");
                        Console.ReadLine();
                        break;

                    case "3":
                        // List all patients
                        Console.WriteLine("List of all patients:");
                        Patient.ListPatients();
                        Console.WriteLine("\nPress Enter to return to the menu.");
                        Console.ReadLine();
                        break;

                    case "4":
                        Console.Write("Enter the ID of the patient: ");
                        if (int.TryParse(Console.ReadLine(), out int patientId))
                        {
                            if (Patient.ListPatientDetails(patientId))
                            {
                                Console.WriteLine("Patient details shown above.");
                            }
                            else
                            {
                                Console.WriteLine("No patient found with that ID.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Invalid input. Please enter a valid numeric ID.");
                        }
                        Console.WriteLine("Press Enter to return to the menu.");
                        Console.ReadLine();
                        break;

                    case "5":
                        Console.WriteLine("Enter the details of the new doctor:");
                        Console.Write("First Name: ");
                        string firstName = Console.ReadLine();
                        Console.Write("Last Name: ");
                        string lastName = Console.ReadLine();
                        Console.Write("Email: ");
                        string email = Console.ReadLine();
                        Console.Write("Phone: ");
                        string phone = Console.ReadLine();
                        Console.Write("Street Number: ");
                        if (int.TryParse(Console.ReadLine(), out int streetNumber))
                        {
                            Console.Write("Street Name: ");
                            string streetName = Console.ReadLine();
                            Console.Write("City: ");
                            string city = Console.ReadLine();
                            Console.Write("State: ");
                            string state = Console.ReadLine();

                            // Create a new Doctor object with the entered details
                            int doctorID = Doctor.GenerateUniqueID();
                            Doctor newDoctor = new Doctor(doctorID, firstName, lastName, email, phone, streetNumber, streetName, city, state);

                            // Add the new doctor to the DoctorManagement class
                            Doctor.AddDoctor(newDoctor);

                            Console.WriteLine("Doctor added successfully!");
                            Console.ReadKey();

                        }
                        else
                        {
                            Console.WriteLine("Invalid input. Please enter a valid street number.");
                        }
                        break;

                    case "6":
                        Console.WriteLine("Registering a new patient with the DOTNET Hospital Management System");

                        // Gathering the required patient details
                        Console.Write("First Name: ");
                        string firstName = Console.ReadLine();

                        Console.Write("Last Name: ");
                        string lastName = Console.ReadLine();

                        Console.Write("Email: ");
                        string patientEmail = Console.ReadLine();

                        Console.Write("Phone: ");
                        string patientPhone = Console.ReadLine();

                        Console.Write("Street Number: ");
                        if (int.TryParse(Console.ReadLine(), out streetNumber))
                        {
                            Console.Write("Street Name: ");
                            string streetName = Console.ReadLine();

                            Console.Write("City: ");
                            string city = Console.ReadLine();

                            Console.Write("State: ");
                            string state = Console.ReadLine();

                            // Generate a unique ID for the patient
                            int patientID = Patient.GenerateUniqueID();
                            Patient newPatient = new Patient(patientID, $"{firstName} {lastName}", $"{streetNumber} {streetName}", patientEmail, patientPhone);

                            // Add the new patient to the system
                            Patient.AddPatient(newPatient);

                            // Display confirmation
                            Console.WriteLine();
                            Console.WriteLine($"Patient {firstName} {lastName} added to the system!");
                        }
                        else
                        {
                            Console.WriteLine("Invalid input. Please enter a valid street number.");
                        }

                        // Wait for user input to return to menu
                        Console.WriteLine("\nPress Enter to return to the menu.");
                        Console.ReadLine();
                        break;

                    case "7":
                        // Logout: Returns to the login menu
                        Console.Clear();
                        Console.WriteLine("Logging out...");
                        Console.WriteLine("Returning to the login menu...");
                        running = false; // This will exit the admin menu loop and return to the login menu
                        break;

                    case "8":
                        // Exit: Exits the application
                        Console.Clear();
                        Console.WriteLine("Exiting the system...");
                        Environment.Exit(0); // Exit the application
                        break;


                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }
            }
        }

        public static void RunDoctorMenu()
        {
            bool running = true;

            while (running)
            {
                Console.WriteLine("\nDoctor Menu");
                Console.WriteLine("1. List doctor details");
                Console.WriteLine("2. List patients");
                Console.WriteLine("3. List appointments");
                Console.WriteLine("4. Check particular patient");
                Console.WriteLine("5. List appointments with patient");
                Console.WriteLine("6. Logout");
                Console.WriteLine("7. Exit");

   
                Console.WriteLine("\nEnter your choice: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Clear();
                        Console.WriteLine("Doctor "
                        break;
                    case "2":
                        Console.WriteLine("Viewing appointments...");
                        // Implement logic for viewing appointments
                        break;
                    case "3":
                        Console.WriteLine("Updating patient records...");
                        // Implement logic for updating patient records
                        break;
                    case "4":
                        running = false; // Exit the doctor menu
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }
            }
        }

        public static void RunPatientMenu(Patient patient, PatientManagement patientManagement, DoctorManagement doctorManagement, String userId)
        {

            bool running = true;
            while (running)
            {
                Console.Clear();
                Console.WriteLine("Patient Menu");
                Console.WriteLine();
                Console.WriteLine("1. List patient details");
                Console.WriteLine("2. List my doctor details");
                Console.WriteLine("3. List all appointments");
                Console.WriteLine("4. Book appointment");
                Console.WriteLine("5. Exit to login");
                Console.WriteLine("6. Exit System");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.WriteLine("Your patient details:");
                        // Implement logic to display patient details here

                        if (patient != null)
                        {
                            //Print the patient details
                            Console.WriteLine("Patient Details:");
                            Console.WriteLine(patient.ToString());
                        }
                        else
                        {
                            Console.WriteLine("Patient not found!");
                        }

                        Console.WriteLine("Please press any key to return to the menu.");
                        Console.ReadKey();
                        break;

                    case "2":
                        Console.WriteLine("Your doctor details:");
                        // Implement logic to display patient's doctor details here
                        Console.WriteLine("Please press any key to return to the menu.");
                        Console.ReadKey();
                        break;

                    case "3":
                        Console.WriteLine("List of all appointments:");
                        // Implement logic to list all appointments here
                        Console.WriteLine("Please press any key to return to the menu.");
                        Console.ReadKey();
                        break;

                    case "4":
                        Console.WriteLine("Booking an appointment:");
                        // Implement logic to book an appointment here
                        if (patient.appointments.Count == 0)
                        {
                            Console.WriteLine("You are not registered with any doctor! Please choose a doctor to register with:");
                            doctorManagement.ListDoctors();
                            Console.WriteLine("Please choose a doctor ID:");
                            int DoctorId = int.Parse(Console.ReadLine());
                            Doctor myDoctor = doctorManagement.GetDoctorById(DoctorId);
                            RegistrationManagement myDoctors = new RegistrationManagement(myDoctor, patient);
                            myDoctors.RegisterWithDoctor(myDoctor, patient, patient.appointments); //registering with doctor
                            patient.AddRegistration(myDoctors);
                            Console.WriteLine("Successfully Registered with the doctor!");
                            Console.WriteLine("Please Write the description of visit!");
                            Console.Write("Description:");
                            string description = Console.ReadLine();
                            AppointmentManagement newAppointment = new AppointmentManagement(myDoctor, patient, description);
                            patient.appointments.Add(newAppointment);
                            Console.WriteLine($"You are booking a new appointment with {myDoctor.LastName}");
                            Console.WriteLine($"Description of appointment {description}");
                            Console.WriteLine("The appointment has been booked successfully");
                        }

                        else
                        {
                            Console.WriteLine("Available Doctors: ");
                            doctorManagement.ListDoctors();
                            Console.WriteLine("Please choose a doctor ID:");
                            int DoctorId = int.Parse(Console.ReadLine());
                            Doctor myDoctor = doctorManagement.GetDoctorById(DoctorId);
                            Console.WriteLine("Please Write the description of visit!");
                            Console.Write("Description:");
                            string description = Console.ReadLine();
                            AppointmentManagement newAppointment = new AppointmentManagement(myDoctor, patient, description);
                            patient.appointments.Add(newAppointment);
                            Console.WriteLine($"You are booking a new appointment with {myDoctor.LastName}");
                            Console.WriteLine($"Description of appointment {description}");
                            Console.WriteLine("The appointment has been booked successfully");

                        }
                        {
                            Console.WriteLine("You are not registered with any doctor. Please choose a doctor to register with:");
                            // Display a list of available doctors and let the patient choose one
                            // After registration, add appointments with that doctor as needed
                            // doctorManagement.RegisterPatientWithDoctor(patient, chosenDoctor); // Implement this method if necessary
                        }

                        Console.WriteLine("Appointment booked successfully!");
                        Console.WriteLine("Please press any key to return to the menu.");
                        Console.ReadKey();
                        break;

                    case "5":
                        running = false; // Exit to the login screen
                        break;

                    case "6":
                        Environment.Exit(0); // Exit the entire system
                        break;

                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }
            }
        }





    }



    
