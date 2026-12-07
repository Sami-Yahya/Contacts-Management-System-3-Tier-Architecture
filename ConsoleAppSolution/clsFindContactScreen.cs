using ContactsBusinessLayer;
using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContactsSolution
{
    internal class clsFindContactScreen : clsScreenHeader
    {

        protected static short _ReadIDTo(string Message = "find")
        {
            short ID;
            do
            {
                Console.Write("Enter ID to " + Message + ": ");

            } while (!short.TryParse(Console.ReadLine(), out ID));

            return ID;
        }

        protected static void _PrintContactInfo(clsContact Contact)
        {
            Console.WriteLine("\nID: " + Contact.ID);
            Console.WriteLine("Name: " + Contact.FirstName + " " + Contact.LastName);
            Console.WriteLine("Email: " + Contact.Email);
            Console.WriteLine("Phone: " + Contact.Phone);
            Console.WriteLine("Address: " + Contact.Address);
            Console.WriteLine("DateOfBirth: " + Contact.DateOfBirth);
            Console.WriteLine("CountryID: " + Contact.CountryID);
            Console.WriteLine("ImagePath: " + Contact.ImagePath);
        }

        private static void _FindAgain()
        {
            Console.Write("\n\nDo you want to find again? [Y/N]: ");
            string answer = Console.ReadLine();

            if (answer.ToUpper() == "Y")
            {
                ShowFindContactScreen();
            }
        }

        public static void ShowFindContactScreen()
        {
            Console.Clear();
            DrawHeader("  Find Contact");

            short ID = _ReadIDTo("find");
            clsContact FoundContact = clsContact.Find(ID);

            if (FoundContact != null)
            {
                _PrintContactInfo(FoundContact);
            }
            else
            {
                Console.WriteLine($"Contact {ID} is not found");
            }

            _FindAgain();
        }
    
    }
}
