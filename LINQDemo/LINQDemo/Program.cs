namespace LINQDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Employee emp = new Employee();

            //using query syntaxt
            List<Employee> employees = (from e in emp.GetEmployees() select e).ToList();

            foreach (Employee e in employees)
            {
                Console.WriteLine($"ID: {e.ID}, Name: {e.FirstName} {e.LastName}, Salary: {e.Salary}");
            }


            //Using method syntax
            IEnumerable<Employee> employeemethodsynctax = emp.GetEmployees().ToList();
            foreach (Employee e in employeemethodsynctax)
            {
                Console.WriteLine($"ID: {e.ID}, Name: {e.FirstName} {e.LastName}, Salary: {e.Salary}");
            }

            //How do you Select a Single Property using LINQ Select Operator or Method in C#? 
            //using query syntax

            List<int> employeeid = (from e in emp.GetEmployees() select e.ID).ToList();
            foreach (var e in employeeid)
            {
                Console.WriteLine($"ID: {e}");
            }
            //Using method syntax
            IEnumerable<string> employeeNames = emp.GetEmployees().Select(e => e.FirstName);
            foreach (var e in employeeNames)
            {
                Console.WriteLine($"Name: {e}");
            }

            //How do you Select a Few Properties using LINQ Select Operator or Select Method in C#?
            //using query syntax
            IEnumerable<Employee> EmpData = (from e in emp.GetEmployees()
                                             select new Employee()
                                             {
                                                 ID = e.ID,
                                                 FirstName = e.FirstName,
                                                 LastName = e.LastName
                                             });
            foreach (var e in EmpData)
            {
                Console.WriteLine($"ID: {e.ID}, Name: {e.FirstName} {e.LastName}");
            }

            //Using method syntax
            IEnumerable<Employee> edata = emp.GetEmployees().Select(e => new Employee()
            {
                ID = e.ID,
                FirstName = e.FirstName,
                LastName = e.LastName
            }).ToList();

            foreach (var e in edata)
            {
                Console.WriteLine($"ID: {e.ID}, Name: {e.FirstName} {e.LastName}");
            }

            //order by clause
            List<Employee> eorderasc = emp.GetEmployees().OrderBy(e => e.ID).ToList();

            foreach (var e in eorderasc)
            {
                Console.WriteLine($"ID: {e.ID}, Name: {e.FirstName} {e.LastName}, Salary: {e.Salary}");
            }

            //all method in i single query

            var allmethod = emp.GetEmployees()
                .Where(e => e.Salary > 50000)
                .GroupBy(emp => emp.Salary)
                .FirstOrDefault();

            foreach (var e in allmethod)
            {
                Console.WriteLine($"all method in i single query ID: {e.ID}, Name: {e.FirstName} {e.LastName}, Salary: {e.Salary}");
            }

            //Distinct 
            int[] a =    { 1, 2, 2, 3, 4, 4, 5 };
            List<int> numbers = new List<int>(a);
            IEnumerable<int> distinctNumbers = numbers.Distinct();
            foreach (var number in distinctNumbers)
            {
                Console.WriteLine($"Distinct Number: {number}");
               
            }
            
          
        }
    }
}
