using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleBank.model
{
    public class BankAccount : IBankAccount
    {
        //Atributos - Propiedades

        public string AccountNumber { get; private set; }

        public string OwnerName { get; set;}

        public decimal Balance { get; private set; }

        //Constructor
        public BankAccount(string ownerName, decimal initialBalance)
        {
            OwnerName = ownerName;

            Random random = new Random();
            this.AccountNumber = random.Next(10000000, 99999999).ToString();

            if(initialBalance > 0)
            {
                this.Balance = initialBalance;
            }
            else
            {
                this.Balance = 0;
            }

            Console.WriteLine($"Bank account created for {OwnerName} with account number {AccountNumber} and initial balance {Balance:C}.");
        }

        //Métodos (Implementando a interface IBankAccount)
        public void Deposit(decimal amount)
        {
            if(amount < 0)
            {
                throw new ArgumentException("Deposit amount must be positive.");
            }
            this.Balance += amount;
        }

        public bool Withdraw(decimal amount)
        {
            if(amount < 0)
            {
                throw new ArgumentException("Withdraw amount must be positive.");
            }

            if(amount > this.Balance)
            {
                return false;
            }

            this.Balance -= amount;
            return true;
        }
    }
}
