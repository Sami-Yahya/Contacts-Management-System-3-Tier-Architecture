using ContactsBusinessLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContactsSolution
{
    internal class clsDeleteContactScreen : clsFindContactScreen
    {
        public static void ShowDeleteContactScreen()
        {
            DrawHeader(" Delete Contact");

            short ID = _ReadIDTo("delete");

            if (clsContact.isContactExist(ID))
            {
                clsContact DeletedContact = clsContact.Find(ID);
                _PrintContactInfo(DeletedContact);

                Console.Write("\nAre you sure you want to delete this contact? [Y/N]: ");
                string answer = Console.ReadLine();

                if (answer.ToUpper() == "Y")
                {
                    if (clsContact.DeleteContact(ID))
                        Console.WriteLine("\nContact deleted successfully.");
                    else
                        Console.WriteLine("\nFailed to delete contact!");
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
