using SimpleBank.model; // IMPORTANTE: Importa sua interface e classe
using System;
using System.Collections.Generic; // Para o Dicionário
using System.Globalization;
using System.Security.Principal;

namespace SimpleBank
{
    // A classe Program não precisa ser 'public' se for usada apenas neste projeto
    class Program
    {
        private static Dictionary<string, IBankAccount> accounts = new Dictionary<string, IBankAccount>();

        static void Main(string[] args)
        {
            // Define a cultura para "pt-BR" para formatar a moeda (R$)
            CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("pt-BR");
            CultureInfo.DefaultThreadCurrentUICulture = new CultureInfo("pt-BR");

            Console.WriteLine("Welcome to SimpleBank!");
            bool running = true;

            while (running)
            {
                Console.WriteLine("\n--- Main Menu ---");
                Console.WriteLine("1. Create New Account");
                Console.WriteLine("2. See Account Details");
                Console.WriteLine("3. List All Accounts");
                Console.WriteLine("4. Deposit");
                Console.WriteLine("5. Withdraw");
                Console.WriteLine("6. Exit");
                Console.Write("Choose option (1-6): ");

                string choice = Console.ReadLine();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            CreateAccount();
                            break;
                        case "2":
                            ViewAccountDetails();
                            break;
                        case "3":
                            ListAllAccounts();
                            break;
                        case "4":
                            Deposit();
                            break;
                        case "5":
                            Withdraw();
                            break;
                        case "6":
                            running = false;
                            Console.WriteLine("Thanks to use SimpleBank. Byee!");
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            Console.WriteLine("Invalid option. Try again.");
                            Console.ResetColor();
                            break;
                    }
                }
                catch (InvalidOperationException ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Operation error: {ex.Message}");
                    Console.ResetColor();
                }
                // Captura exceções de dados inválidos (ex: "Depósito negativo")
                catch (ArgumentException ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Argument Exception: {ex.Message}");
                    Console.ResetColor();
                }
                // Captura qualquer outro erro inesperado
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    Console.WriteLine($"Unexpected error: {ex.Message}");
                    Console.ResetColor();
                }

                if (running)
                {
                    Console.WriteLine("\nPress Enter to continue...");
                    Console.ReadLine();
                    Console.Clear(); // Limpa o console para o próximo loop
                }
            }
        } // <--- CORREÇÃO 1: O MÉTODO MAIN TERMINA AQUI (ANTES DOS MÉTODOS AUXILIARES)

        // --- MÉTODOS AUXILIARES ---
        // (Agora eles estão DENTRO da classe 'Program', mas FORA do método 'Main')

        private static void CreateAccount()
        {
            Console.Clear();
            Console.WriteLine("--- Create New Account ---");

            Console.Write("Owner Name: ");
            string ownerName = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(ownerName)) // 'IsNullOrWhiteSpace' é mais seguro que 'IsNullOrEmpty'
            {
                throw new ArgumentException("Owner name cannot be empty.");
            }

            Console.Write("Initial Deposit Amount: ");
            if (!(decimal.TryParse(Console.ReadLine(), out decimal initialDeposit)))
            {
                throw new ArgumentException("Invalid amount format.");
            }

            IBankAccount newAccount = new BankAccount(ownerName, initialDeposit);

            // CORREÇÃO 3: Casting não é necessário
            accounts.Add(newAccount.AccountNumber, newAccount);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\nAccount created with success!");
            Console.WriteLine($"Owner: {newAccount.OwnerName}");
            Console.WriteLine($"Account Number: {newAccount.AccountNumber}");
            Console.WriteLine($"Balance: {newAccount.Balance:C}"); // :C formata como moeda
            Console.ResetColor();
        }

        private static void ViewAccountDetails()
        {
            Console.Clear();
            Console.WriteLine("--- View Account Details ---");

            Console.Write("Enter Account Number: ");
            string accountNumber = Console.ReadLine();

            if (accounts.TryGetValue(accountNumber, out IBankAccount account))
            {
                
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"Owner: {account.OwnerName}");
                Console.WriteLine($"Number: {account.AccountNumber}");
                Console.WriteLine($"Balance: {account.Balance}");
                Console.ResetColor();
            }
            else
            {
                throw new InvalidOperationException("Account not found.");
            }
        }

        private static void ListAllAccounts()
        {
            Console.Clear();
            Console.WriteLine("--- List of All Accounts ---");
            if (accounts.Count == 0)
            {
                Console.WriteLine("No accounts found.");
                return;
            }

            Console.ForegroundColor = ConsoleColor.Cyan;
            // .Values pega apenas a lista de contas (IBankAccount)
            foreach (var account in accounts.Values)
            {
                // Usa o ToString() da classe
                Console.WriteLine($"Owner: {account.OwnerName} || Number: {account.AccountNumber}");
            }
            Console.ResetColor();
        }

        private static void Deposit()
        {
            Console.Clear();
            Console.WriteLine("--- Deposit ---");
            Console.Write("Enter Account Number: ");
            string accountNumber = Console.ReadLine();
            if (!accounts.TryGetValue(accountNumber, out IBankAccount account))
            {
                throw new InvalidOperationException("Account not found.");
            }
            Console.Write("Enter Deposit Amount: ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal amount))
            {
                throw new ArgumentException("Invalid amount format.");
            }

            // CORREÇÃO 2: Métodos em C# são PascalCase (Deposit)
            account.Deposit(amount);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Deposit successful! New Balance: {account.Balance:C}");
            Console.ResetColor();
        }

        private static void Withdraw()
        {
            Console.Clear();
            Console.WriteLine("--- Withdraw ---");
            Console.Write("Enter Account Number: ");
            string accountNumber = Console.ReadLine();
            if (!accounts.TryGetValue(accountNumber, out IBankAccount account))
            {
                throw new InvalidOperationException("Account not found.");
            }
            Console.Write("Enter Withdraw Amount: ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal amount))
            {
                throw new ArgumentException("Invalid amount format.");
            }

            // CORREÇÃO 2 & 3: Método é 'Withdraw' (PascalCase) e
            // nossa classe lança uma exceção em vez de retornar 'bool'
            // O 'try-catch' no Main vai lidar com o erro de "fundos insuficientes"
            account.Withdraw(amount);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Withdraw successful! New Balance: {account.Balance:C}");
            Console.ResetColor();
        }
    }
}

