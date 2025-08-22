namespace Advanced01
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Example 01 [Swap]
            //int a = 10, b = 20;
            //Console.WriteLine($"A = {a}"); // 10
            //Console.WriteLine($"B = {b}"); // 20
            //Helper.Swap( ref a, ref b );
            //Console.WriteLine("After Swap");
            //Console.WriteLine($"A = {a}"); // 20
            //Console.WriteLine($"B = {b}"); // 10
            //Console.WriteLine("==========================");
            //decimal m = 10.10M, l = 20.20M;
            //Console.WriteLine($"M = {m}"); // 10.10
            //Console.WriteLine($"L = {l}"); // 20.20
            //Helper.Swap(ref m, ref l);
            //Console.WriteLine("After Swap");
            //Console.WriteLine($"M = {m}"); // 20.20
            //Console.WriteLine($"L = {l}"); // 10.10

            //Console.WriteLine("==========================");
            //Point Point01 = new Point(10, 20);
            //Point Point02 = new Point(100, 200);
            //Console.WriteLine($"Point 01 = {Point01}"); // 10 , 20
            //Console.WriteLine($"Point 02 = {Point02}"); // 100 , 200
            //Console.WriteLine("After Swap");
            //Console.WriteLine($"Point 01 = {Point01}"); // 100 , 200
            //Console.WriteLine($"Point 02 = {Point02}"); // 10 , 20


            #endregion

            #region Example 02 [Linear Search]

            //int[] Numbers = { 9, 6, 5, 8, 7, 3, 2, 4, 1 };
            //int Value = 8;
            //int Result = Helper<int>.LinearSearch(Numbers, Value);
            //Console.WriteLine($"Index Of {Value} Is {Result}"); // Index Of 8 Is 3

            //Point[] Points =
            //{
            //	new Point(1,2),
            //	new Point(10,20),
            //	new Point(100,200),
            //	new Point(1000,2000)
            //};
            //Point Point = new Point(10, 20);
            //Result = Helper<Point>.LinearSearch(Points, Point);  
            //Console.WriteLine($"Index Of {Point} Is {Result}"); // Index Of (10 , 20) Is 1

            //Employee[] employees =
            //{ 
            //	new Employee(10,"Samy" , 5000),
            //	new Employee(20,"Omar" , 6000),
            //	new Employee(30,"Amr" , 9000),
            //	new Employee(40,"Samar" , 10000)
            //};

            //Employee employee = new Employee(30, "Amr", 9000);

            //Result = Helper<Employee>.LinearSearch(employees, employee);
            //Console.WriteLine($"Index Of {employee} Is {Result}"); //  2

            #endregion

            #region Equals and GetHashCode

            //Employee Emp01 = new Employee(10, "Mona", 5000);
            //Employee Emp02 = new Employee(10, "Mona", 5000);

            //string Message = Emp01.Equals(Emp02) ? "Equals" : "Not Equal"; // Overridden to Compare Object State

            //Console.WriteLine(Message); //  Equal
            //// GetHashCode Overridden To Generate Hash Code Based On Object State
            //Console.WriteLine($"Emp01 HashCode : {Emp01.GetHashCode()}"); // 523504475
            //Console.WriteLine($"Emp02 HashCode : {Emp02.GetHashCode()}"); // 523504475

            //HashSet<Employee> set = new HashSet<Employee>();

            //Employee employee01 = new Employee(10, "Omar", 5000);
            //Employee employee02 = new Employee(10, "Omar", 5000);
            //set.Add(employee01);

            //Console.WriteLine(employee01.Equals(employee02)); // True If Equals Overridden to Compare Object State
            //  False If Equals Is Default  Compare References
            //Console.WriteLine(set.Contains(employee02)); // True If GetHashCode Overridden 
            //  False If GetHashCode Is not Overridden

            #endregion

            #region Is And As Operator 

            //Employee Emp01 = new Employee(10, "Mona", 5000);
            //Employee Emp02 = new Employee(10, "Mona", 5000);

            //Console.WriteLine(Emp01.Equals(Emp02)); // True
            #endregion

            #region IEquatable

            //Employee[] employees =
            //{
            //	new Employee(10,"Samy" , 5000),
            //	new Employee(20,"Omar" , 6000),
            //	new Employee(30,"Amr" , 9000),
            //	new Employee(40,"Samar" , 10000)
            //};

            //Employee employee = new Employee(30, "Amr", 9000);

            //int Result = Helper<Employee>.LinearSearch(employees, employee);
            //Console.WriteLine($"Index Of {employee} Is {Result}"); //  2

            //Point[] Points =
            //{
            //	new Point(1,2),
            //	new Point(10,20),
            //	new Point(100,200),
            //	new Point(1000,2000)
            //};
            //Point Point = new Point(10, 20);
            //Result = Helper<Point>.LinearSearch(Points, Point);
            //Console.WriteLine($"Index Of {Point} Is {Result}"); // Index Of (10 , 20) Is 1

            #endregion

            #region IEqualityComparer

            //Employee[] employees =
            //{
            //	new Employee(10,"Samy" , 5000),
            //	new Employee(20,"Omar" , 6000),
            //	new Employee(30,"Amr" , 9000),
            //	new Employee(40,"Samar" , 10000)
            //};

            //Employee employee = new Employee() { Id = 30 };

            //int Result = Helper<Employee>.LinearSearch(employees, employee);
            //Console.WriteLine($"Index Of {employee} Is {Result}"); //  -1 


            //Result = Helper<Employee>.LinearSearch(employees, employee, new EmployeeNameEqualityComparer());
            //Console.WriteLine($"Index Of {employee} Is {Result}"); //  -1 


            //Result = Helper<Employee>.LinearSearch(employees, employee, new EmployeIdEqualityComparer());
            //Console.WriteLine($"Index Of {employee} Is {Result}"); //  2 


            #endregion

            #region Bubble Sort 

            //int[] Numbers = { 8, 6, 5, 9, 4, 1, 10, 2, 3, 7 };

            //Helper<int>.BubbleSort(Numbers);
            //foreach (int item in Numbers)
            //	Console.Write($"{item} "); // 1 2 3 4 5 6 7 8 9 10

            //Employee[] employees =
            //{
            //	new Employee(10 , "Mona" , 6000),
            //	new Employee(20 , "Amr" , 8000),
            //	new Employee(30 , "Salma" , 4000),
            //	new Employee(40 , "Rana" , 10_000)
            //};

            //Helper<Employee>.BubbleSort(employees);

            //foreach (Employee item in employees)
            //	Console.WriteLine(item);

            // Id = 30 , Name = Salma , Salary = 4000
            // Id = 10 , Name = Mona , Salary = 6000
            // Id = 20 , Name = Amr , Salary = 8000
            // Id = 40 , Name = Rana , Salary = 10000

            #endregion

            #region IComparer

            //Employee[] employees =
            //{
            //	new Employee(10 , "aliaa" , 6000),
            //	new Employee(20 , "Amr" , 8000),
            //	new Employee(30 , "Salma" , 4000),
            //	new Employee(40 , "Rana" , 10_000)
            //};

            //Helper<Employee>.BubbleSort(employees , new EmployeeNameComparer()); //Ordinal

            //foreach (Employee item in employees)
            //	Console.WriteLine(item);

            //// Id = 20 , Name = Amr , Salary = 8000
            //// Id = 40 , Name = Rana , Salary = 10000
            //// Id = 30 , Name = Salma , Salary = 4000
            //// Id = 10 , Name = aliaa , Salary = 6000

            #endregion

            /////

        }
    }
}
