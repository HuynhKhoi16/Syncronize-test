using System;
using System.Collections.Generic;
using System.Text;

namespace Syncronize_test
{
    public class Employee
    {
        string Id;
        string name;
        string gender;
        int age;
        int salary;

        Employee(string id, string name, string gender, int age, int salary)
        {
            Id = id;
            this.name = name;
            this.gender = gender;
            this.age = age;
            this.salary = salary;
        }
    }
}
