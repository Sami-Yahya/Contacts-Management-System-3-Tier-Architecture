using ContactsBusinessLayer;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContactsSolution
{
    internal class clsUpdateContactScreen : clsFindContactScreen
    {

        private static void _ReadContactInfoToUpdate(ref clsContact Contact)
        {
            string FirstName, LastName, Email, Phone, Address, ImagePath;
            int CountryID;
            DateTime DateOfBirth;

            Console.WriteLine("\n\nEnter -1 to skip:");

            do
            {
                Console.Write("Enter FirstName: ");
                FirstName = Console.ReadLine();
            }
            while (string.IsNullOrEmpty(FirstName));
            if (FirstName == "-1")
                FirstName = Contact.FirstName;

            do
            {
                Console.Write("Enter LastName: ");
                LastName = Console.ReadLine();
            }
            while (string.IsNullOrEmpty(LastName));
            if (LastName == "-1")
                LastName = Contact.LastName;

            do
            {
                Console.Write("Enter Email: ");
                Email = Console.ReadLine();
            }
            while (string.IsNullOrEmpty(Email));
            if (Email == "-1")
                Email = Contact.Email;

            do
            {
                Console.Write("Enter Phone: ");
                Phone = Console.ReadLine();
            }
            while (string.IsNullOrEmpty(Phone));
            if (Phone == "-1")
                Phone = Contact.Phone;

            do
            {
                Console.Write("Enter Address: ");
                Address = Console.ReadLine();
            }
            while (string.IsNullOrEmpty(Address));
            if (Address == "-1")
                Address = Contact.Address;

            //do
            //{
            //    Console.Write("Enter DateOfBirth: YY-MM-DD: ");
            //    DateOfBirth = Convert.ToDateTime(Console.ReadLine());
            //}
            //while (string.IsNullOrEmpty(DateOfBirth.ToString()));

            //string input;
            //do
            //{
            //    Console.Write("Enter DateOfBirth (dd-MM-yyyy): ");
            //    input = Console.ReadLine();

            //}
            //while (!DateTime.TryParseExact(input, "dd-MM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateOfBirth));

            do
            {
                Console.Write("Enter CountryID: [1-8]: ");
            }
            while ((!int.TryParse(Console.ReadLine(), out CountryID)) || CountryID < 1 || CountryID > 8 || string.IsNullOrEmpty(CountryID.ToString()));

            Console.Write("Enter ImagePath (Optional, enter '=' to skip): ");
            ImagePath = Console.ReadLine();
            if (ImagePath == "=" || string.IsNullOrEmpty(ImagePath))
                ImagePath = "";
            if (ImagePath == "-1")
                ImagePath = Contact.FirstName;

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

        public static void ShowUpdateContactScreen()
        {
            DrawHeader(" Update Contact");

            short ID = _ReadIDTo("update");

            if (clsContact.isContactExist(ID))
            {
                clsContact UpdatedContact = clsContact.Find(ID);
                _PrintContactInfo(UpdatedContact);

                _ReadContactInfoToUpdate(ref UpdatedContact);

                Console.WriteLine("Contact Card after update:");
                _PrintContactInfo(UpdatedContact);

                Console.Write("\nAre you sure you want to update this contact? [Y/N]: ");
                string answer = Console.ReadLine();

                if (answer.ToUpper() == "Y")
                {
                    if (UpdatedContact.Save())
                    {
                        Console.WriteLine("\nContact Updated Successfully.");
                    }
                    else
                    {
                        Console.WriteLine("\nFailed to update contact!");
                    }
                }
                else
                {
                    Console.WriteLine("\nThe operation was canceled!");
                }
            }
            else
            {
                Console.WriteLine($"Contact {ID} is not found!");
            }
        }

    }
}
