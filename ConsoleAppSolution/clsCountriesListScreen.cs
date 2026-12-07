using ContactsBusinessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContactsSolution
{
    internal class clsCountriesListScreen : clsScreenHeader
    {
        public static void ShowCountriesListScreen()
        {
            DrawHeader(" Countries List");

            DataTable dataTable = clsCountry.GetAllCountries();

            Console.WriteLine("CountryID - CountryName - Code - PhoneCode");

            Console.WriteLine("---------------------------------------------");
            foreach (DataRow row in dataTable.Rows)
            {
                //Console.WriteLine("CountryID: {0}  CountryName: {1}  Code: {2}  PhoneCode: {3}",
                //row["CountryID"], row["CountryName"], row["Code"], row["PhoneCode"]);

                Console.WriteLine("{0} - {1} , {2} , {3}",
                row["CountryID"], row["CountryName"], row["Code"], row["PhoneCode"]);

                Console.Write("\n");
            }

        }

    }
}
