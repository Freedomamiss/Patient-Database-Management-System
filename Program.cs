using homework_2_aballinger1;
    public class PatientService
    {
        private readonly AppDbContext _context;

        public PatientService(AppDbContext context)
        {
            _context = context;
        }

        public void SeedDatabase()
        {
            if (!_context.Patients.Any())
            {
                 var patientsToAdd = new List<Patient>
                {
                    new Patient
                    {
                        FirstName = "Demo01",
                        LastName = "Patient",
                        Age = 34,
                        Gender = "F",
                        AdmittanceDate = new DateTime(2024, 1, 10),
                        HadExam = true
                    },
                    new Patient
                    {
                        FirstName = "Demo02",
                        LastName = "Patient",
                        Age = 24,
                        Gender = "F",
                        AdmittanceDate = new DateTime(2024, 2, 15),
                        HadExam = true
                    },
                    new Patient
                    {
                        FirstName = "Demo03",
                        LastName = "Patient",
                        Age = 52,
                        Gender = "M",
                        AdmittanceDate = new DateTime(2024, 3, 20),
                        HadExam = false
                    },
                    new Patient
                    {
                        FirstName = "Demo04",
                        LastName = "Patient",
                        Age = 47,
                        Gender = "M",
                        AdmittanceDate = new DateTime(2024, 4, 25),
                        HadExam = true
                    }
                };

                _context.Patients.AddRange(patientsToAdd);
                _context.SaveChanges();
            }
        }
        // list patients 
        public void ListPatients()
        {
            var patients = _context.Patients.ToList();

            if (patients.Count == 0)
            {
                Console.WriteLine("No patients found in the database.");
            }
            else
            {
                Console.WriteLine("List of Patients:");
                foreach (var patient in patients)
                {
                    Console.WriteLine($"Patient ID: {patient.PatientId}");
                    Console.WriteLine($"First Name: {patient.FirstName}");
                    Console.WriteLine($"Last Name: {patient.LastName}");
                    Console.WriteLine($"Age: {patient.Age}");
                    Console.WriteLine($"Gender: {patient.Gender}");
                    Console.WriteLine($"Admittance Date: {patient.AdmittanceDate.ToShortDateString()}");
                    Console.WriteLine($"Had Exam: {patient.HadExam}");
                    Console.WriteLine();
                }
            }
        }

        public void AddPatient(Patient patient)
        {
            // add new Patient
            _context.Patients.Add(patient);
            _context.SaveChanges();
        }

        public void UpdatePatient(int patientId, string firstName, string lastName, int age, string gender, DateTime admittanceDate, bool hadExam)
        {
            // Update Patient
            var patientToUpdate = _context.Patients.FirstOrDefault(p => p.PatientId == patientId);

            if (patientToUpdate != null)
            {
                patientToUpdate.FirstName = firstName;
                patientToUpdate.LastName = lastName;
                patientToUpdate.Age = age;
                patientToUpdate.Gender = gender;
                patientToUpdate.AdmittanceDate = admittanceDate;
                patientToUpdate.HadExam = hadExam;
                _context.SaveChanges();
            }
            else
            {
                Console.WriteLine("Patient not found. No changes were made.");
            }
        }

        public void RemovePatient(int patientId)
        {
            // Remove Patient
            var patientToRemove = _context.Patients.FirstOrDefault(p => p.PatientId == patientId);

            if (patientToRemove != null)
            {
                _context.Patients.Remove(patientToRemove);
                _context.SaveChanges();
            }
            else
            {
                Console.WriteLine("Patient not found.");
            }
        }
    }

