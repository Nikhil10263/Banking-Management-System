using System;

namespace BankingManagementSystem
{
    public class BankAccount
    {
        protected double balance=100000;
        protected string accNum="HCL10263";

        public virtual void CalculateInterest()
        {
            double interest=balance*0.03;
            Console.WriteLine($"Bank Account Interest (3%): {interest}");
        }

        public static void BankPolicy()
        {
            Console.WriteLine("BankAccount Policy: Minimum balance of ₹1,000 required.");
        }

        public void AccountNumber()
        {
            Console.WriteLine($"Account Number: {accNum}");
        }

        private void CalculateServiceCharge()
        {
            Console.WriteLine("BankAccount Service Charge: ₹150");
        }

        public void ShowParentServiceCharge()
        {
            CalculateServiceCharge();
        }
    }

    //Child class
    public class SavingsAccount:BankAccount
    {
        public override void CalculateInterest()
        {
            double interest=balance*0.05;
            Console.WriteLine($"Bank Account Interest (5%): {interest}");
        }

        public new static void BankPolicy()
        {
            Console.WriteLine("SavingsAccount Policy: Free ATM withdrawals up to 5 times a month.");
        }

        private void CalculateServiceCharge()
        {
            Console.WriteLine("SavingsAccount Service Charge: ₹50");
        }

        public void ShowChildServiceCharge()
        {
            CalculateServiceCharge();
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            BankAccount account=new SavingsAccount();

            account.CalculateInterest();

            BankAccount.BankPolicy();
            SavingsAccount.BankPolicy();

            account.AccountNumber();

            account.ShowParentServiceCharge();
            
            SavingsAccount savings = new SavingsAccount();
            savings.ShowChildServiceCharge();
        }

    }
}


// 1. Parent Reference Referring to a Child Object (BankAccount account = new SavingsAccount();)

// • CalculateInterest(): Executes the SavingsAccount (child) version. Because the method is marked virtual in the parent and override in the child, C# uses runtime polymorphism (dynamic dispatch) to check the actual object type in memory (SavingsAccount) and runs its method.
// • BankPolicy(): In C#, static methods belong to the class itself, not an object instance, so they cannot be called through an object reference (account.BankPolicy() causes a compiler error). When called via the class name (BankAccount.BankPolicy()), it executes the BankAccount (parent) version because static methods are resolved at compile time (early binding).

// 2. Trying to Override AccountNumber()

// • What happens: A compile-time error occurs (CS0506: cannot override inherited member because it is not marked virtual, abstract, or override).
// • Why: In C#, methods are non-virtual ("final") by default. Unless a parent method is explicitly marked virtual, the compiler locks its implementation so child classes cannot alter core, unchangeable behaviors like an account number. (Note: If AccountNumber() were overriding a grandparent method, you would use public sealed override void AccountNumber() to achieve the exact equivalent of Java's final).

// 3. Defining CalculateServiceCharge() in SavingsAccount

// • Answer: It is creating a completely separate method, not overriding the parent's method.
// • Justification: private members are strictly scoped to the class they are declared in and are invisible to child classes. Because SavingsAccount cannot see BankAccount.CalculateServiceCharge(), defining a method with the same name in SavingsAccount simply creates a brand-new, independent method.

// 4. Polymorphism Support Summary


// Method	Supports Runtime Polymorphism?	Binding Type & Reason
// CalculateInterest()	Yes	Dynamic (Late) Binding: Marked virtual/override; resolved at runtime based on the actual object type.
// BankPolicy()	No	Static (Early) Binding: static methods belong to the class type, not object instances.
// AccountNumber()	No	Static (Early) Binding: Non-virtual ("final") methods cannot be overridden.
// CalculateServiceCharge()	No	Static (Early) Binding: private methods are not inherited and cannot be overridden.


// 5. Accessing SavingsAccount Through a BankAccount Reference

// When you use a BankAccount reference (BankAccount acc = new SavingsAccount();), your access is restricted to the contract (members) defined in BankAccount:
// • Overridden methods: Calling acc.CalculateInterest() executes the specialized SavingsAccount logic.
// • Inherited methods: Calling acc.AccountNumber() executes the standard BankAccount logic.
// • Child-only methods: Any new methods unique to SavingsAccount (like ShowChildServiceCharge()) are hidden and inaccessible unless you explicitly cast the reference back to (SavingsAccount)acc.


// 1. BankAccount Reference vs. SavingsAccount Reference

// In C#, the reference type (left side) determines what methods you are allowed to call, while the actual object type in memory (right side) determines which overridden implementation runs.

// Feature / Behavior	BankAccount acc = new SavingsAccount(); (Upcasting / Parent Reference)	SavingsAccount acc = new SavingsAccount(); (Child Reference)
// Overridden Methods (CalculateInterest())	Runs SavingsAccount version. Even though the reference is BankAccount, C# checks the actual object at runtime and runs the child's override.	Runs SavingsAccount version. Directly calls the child's overridden implementation.
// Inherited Non-Virtual Methods (AccountNumber())	Runs BankAccount version. Executes the base class implementation.	Runs BankAccount version. Inherited directly from the parent class.
// Static Methods (BankPolicy())	Cannot be called on the reference (acc.BankPolicy() gives a compiler error). Must be called via BankAccount.BankPolicy(), which runs the parent version.	Cannot be called on the reference (acc.BankPolicy() gives a compiler error). Must be called via SavingsAccount.BankPolicy(), which runs the child version.
// Child-Only Members (e.g., ShowChildServiceCharge())	Inaccessible (Compile Error). The compiler only looks at the BankAccount blueprint, hiding anything unique to SavingsAccount unless you cast it (((SavingsAccount)acc)).	Fully Accessible. You have access to every public member in both BankAccount and SavingsAccount.

// • Why use a BankAccount reference at all? It enables polymorphic collections. For example, a bank can store SavingsAccount, CurrentAccount, and LoanAccount objects together inside a single List<BankAccount> and call account.CalculateInterest() on all of them in a loop.

// 2. Which Methods Support Runtime Polymorphism?

// Runtime polymorphism (dynamic dispatch) only works when a method is marked virtual (or abstract) in the parent class and override in the child class.
// • Supports Runtime Polymorphism:
// 	• CalculateInterest(): Marked virtual in BankAccount and override in SavingsAccount. The CLR resolves which version to execute at runtime based on the actual object type (SavingsAccount).
// • Does NOT Support Runtime Polymorphism:
// 	• BankPolicy(): Marked static. Static methods belong to the class type rather than an object instance, so they are resolved at compile time (early binding).
// 	• AccountNumber(): Non-virtual ("final") method. Because it cannot be overridden, there is only one implementation to resolve at compile time.
// 	• CalculateServiceCharge(): Marked private. Private methods are invisible to child classes, cannot be inherited or overridden, and are bound strictly to their declaring class at compile time.
