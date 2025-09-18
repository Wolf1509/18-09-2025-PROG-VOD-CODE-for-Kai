using System.Linq.Expressions;

namespace ADO.NET
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
             * ADO.NET proides consistent access to data sources such as SQL Server and XML
             * ADO.NET is Microsfots data access technology that provides communication between
             * relational and non-relational systems thrugh a common set of componenets.
             * In practice, applications use ADO.NET to connect to these data sources, retrieve, 
             * and manage data. 
             * 
             * Create a Simple Application to: 
             * ~ Add a Student
             * ~ View all Students
             * ~ Update a Student
             * ~ Delete a Student
             * 
             * Basic CRUD
             * 
             * Microsoft.Data.SqlClient
             */

            StudentRepository sr = new StudentRepository();
            bool keepRunning = true;            

            while (keepRunning)
            {               
                Console.WriteLine("View students --> 1");
                Console.WriteLine("Add a student --> 2");
                Console.WriteLine("Update a student --> 3");
                Console.WriteLine("Delete a student --> 4");
                Console.WriteLine("Exit -- 0");

                Console.WriteLine("What would u like to do ?");

                string userChoice = Console.ReadLine();
                Console.WriteLine();

                switch (userChoice)
                {
                    case "1":
                        sr.ViewStudents();
                        Console.WriteLine();
                        break;
                    case "2":
                        sr.AddStudents();
                        Console.WriteLine();
                        break;
                    case "3":
                        sr.UpdateStudents();
                        Console.WriteLine();
                        break;
                    case "4":
                        sr.DeleteStudents();
                        Console.WriteLine();
                        break;
                    case "0":
                        keepRunning = false;
                        break;
                    default:
                        Console.WriteLine("Invalid Input");
                        Console.WriteLine();
                        break;
                }
            }

            
        }
    }
}
