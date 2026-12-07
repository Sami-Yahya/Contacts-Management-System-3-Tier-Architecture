using ContactsBusinessLayer;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace ContactsSolution
{
    internal class clsAddNewContactScreen : clsFindContactScreen
    {

        private static void _ReadContactInfo(ref clsContact Contact)
        {
            string FirstName, LastName, Email, Phone, Address, ImagePath;
            int CountryID;
            DateTime DateOfBirth;

            do
            {
                Console.Write("Enter FirstName: ");
                FirstName = Console.ReadLine();
            }
            while (string.IsNullOrEmpty(FirstName));

            do
            {
                Console.Write("Enter LastName: ");
                LastName = Console.ReadLine();
            }
            while (string.IsNullOrEmpty(LastName));

            do
            {
                Console.Write("Enter Email: ");
                Email = Console.ReadLine();
            }
            while (string.IsNullOrEmpty(Email));

            do
            {
                Console.Write("Enter Phone: ");
                Phone = Console.ReadLine();
            }
            while (string.IsNullOrEmpty(Phone));

            do
            {
                Console.Write("Enter Address: ");
                Address = Console.ReadLine();
            }
            while (string.IsNullOrEmpty(Address));

            //do
            //{
            //    Console.Write("Enter DateOfBirth: YY-MM-DD: ");
            //    DateOfBirth = Convert.ToDateTime(Console.ReadLine());
            //}
            //while (string.IsNullOrEmpty(DateOfBirth.ToString()));
            string input;
            do
            {
                Console.Write("Enter DateOfBirth (dd-MM-yyyy): ");
                input = Console.ReadLine();

            }
            while (!DateTime.TryParseExact(input, "dd-MM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateOfBirth));

            do
            {
                Console.Write("Enter CountryID: [1-8]: ");
            }
            while ((!int.TryParse(Console.ReadLine(), out CountryID)) || CountryID < 1 || CountryID > 8 || string.IsNullOrEmpty(CountryID.ToString()));

            Console.Write("Enter ImagePath (Optional, enter '=' to skip): ");
            ImagePath = Console.ReadLine();
            if (ImagePath == "="|| string.IsNullOrEmpty(ImagePath))
                ImagePath = "";

            //Fill in the object
            Contact.FirstName = FirstName;
            Contact.LastName = LastName;
            Contact.Email = Email;
            Contact.Phone = Phone;
            Contact.Address = Address;
            Contact.DateOfBirth = DateTime.Now;
            Contact.CountryID = CountryID;
            Contact.ImagePath = ImagePath;
        }

        public static void ShowAddNewContactScreen()
        {
            DrawHeader(" Add New Contact");

            clsContact newContact = new clsContact();
            _ReadContactInfo(ref newContact);

            _PrintContactInfo(newContact);
            Console.Write("\nAre you sure you want to save this contact to the database? [Y/N]: ");
            string answer = Console.ReadLine();

            if (answer.ToUpper() == "Y")
            {
                if (newContact.Save())
                {
                    Console.WriteLine($"Contact Added Successfully with ID: {newContact.ID}");
                }
                else
                {
                    Console.WriteLine("Failed to insert new contact!");
                }
            }
            else
            {
                Console.WriteLine("\nThe operation was canceled!");
            }
            
        }
    
    }
}
