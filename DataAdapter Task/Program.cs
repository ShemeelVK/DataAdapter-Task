using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace DataAdapter
{
    class Program
    {
        static void Main(string[] args)
        {
            string connectionString = "Server=localhost\\SQLEXPRESS; Database=StudentDb; Trusted_Connection=True; TrustServerCertificate=True;";

            string query = @"Select * from Students;";

            using (SqlConnection conn=new SqlConnection(connectionString))
            {
                using (SqlDataAdapter da=new SqlDataAdapter(query, conn))
                {
                    //creating dataset
                    DataSet ds = new DataSet();

                    //filling the dataset with the table
                    da.Fill(ds,"Students");

                    DataTable dt= ds.Tables["Students"];
                    
                    //original Data
                    Console.WriteLine("Original data");
                    foreach(DataRow row in dt.Rows)
                    {
                        Console.WriteLine($"{row["StudentId"]} - {row["FirstName"]} - {row ["Age"]}");
                    }

                    //modify Data

                    //here,we are modifying the data using the dataTable
                    dt.Rows[0]["Age"] = 30;

                    Console.WriteLine("Modified data");
                    foreach(DataRow row in dt.Rows)
                    {
                        Console.WriteLine($"{row["StudentId"]} - {row["FirstName"]} - {row["Age"]}");
                    }

                    //Updating Data
                    SqlCommandBuilder cb=new SqlCommandBuilder(da);
                    da.Update(ds, "Students");

                    Console.WriteLine("Updated Successfully");

                    //filtering using dataview
                    DataView dv = new DataView(dt);
                    dv.RowFilter = "Age > 23";

                    Console.WriteLine("Filtered Data");
                    foreach(DataRowView viewrow in dv) // for the view, we use datarowview instead of datarow. and dv stores the table entirely. whereas dataTable, we need to use the 
                    {
                        Console.WriteLine($"{viewrow["StudentId"]} - {viewrow ["FirstName"]} - { viewrow["Age"]}");
                    }
                }
            }


        }
    }
}