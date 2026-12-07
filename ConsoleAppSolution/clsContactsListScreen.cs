using ContactsBusinessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContactsSolution
{
    internal class clsContactsListScreen : clsScreenHeader
    {
        public static void ShowContactsListScreen()
        {
            DrawHeader(" Contacts List");

            DataTable dataTable = clsContact.GetAllContacts();

            foreach (DataRow row in dataTable.Rows)
            {
                Console.WriteLine("ID: {0}  FirstName: {1}  LastName: {2}  Email: {3}  Phone: {4}  Address: {5}  DateOfBirth: {6}  ImagePath: {7}  CountryID: {8}",
                row["ContactID"], row["FirstName"], row["LastName"], row["Email"], row["Phone"], row["Address"], row["DateOfBirth"], row["ImagePath"], row["CountryID"]);

                Console.Write("\n");
            }

        }

    }
}
