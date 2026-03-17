using System;
using System.Data.SqlClient;

namespace InsertionSqlParameterExample
{
    class Program
    {
        static void Main()
        {
            //accept values from keyboard
            Console.Write("Enter EmpID: ");
            int empId = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter EmpName: ");
            string empName = Console.ReadLine();
            Console.Write("Enter Salary: ");
            decimal sal = Convert.ToDecimal(Console.ReadLine());

            //create objects
            SqlConnection cn = new SqlConnection();
            SqlCommand cmd = new SqlCommand();
            SqlParameter p1 = new SqlParameter();
            SqlParameter p2 = new SqlParameter();
            SqlParameter p3 = new SqlParameter();

            //calling properties
            cn.ConnectionString = "data source=DESKTOP-13B42NJ; integrated security=yes; initial catalog=company";
            cmd.CommandText = "insert into Employees values(@empid, @empname, @salary)";
            cmd.Connection = cn;
            p1.ParameterName = "@empid";//here specify the parameter name
            p2.ParameterName = "@empname";
            p3.ParameterName = "@salary";
            p1.Value = empId;//here pass the values
            p2.Value = empName;
            p3.Value = sal;
            cmd.Parameters.Add(p1);//add these parameters to sqlcommand class parameter s property
            cmd.Parameters.Add(p2);
            cmd.Parameters.Add(p3);

            //calling methods
            cn.Open();
            int n = cmd.ExecuteNonQuery();
            cn.Close();
            
            Console.WriteLine(n + " rows inserted");
            Console.ReadKey();
            /*output
            Enter EmpID: 200
Enter EmpName: vasu
Enter Salary: 10000
1 rows inserted

            */
        }
    }
}


