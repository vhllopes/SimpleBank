using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleBank.model
{
    internal interface IBankAccount
    {
        // 1. Um AccountNumber que só podemos ler (get)
        string AccountNumber { get; }

        // 2. Um OwnerName que só podemos ler (get)
        string OwnerName { get; }

        // 3. Um Balance que só podemos ler (get)
        decimal Balance { get; } // <-- 'decimal' é o tipo correto para dinheiro em C#
        void Deposit(decimal amount);
        bool Withdraw(decimal amount);
    }
}
