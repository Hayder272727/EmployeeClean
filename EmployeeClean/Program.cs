namespace EmployeeClean
{
    // The main program class that runs the console application.
    internal class Program
    {
        // The entry point of the application.
        private static void Main(string[] args)
        {
            // Create the first Employee object and set its properties.
            Employee employee1 = new Employee
            {
                Id = 1,                 // Assign an Id value.
                FirstName = "Hayder",   // Assign a first name.
                LastName = "Hasan"      // Assign a last name.
            };

            // Create the second Employee object and set its properties.
            Employee employee2 = new Employee
            {
                Id = 1,                 // Assign the same Id to test equality by Id.
                FirstName = "Another",  // Different name on purpose.
                LastName = "Person"     // Different name on purpose.
            };

            // Compare the two Employee objects using the overloaded == operator.
            bool areEqual = employee1 == employee2;

            // Display the result of the == comparison.
            Console.WriteLine($"employee1 == employee2 : {areEqual}");

            // Compare the two Employee objects using the overloaded != operator.
            bool areNotEqual = employee1 != employee2;

            // Display the result of the != comparison.
            Console.WriteLine($"employee1 != employee2 : {areNotEqual}");

            // Pause the console so the user can read the output.
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}
