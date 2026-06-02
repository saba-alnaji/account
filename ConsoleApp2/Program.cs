namespace ConsoleApp2
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Account account = new Account()
            {
                Id = 1,
                Name = "saba",
                Address = "Tulkarem",
                Balance = 200,
                PhoneNumber = "0592403435",
                Password = "1234",
                DOB = new DateOnly(2004, 10, 20),
            };
            do
            {
                #region List
                Console.WriteLine("1- Get Balance");
                Console.WriteLine("2- Deposit");
                Console.WriteLine("3- Withdraw");
                Console.WriteLine("4- Transfer Money");
                #endregion
                Console.WriteLine("Enter input: ");

                int choice = int.Parse(Console.ReadLine()!);

                switch (choice)
                {
                    case 1:
                        Console.WriteLine(account.GetBalance());
                        break;

                    case 2:
                        {
                            Console.WriteLine("Enter your password: ");
                            string password = Console.ReadLine()!;

                            if (account.CheckPassword(password))
                            {
                                Console.WriteLine("Amount:");
                                double amount = double.Parse(Console.ReadLine()!);

                                if (!account.Deposit(amount))
                                {
                                    Console.WriteLine("Invalid deposit");
                                }
                            }
                            else
                            {
                                Console.WriteLine("Invalid password");
                            }

                            break;
                        }

                    case 3:
                        {
                            Console.WriteLine("Enter your password: ");
                            string password = Console.ReadLine()!;

                            if (account.CheckPassword(password))
                            {
                                Console.WriteLine("Amount:");
                                double amount = double.Parse(Console.ReadLine()!);

                                if (!account.Withdrow(amount))
                                {
                                    Console.WriteLine("Invalid withdraw");
                                }
                            }
                            else
                            {
                                Console.WriteLine("Invalid password");
                            }

                            break;
                        }
                }

            } while (true);




        }
    }
}
