using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContactsSolution
{
    internal class clsMainMenu : clsScreenHeader
    {
        enum enOption {enListContacts = 1, enFindContact = 2, enAddNew = 3, enUpdate = 4, enDelete = 5, enListCountries = 6};

        private static void _ListContactsScreen()
        {
            _ClearScreen();
            clsContactsListScreen.ShowContactsListScreen();
        }

        private static void _FindContactScreen()
        {
            _ClearScreen();
            clsFindContactScreen.ShowFindContactScreen();
        }

        private static void _AddNewContactScreen()
        {
            _ClearScreen();
            clsAddNewContactScreen.ShowAddNewContactScreen();
        }

        private static void _UpdateContactScreen()
        {
            _ClearScreen();
            clsUpdateContactScreen.ShowUpdateContactScreen();
        }

        private static void _DeleteContactScreen()
        {
            _ClearScreen();
            clsDeleteContactScreen.ShowDeleteContactScreen();
        }

        private static void _ListCountriesScreen()
        {
            _ClearScreen();
            clsCountriesListScreen.ShowCountriesListScreen();
        }

        private static void _ReturnToMainMenu()
        {
            Console.Write("\n\nPress any key to go back to Main Menu... ");
            Console.ReadKey();
        }

        private static void _ClearScreen()
        {
            Console.Clear();
        }

        private static enOption _ReadOption()
        {
            short op = 0;

            do
            {
                Console.Write("Enter an option from 1 to 6: ");

            }
            while ((!short.TryParse(Console.ReadLine(), out op)) || op < 1 || op > 6);

            return (enOption)op;
        }

        private static void _PerformOptions(enOption Option)
        {
            switch (Option)
            {
                case enOption.enListContacts:
                    {
                        _ListContactsScreen();
                        _ReturnToMainMenu();
                        ShowMainScreen();
                        break;
                    }
                case enOption.enFindContact:
                    {
                        _FindContactScreen();
                        _ReturnToMainMenu();
                        ShowMainScreen();
                        break;
                    }
                case enOption.enAddNew:
                    { 
                        _AddNewContactScreen();
                        _ReturnToMainMenu();
                        ShowMainScreen();
                        break;
                    }
                case enOption.enUpdate:
                    { 
                        _UpdateContactScreen();
                        _ReturnToMainMenu();
                        ShowMainScreen();
                        break;
                    }
                case enOption.enDelete:
                    {
                        _DeleteContactScreen();
                        _ReturnToMainMenu();
                        ShowMainScreen();
                        break;
                    }
                case enOption.enListCountries:
                    {
                        _ListCountriesScreen();
                        _ReturnToMainMenu();
                        ShowMainScreen();
                        break;
                    }
                default:
                    break;
            }
        }

        private static void _DrawMainMenu()
        {
            DrawHeader("   Main Menu");

            Console.WriteLine("---------------------------------");
            Console.WriteLine("[1]: Contacts List Screen.");
            Console.WriteLine("[2]: Find Contact Screen.");
            Console.WriteLine("[3]: Add New Contact Screen.");
            Console.WriteLine("[4]: Update Contact Screen.");
            Console.WriteLine("[5]: Delete Contact Screen.");
            Console.WriteLine("[6]: Countries List Screen.");
            Console.WriteLine("---------------------------------");

        }

        public static void ShowMainScreen()
        {
            _ClearScreen();
            _DrawMainMenu();
            _PerformOptions(_ReadOption());
        }

       // private 
    }
}
