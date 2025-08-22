using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Advanced01.Examble02
{
    internal class Employee : IEquatable<Employee>, IComparable<Employee>
    {
        public int CompareTo(Employee? other)
        {
            // Based On Salary 
            if (other is null)
                return 1;
            else
                return Salary.CompareTo(other.Salary);
        }

        public bool Equals(Employee? employee)
        {
            if (employee is not null)
                return employee.Id == this.Id && employee.Name == Name && employee.Salary == Salary;
            else
                return false;
        }
        public override bool Equals(object? obj)
        {
            #region Unsafe way using Explicit Casting 
            //Employee? employee = (Employee?)obj; // Explicit Casting 
            //									 // Unsafe Casting 
            //									 // May Throw Exception in Runtime 

            #endregion

            #region Safe Way Using Is Operator 
            // 1. Is Operator => For Check And Casting (With Pattern Matching) Obj
            // Obj Is Employee Or Type Inherit From Employee => True And Optional Casting Using Pattern Matching
            // Obj Is Not Employee => False

            //if (obj is Employee employee)
            //	return employee.Id == this.Id && employee.Name == Name && employee.Salary == Salary;
            //else
            //	return false;

            #endregion

            #region Safe Way Using As Operator
            // 2. as Operator => For Casting obj To Employee
            Employee? employee = obj as Employee;
            if (employee is not null)
                return employee.Id == this.Id && employee.Name == Name && employee.Salary == Salary;
            else
                return false;

            #endregion

        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Id, Name, Salary); // is a utility Method Introduced in . Net Core 2.0 [C# 7]
        }

        public Employee()
        {

        }
        public Employee(int id, string? name, decimal salary)
        {
            Id = id;
            Name = name;
            Salary = salary;
        }

        public int Id { get; set; }
        public string? Name { get; set; }
        public decimal Salary { get; set; }

        public override string ToString()
        {
            return $"Id = {Id} , Name = {Name} , Salary = {Salary}";
        }


    }
}
