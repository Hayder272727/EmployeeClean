namespace EmployeeClean
{
    // Represents an employee with an Id and name information.
    public class Employee
    {
        // Gets or sets the employee's unique identifier.
        public int Id { get; set; }

        // Gets or sets the employee's first name.
        public string FirstName { get; set; } = string.Empty;

        // Gets or sets the employee's last name.
        public string LastName { get; set; } = string.Empty;

        // Overload the == operator to compare two Employee objects by Id.
        public static bool operator ==(Employee? employee1, Employee? employee2)
        {
            // If both references point to the same object (or both are null), they are equal.
            if (ReferenceEquals(employee1, employee2))
                return true;

            // If exactly one is null, they are not equal.
            if (employee1 is null || employee2 is null)
                return false;

            // Compare the Id values to determine equality.
            return employee1.Id == employee2.Id;
        }

        // Overload the != operator as the required pair for ==.
        public static bool operator !=(Employee? employee1, Employee? employee2)
        {
            // Return the opposite of the == comparison.
            return !(employee1 == employee2);
        }

        // Override Equals to match the == logic (good practice when overloading ==).
        public override bool Equals(object? obj)
        {
            // Check if obj is an Employee and compare by Id.
            return obj is Employee other && Id == other.Id;
        }

        // Override GetHashCode to be consistent with Equals (Id-based).
        public override int GetHashCode()
        {
            // Use Id to generate a stable hash code.
            return Id.GetHashCode();
        }
    }
}
