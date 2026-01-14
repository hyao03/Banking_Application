namespace BankingApplication;

public class Customer : Person
{
    public long Account_number {get; set;}
    public int PIN {get; set;}
    public double Balance {get; set;}
    public AccountType Account_type {get; set;}
    public LoanType Loan_type {get; set;}
    public double Loan_balance {get; set;}

    public Customer(long account_number, int pin, string first_name, string last_name, double balance, AccountType account_type, LoanType loan_type, double loan_balance) : base(first_name, last_name)
    {
        Account_number = account_number;
        PIN = pin;
        Balance = balance;
        Account_type = account_type;
        Loan_type = loan_type;
        Loan_balance = loan_balance;
    }

    public void AccountServices(List<Customer> customerList, string customerDataFilePath)
    {
        Console.WriteLine("-----------------");
        Console.WriteLine("ACCOUNT SERVICES");
        Console.WriteLine("-----------------");
        Console.WriteLine("\nWhat would you like to do?\n");
        Console.WriteLine("1. Make a Withdrawal");
        Console.WriteLine("2. Make a Deposit");
        Console.WriteLine("3. Transfer Funds to another user Account");
        Console.WriteLine("4. Make Loan Payment");
        Console.WriteLine("5. Customer Balance Inquiry");
        Console.WriteLine("6. Back to Main Menu");

        string input;
        do
        {
            Console.WriteLine("\nSelect Option:");
            input = Console.ReadLine()!;
            if (input != "1" && input != "2" && input != "3" && input != "4" && input != "5" && input != "6")
            {
                Console.WriteLine("Invalid input: Please enter 1, 2, 3, 4, 5, or 6.");
            }
        } while (input != "1" && input != "2" && input != "3" && input != "4" && input != "5" && input != "6");
        
        switch (input)
        {
            case "1":
                // Make a Withdrawal
                MakeWithdrawal();
                AccountServices(customerList, customerDataFilePath);
                break;
            case "2":
                // Make a Deposit
                MakeDeposit();
                AccountServices(customerList, customerDataFilePath);
                break;
            case "3":
                // Transfer funds to another user Account
                TransferFunds(customerList);
                AccountServices(customerList, customerDataFilePath);
                break;
            case "4":
                // Make Loan Payment
                MakeLoanPayment();
                AccountServices(customerList, customerDataFilePath);
                break;
            case "5":
                // Customer Balance Inquiry
                GetInfo();
                AccountServices(customerList, customerDataFilePath);
                break;
            case "6":
                // Back to Main Menu
                UpdateCustomerData(customerList, this);
                try
                {
                    using(StreamWriter customerDataWriter = new StreamWriter(customerDataFilePath)){
                        foreach (var customer in customerList)
                        {
                            customerDataWriter.WriteLine($"{customer.Account_number},{customer.PIN},{customer.First_name},{customer.Last_name},{customer.Balance},{customer.Account_type},{customer.Loan_type},{customer.Loan_balance}");
                        }
                    }
                } catch (Exception e) {
                    Console.WriteLine(e.Message);
                    Environment.Exit(3);
                }
                Console.WriteLine("Your Account Information has been updated!");
                break;
        }
    }

    public void MakeWithdrawal()
    {
        Console.WriteLine("How much would you like to withdraw?");

        string? input = Console.ReadLine();
        if (double.TryParse(input, out double amount))
        {
            if (amount <= 0)
            {
                Console.WriteLine("Withdrawal failed: Withdrawal amount must be greater than zero.");
                return;
            }
            if (amount > Balance)
            {
                Console.WriteLine("Withdrawal failed: You do not have enough balance to make this withdrawal.");
                return;
            }
            Balance -= amount;
            Console.WriteLine($"Withdrawal successful! Your new balance is: {Balance:C2}");
        }
        else
        {
            Console.WriteLine("Withdrawal failed: Input must be numeric.");
        }
    }

    public void MakeDeposit()
    {
        Console.WriteLine("How much would you like to deposit?");

        string? input = Console.ReadLine();
        if (double.TryParse(input, out double amount))
        {
            if (amount <= 0)
            {
                Console.WriteLine("Deposit failed: Deposit amount must be greater than zero.");
                return;
            }
            Balance += amount;
            Console.WriteLine($"Deposit successful! Your new balance is: {Balance:C2}");
        }
        else
        {
            Console.WriteLine("Deposit failed: Input must be numeric.");
        }
    }

    public void TransferFunds(List<Customer> customerList)
    {
        Console.WriteLine("Enter the Account Number of the recipient:");
        string? recipient = Console.ReadLine();
        long recipientAccountNumber;
        if (String.IsNullOrWhiteSpace(recipient) || !long.TryParse(recipient, out recipientAccountNumber) || recipient.Length != 16)
        {
            Console.WriteLine("Transfer failed: You must enter a valid account number.");
            return;
        }
        Customer? foundRecipient = customerList.FirstOrDefault(c => c.Account_number == recipientAccountNumber);
        if (foundRecipient == null)
        {
            Console.WriteLine("Transfer failed: Recipient account number not found.");
            return;
        }

        Console.WriteLine("Enter the amount to transfer:");
        string? inputAmount = Console.ReadLine();

        if (double.TryParse(inputAmount, out double amount))
        {
            if (amount <= 0)
            {
                Console.WriteLine("Transfer failed: Withdrawal amount must be greater than zero.");
                return;
            }
            if (amount > Balance)
            {
                Console.WriteLine("Transfer failed: You do not have enough balance to make this transfer.");
                return;
            }
            Balance -= amount;
            foundRecipient.Balance += amount;
            UpdateCustomerData(customerList, foundRecipient);
            Console.WriteLine($"Transfer successful! Your new balance is: {Balance:C2}");
        }
        else
        {
            Console.WriteLine("Transfer failed: Transfer amount must be numeric.");
        }
    }

    public void MakeLoanPayment()
    {
        if (Loan_balance <= 0)
        {
            Console.WriteLine("You do not have a loan balance to pay.");
            return;
        }
        Console.WriteLine("How much will you be paying today?");
        string? input = Console.ReadLine();
        if (double.TryParse(input, out double payment))
        {
            if (payment <= 0)
            {
                Console.WriteLine("Payment failed: Payment amount must be greater than zero.");
                return;
            }
            if (payment > Balance)
            {
                Console.WriteLine($"Payment failed: Insufficient funds in {Account_type} account.");
                return;
            }
            if (payment > Loan_balance)
            {
                Console.WriteLine("Payment failed: Payment amount exceeds loan balance.");
                return;
            }
            Balance -= payment;
            Loan_balance -= payment;
            Console.WriteLine($"Loan payment successful! Your new loan balance is: {Loan_balance:C2}");
        }
        else
        {
            Console.WriteLine("Payment failed: Input must be numeric.");
        }
    }

    public override void GetInfo()
    {
        Console.WriteLine($"-----ACCOUNT #{Account_number} BALANCE INQUIRY-----");
        Console.WriteLine($"Name: {First_name} {Last_name}");
        Console.WriteLine($"{Account_type} Account Balance: {Balance:C2}");
        Console.WriteLine($"{Loan_type} Loan Balance: {Loan_balance:C2}\n");
    }

    public void UpdateCustomerData(List<Customer> customers, Customer updatedCustomer)
    {
        var customer = customers.FirstOrDefault(c => c.Account_number == updatedCustomer.Account_number);

        if (customer != null)
        {
            customer.Balance = updatedCustomer.Balance;
            customer.Loan_balance = updatedCustomer.Loan_balance;
        }
    }
}