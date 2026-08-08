

namespace StudentManagementSystem
{
    
    internal class Program
    {
        static int[] ids = new int[100];
        static string[] names = new string[100];
        static int[] ages = new int[100];
        static string[] departments = new string[100];
        static double[] gpas = new double[100];
        static string[] emails = new string[100];
        
        static int count = 0;
        static void Main(string[] args)
        {

            char option=' ';

            do
            {
                Console.Clear();
                option = ShowMenu();

                switch (option)
                {
                    case '1':
                        AddStudent();
                        break;
                    case '2':
                        ViewStudent();
                        break;
                    case '3':
                       SearchStudent();
                        break;
                
                    case '4':
                        Statistics();
                        break;
                    case '5':
                        Console.WriteLine("\nExiting...");
                        break;
                       

                    default:
                        Console.WriteLine();
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Invalid option. Please try again.");
                        Console.ResetColor();
                        break;
                }


            } while (option != '5');
            Console.WriteLine();
            Console.WriteLine("Thank you for using the Student Management System.");
        }
        static  char  ShowMenu()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("========================================");
            Console.WriteLine("        Student Management System       ");
            Console.WriteLine("========================================");
            Console.ResetColor();

            Console.WriteLine();
            Console.WriteLine("1. Add Student");
            Console.WriteLine("2. View Students");
            Console.WriteLine("3. Search Student");
          
            Console.WriteLine("4. Statistics");
            Console.WriteLine("5. Exit");
            Console.WriteLine();

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("Choose an option: ");
            Console.ResetColor();
            char option = Console.ReadKey().KeyChar;
            return option;

        }
        static int ReadAge  ()
        {
            int age;
            while (!int.TryParse(Console.ReadLine(), out age))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("Invalid ID. Enter again: ");
                Console.ResetColor();
            }
            
            return age;
        }
        static int ReadId()
        {
            int id;

            while (true)
            {
                if (!int.TryParse(Console.ReadLine(), out id))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Write("Invalid ID. Enter again: ");
                    Console.ResetColor();
                    continue;
                }
                

                if (!IsUniqueId(id))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Write("This ID already exists. Enter another ID: ");
                    Console.ResetColor();
                    continue;
                }

                return id;
            }
        }   
        static double ReadDouble()
        {
            double gpa;
            while (!double.TryParse(Console.ReadLine(), out gpa))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("Invalid GPA. Enter again: ");
                Console.ResetColor();
            }
            return gpa;
        }
        static string readstring()
        {
            return Console.ReadLine();
            
        }
        
        static void  AddStudent()
        {
            if (count >= 100)
            {
                Console.WriteLine("Cannot add more students. Maximum limit reached."); Console.WriteLine();
                return;
            }
            Console.Clear();
            Console.WriteLine("========== Add Student ==========\n");
           
            Console.Write("Enter id: ");
             
            ids[count] = ReadId();
            Console.WriteLine();
            Console.Write("Enter Name: ");
            names[count] = readstring();
            Console.WriteLine();
          Console.Write("Enter Age: ");
            ages[count] = ReadAge();
            Console.WriteLine();
            Console.Write("Enter Department: ");
            departments[count] = readstring();
            Console.WriteLine();
          Console.Write("Enter GPA: ");
            gpas[count] = ReadDouble();
            Console.WriteLine();
            Console.Write("Enter Email: ");
            emails[count] = readstring();
            Console.WriteLine();
            count++;

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\nStudent Added Successfully.");
            Console.ResetColor();
            Console.ReadKey();

        }
        static void ViewStudent()
        {
            if (count == 0)
            {
                Console.WriteLine();
                Console.WriteLine("No students found.\n");
                Console.ReadKey();
                return;
            }
            Console.Clear();
            Console.WriteLine("========================================\n");
            Console.WriteLine("              Students List\n");
            Console.WriteLine("========================================\n");
            Console.WriteLine("ID   Name           Age     Department      GPA     Email\n");

            int s = count-1;
            while (s >= 0) {
                Console.WriteLine("{0,-5}{1,-15}{2,-8}{3,-15}{4,-8}{5}", ids[s], names[s], ages[s], departments[s], gpas[s], emails[s]);
                s--;
            }
            Console.WriteLine("\n========================================");
            Console.WriteLine($"Total Students: {count}");
            Console.WriteLine();
            Console.WriteLine("Press any key to return to the main menu...");
            Console.ReadKey();
        }
        static bool IsUniqueId(int d) {
            int x = count-1;
            bool isuniq = true;
            while (x>=0)
            {
                if (ids[x] == d) { isuniq = false;break; }
                x--;
            }
            return isuniq;  
        }
        static void   SearchStudent()
        {
            if (count == 0)
            {
                Console.WriteLine();
                Console.WriteLine("No students found.\n");
                Console.ReadKey();
                return;
            }
            Console.Clear();
            Console.Write("Enter the ID of the student to search: ");
            int searchid = ReadAge();
            Console.WriteLine();
            int index = Array.IndexOf(ids, searchid); //-1 , index 
            if (index == -1)
            {
                Console.WriteLine("Student not found.");
                SearchStudent();
            }
            else
            {
                Console.Clear();
                Console.WriteLine("Student found");
                Console.WriteLine("==============Student Details==============\n");
                Console.WriteLine("ID   Name           Age     Department      GPA     Email\n");

                Console.WriteLine("{0,-5}{1,-15}{2,-8}{3,-15}{4,-8}{5}", ids[index], names[index], ages[index], departments[index], gpas[index], emails[index]);
               

            }
            Console.WriteLine("Do you want to update this student? (y/n): ");
            char updateOption = Console.ReadKey().KeyChar;
            if (updateOption == 'y' || updateOption == 'Y')
            {
                UpdateStudent(index);
                Console.Clear();
                Console.WriteLine("Student found");
                Console.WriteLine("==============Student Details==============\n");
                Console.WriteLine("ID   Name           Age     Department      GPA     Email\n");

                Console.WriteLine("{0,-5}{1,-15}{2,-8}{3,-15}{4,-8}{5}", ids[index], names[index], ages[index], departments[index], gpas[index], emails[index]);

            }
            Console.WriteLine("press any key to return to the main menu...");
            Console.ReadKey();


        }
 
        static void UpdateStudent(int index)
        {
            Console.Clear();
            Console.WriteLine("==============Update Student==============\n");
            Console.WriteLine("update student name from {0} to: ", names[index]); 
            string newName = readstring();
            Console.WriteLine("update student age from {0} to: ", ages[index]);
            int newAge = ReadAge();
            Console.WriteLine("update student department from {0} to: ", departments[index]);
            string newDepartment = readstring();
            Console.WriteLine("update student gpa from {0} to: ", gpas[index]);
            double newGpa = ReadDouble();
            Console.WriteLine("update student email from {0} to: ", emails[index]);
            string newEmail = readstring();
            Console.WriteLine("update is successful");
            names[index] = newName;
            ages[index] = newAge;
            departments[index] = newDepartment;
            gpas[index] = newGpa;
            emails[index] = newEmail;



        }


        static void Statistics()
        {
            Console.Clear();
            Console.WriteLine("========== Statistics ==========\n");

            Console.WriteLine("Total Students : {0}", count);

            if (count > 0)
            {
                double averageGpa = 0;
                double highestGpa = gpas[0];
                double lowestGpa = gpas[0];

                int csCount = 0, itCount = 0, aiCount = 0;

                for (int i = 0; i < count; i++)
                {
                    averageGpa += gpas[i];

                    if (gpas[i] > highestGpa) highestGpa = gpas[i];
                    if (gpas[i] < lowestGpa) lowestGpa = gpas[i];

                   
                    if (departments[i].Equals("CS", StringComparison.OrdinalIgnoreCase))
                        csCount++;
                    else if (departments[i].Equals("IT", StringComparison.OrdinalIgnoreCase))
                        itCount++;
                    else if (departments[i].Equals("AI", StringComparison.OrdinalIgnoreCase))
                        aiCount++;
                }

                averageGpa /= count;

                Console.WriteLine("\nAverage GPA : {0:F2}", averageGpa);
                Console.WriteLine("Highest GPA : {0:F2}", highestGpa);
                Console.WriteLine("Lowest GPA  : {0:F2}", lowestGpa);

                Console.WriteLine("\nCS Students : {0}", csCount);
                Console.WriteLine("IT Students : {0}", itCount);
                Console.WriteLine("AI Students : {0}", aiCount);
            }
            else
            {
                Console.WriteLine("No students to calculate statistics.");
            }

            Console.WriteLine("\nPress any key to return to the main menu...");
            Console.ReadKey();
        }

    }
}
