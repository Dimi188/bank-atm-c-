using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace PrjConCsBANKATM
{
    internal class Program
    {
       
        struct AccInfo
        {
            public string Number;
            public string Name;
            public string PIN;
            public decimal Balance;
        }

        static AccInfo[] tabAccInfo = new AccInfo[200];

        
        static void Main(string[] args)
        {
            bool finish = false;
            while (finish == false)
            {
                string account, pin;
                Int16 nbClient, choice, acct = 0;

                StreamReader myfile = new StreamReader("ATMACC.txt");
                Int16 i = 0;
                while (myfile.EndOfStream == false)
                {
                    tabAccInfo[i].Number = myfile.ReadLine();
                    tabAccInfo[i].Name = myfile.ReadLine();
                    tabAccInfo[i].PIN = myfile.ReadLine();
                    tabAccInfo[i].Balance = Convert.ToDecimal(myfile.ReadLine());
                    i++;
                }
                myfile.Close();
                nbClient = i;

                Console.Clear();
                DisplayTitles("banque royale", "Guichet Automatique Bancaire");
                account = ReadAccountnb();
                bool found = false;
                for(i = 0; i < nbClient; i++)
                {
                    if(account == tabAccInfo[i].Number)
                    {
                        found = true;
                        acct = i;
                    }
                }

                if(found == true)
                {
                    Int16 att = 1;
                    Console.WriteLine("\n\tBienvenue " + tabAccInfo[acct].Name);
                    Console.Write("Entrez votre nip : ");
                    pin = Console.ReadLine();

                    while (pin != tabAccInfo[acct].PIN && att < 3)
                    {
                        Console.Write("Entrez votre nip : ");
                        pin = Console.ReadLine();
                        att++;
                    }

                    if(pin == tabAccInfo[acct].PIN && att <= 3)
                    {
                        Console.WriteLine("\nChoisir votre transaction");
                        Console.WriteLine("\t1 - Pour Deposer ");
                        Console.WriteLine("\t2 - Pour Retirer ");
                        Console.WriteLine("\t3 - Pour Consulter ");

                        do
                        {
                            Console.Write("Entrez  votre choix (1-3) : ");
                            choice = Convert.ToInt16(Console.ReadLine());
                        } while (!(choice == 1 || choice == 2 || choice == 3));

                        switch (choice)
                        {
                            case 1:
                                decimal deposit;
                                Console.Write("\nEntrez le montant a depose : ");
                                deposit = Convert.ToDecimal(Console.ReadLine());
                                if (deposit >= 2 && deposit <= 20000)
                                {
                                    tabAccInfo[acct].Balance += deposit;
                                    OverwriteTextFile(nbClient);
                                    DisplayInfo(acct);
                                }
                                else
                                {
                                    Console.WriteLine("\nErreur, cette somme doit etre entre 2$ et 20 000$ ");
                                    Console.Write("Appuyez sur une touche pour continuer...");
                                    Console.ReadKey();
                                }
                                break;
                            case 2:
                                decimal withdraw;
                                Console.Write("\nEntrez le montant a retirer : ");
                                withdraw = Convert.ToDecimal(Console.ReadLine());
                                if (withdraw < 20)
                                {
                                    Console.WriteLine("\nErreur, le montant minimum a retirer est de 20 $");
                                    Console.Write("Appuyez surune touche pour continuer...");
                                    Console.ReadKey();
                                }
                                else if ((withdraw % 20) != 0)
                                {
                                    Console.WriteLine("\nErreur le montant doit etre un multiple de 20");
                                    Console.Write("Appuyez surune touche pour continuer...");
                                    Console.ReadKey();
                                }
                                else if (withdraw > 500)
                                {
                                    Console.WriteLine("\nErreur, le montant maximum par retrait est de 500$");
                                    Console.Write("Appuyez surune touche pour continuer...");
                                    Console.ReadKey();
                                }
                                else if(withdraw > tabAccInfo[acct].Balance)
                                {
                                    Console.WriteLine("\nErreur, le montantdoit etre inferieur au solde de compte");
                                    Console.Write("Appuyez surune touche pour continuer...");
                                    Console.ReadKey();
                                }
                                else
                                {
                                    tabAccInfo[acct].Balance -= withdraw;
                                    OverwriteTextFile(nbClient);
                                    DisplayInfo(acct);
                                }
                                break;
                            case 3:
                                DisplayInfo(acct);
                                break;

                                
                        }
                       
                    }
                    else
                    {
                        Console.WriteLine("\nErreur, mauvais pin");
                        Console.Write("Appuyez surune touche pour continuer...");
                        Console.ReadKey();
                    }



                }

                else
                {
                    Console.WriteLine("\nErreur, compte non trouver");
                    Console.Write("Appuyez surune touche pour continuer...");
                    Console.ReadKey();
                }








            }
            
           

        }


        public static void DisplayTitles(string title, string subtitle)
        {
            Console.WriteLine("\t\t" + title.ToUpper());
            Console.Write("\t\t");
            for(Int16 i = 1; i <= title.Length; i++)
            {
                Console.Write("-");
            }
            Console.WriteLine("\n\t" + subtitle);
            Console.Write("\t");
            for(Int16 i = 1; i <= subtitle.Length; i++)
            {
                Console.Write("-");
            }
            Console.WriteLine("\n");


        }

        public static string ReadAccountnb()
        {
            string accnb;
            Console.Write("Entrez votre numero de compte : ");
            accnb = Console.ReadLine();
            return accnb;
              
        }

        public static void DisplayInfo(Int16 accnb)
        {
            Console.WriteLine("\nLes infos du compte");
            Console.WriteLine("\tNumero : " + tabAccInfo[accnb].Number);
            Console.WriteLine("\tClient : " + tabAccInfo[accnb].Name);
            Console.WriteLine("\tPIN : " + tabAccInfo[accnb].PIN);
            Console.WriteLine("\tSolde : " + tabAccInfo[accnb].Balance);
            Console.WriteLine("\n--- la transaction a reussi --");
            Console.WriteLine("\nMerci d'avoir utiliser nos services");
            Console.Write("Appuyez surune touche pour continuer...");
            Console.ReadKey();
        }

        public static void OverwriteTextFile(Int16 clients)
        {
            StreamWriter myfile = new StreamWriter("ATMACC.txt");
            for(Int16 i = 0; i < clients; i++)
            {
                myfile.WriteLine(tabAccInfo[i].Number);
                myfile.WriteLine(tabAccInfo[i].Name);
                myfile.WriteLine(tabAccInfo[i].PIN);
                myfile.WriteLine(tabAccInfo[i].Balance);
            }
            myfile.Close();
        }







    }
}
