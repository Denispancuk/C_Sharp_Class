using System.Net.Security;

namespace _05_PracticeWork
{
    internal class Program
    {
        class Worker
        {
            private string firstName;
            public string FirstName
            {
                get { return firstName; }
                set
                {
                    if (!String.IsNullOrWhiteSpace(value) || !String.IsNullOrEmpty(value))
                    {
                        firstName = value;
                    }
                    else
                    {
                        new Exception("Not valid first name");
                    }

                }
            }

            private string lastName;
            public string LastName
            {
                get { return lastName; }
                set
                {
                    if (!String.IsNullOrWhiteSpace(value) || !String.IsNullOrEmpty(value))
                    {
                        lastName = value;
                    }
                    else
                    {
                        new Exception("Not valid last name");
                    }

                }
            }
            private string middleName;
            public string MiddleName
            {
                get { return middleName; }
                set
                {
                    if (!String.IsNullOrWhiteSpace(value) || !String.IsNullOrEmpty(value))
                    {
                        middleName = value;
                    }
                    else
                    {
                        new Exception("Not valid middle name");
                    }

                }
            }
            private short age;
            public short Age
            {
                get { return age; }
                set
                {
                    if (value >= 18 && value <= 70) age = value;
                    else new Exception("Not valid age");
                }

            }
            private int salary;

            public int Salary
            {
                get { return salary; }
                set {
                    if (salary > 0)
                    {
                        salary = value;
                    }
                    else
                    {
                        new Exception("Not valid salary");
                    }
                }
            }
            private DateTime hireDate;

            public DateTime HireDate
            {
                get { 
                    return hireDate; 
                }
                set {
                    if (hireDate <= DateTime.Now)
                    {
                        hireDate = value;
                    }
                    else
                    {
                        new Exception("Not valid hire date");
                    }
                     }
            }
            public Worker(string firstName,string lastName,string middleName)
            {
                FirstName = firstName;
                LastName = lastName;
                MiddleName = middleName;
            }
            public Worker(string firstName, string lastName, string middleName,int age):this(firstName,lastName,middleName)
            {
                
            }




            static void Main(string[] args)
            {

            }
        }
    }
}
