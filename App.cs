using homework_2_aballinger1;
using System.Globalization;

public static class App
{
    public static int Main(string[] args)
    {
        using var context = new AppDbContext();
        context.Database.EnsureCreated();

        var service = new PatientService(context);

        string command = args.Length == 0
            ? "list"
            : args[0].ToLowerInvariant();

        switch (command)
        {
            case "seed":
                service.SeedDatabase();
                break;

            case "list":
                break;

            case "add" when args.Length == 7:
                var patient = ReadPatient(args, 1);

                if (patient == null)
                    return 1;

                service.AddPatient(patient);
                break;

            case "update" when args.Length == 8:
                if (!int.TryParse(args[1], out int updateId) ||
                    updateId <= 0)
                    return 1;

                var updated = ReadPatient(args, 2);

                if (updated == null)
                    return 1;

                service.UpdatePatient(
                    updateId,
                    updated.FirstName,
                    updated.LastName,
                    updated.Age,
                    updated.Gender,
                    updated.AdmittanceDate,
                    updated.HadExam
                );
                break;

            case "remove" when args.Length == 2:
                if (!int.TryParse(args[1], out int removeId) ||
                    removeId <= 0)
                    return 1;

                service.RemovePatient(removeId);
                break;

            default:
                Console.WriteLine("Available commands:");
                Console.WriteLine("seed");
                Console.WriteLine("list");
                Console.WriteLine("add FIRST LAST AGE GENDER YYYY-MM-DD true/false");
                Console.WriteLine("update ID FIRST LAST AGE GENDER YYYY-MM-DD true/false");
                Console.WriteLine("remove ID");
                return 1;
        }

        service.ListPatients();
        return 0;
    }

    private static Patient? ReadPatient(string[] args, int start)
    {
        if (string.IsNullOrWhiteSpace(args[start]) ||
            string.IsNullOrWhiteSpace(args[start + 1]) ||
            string.IsNullOrWhiteSpace(args[start + 3]) ||
            !int.TryParse(args[start + 2], out int age) ||
            age < 0 || age > 130 ||
            !DateTime.TryParseExact(
                args[start + 4],
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateTime date) ||
            !bool.TryParse(args[start + 5], out bool hadExam))
        {
            Console.WriteLine("Invalid patient information.");
            return null;
        }

        return new Patient
        {
            FirstName = args[start],
            LastName = args[start + 1],
            Age = age,
            Gender = args[start + 3],
            AdmittanceDate = date,
            HadExam = hadExam
        };
    }
}
