namespace BankingApplication;

public class Employee : Person
{
    public string Username { get; set; }
    public int Password { get; set; }
    public EmployeeTitle Title { get; set; }

    public List<Employee> EmployeeList { get; set; }

    public Employee(string username, int password, string first_name, string last_name, EmployeeTitle title) : base(first_name, last_name)
    {
        Username = username;
        Password = password;
        Title = title;
        EmployeeList = new List<Employee>();
    }

    public void AdminPortal(List<Customer> customerList)
    {
        Console.WriteLine("\nSelect a report to review?\n");
        Console.WriteLine("1. Show Average Savings Account Balance");
        Console.WriteLine("2. Show Total Savings Account Balance");
        Console.WriteLine("3. Show Average Checking Account Balance");
        Console.WriteLine("4. Show Total Checking Account Balance");
        Console.WriteLine("5. Show Number of Accounts for each Account Type");
        Console.WriteLine("6. Show Number of Loans for each Loan Type");
        Console.WriteLine("7. Show Total Loan Balance for each Loan Type");
        Console.WriteLine("8. Show Average Loan Balance for each Loan Type");
        Console.WriteLine("9. Show All Employee Information");
        Console.WriteLine("10. Back to Main Menu");

        int option = 0;
        do
        {
            Console.WriteLine("\nSelect Option:");
            string? input = Console.ReadLine();
            if (!int.TryParse(input, out option) || option < 1 || option > 10)
            {
                Console.WriteLine("Invalid input: Please enter a number from range 1-10.");
            }
        } while (option < 1 || option > 10);

        switch (option)
        {
            case 1:
                AverageSavingsBalance(customerList);
                AdminPortal(customerList);
                break;
            case 2:
                TotalSavingsBalance(customerList);
                AdminPortal(customerList);
                break;
            case 3:
                AverageCheckingBalance(customerList);
                AdminPortal(customerList);
                break;
            case 4:
                TotalCheckingBalance(customerList);
                AdminPortal(customerList);
                break;
            case 5:
                AccountsPerAccountType(customerList);
                AdminPortal(customerList);
                break;
            case 6:
                LoansPerLoanType(customerList);
                AdminPortal(customerList);
                break;
            case 7:
                TotalLoanBalancePerLoanType(customerList);    
                AdminPortal(customerList);
                break;
            case 8:
                AverageLoanBalancePerLoanType(customerList);
                AdminPortal(customerList);
                break;
            case 9:
                GetInfo();
                AdminPortal(customerList);
                break;
            case 10:
                // Back to Main Menu
                break;
        }
    }

    //haven't verified these functions
    public void AverageSavingsBalance(List<Customer> customerList)
    {
        Console.WriteLine("-------------------------------");
        Console.WriteLine("Average Savings Account Balance");
        Console.WriteLine("-------------------------------");
        var averageSavingsBalance = customerList.Where(c => c.Account_type == AccountType.Savings).Average(c => c.Balance);
        Console.WriteLine($"Average Savings Account Balance: {averageSavingsBalance:C}");
    }

    public void TotalSavingsBalance(List<Customer> customerList)
    {
        Console.WriteLine("----------------------------");
        Console.WriteLine("Total Savings Account Balance");
        Console.WriteLine("----------------------------");
        var totalSavingsBalance = customerList.Where(c => c.Account_type == AccountType.Savings).Sum(c => c.Balance);
        Console.WriteLine($"Total Savings Account Balance: {totalSavingsBalance:C}");
    }
    public void AverageCheckingBalance(List<Customer> customerList)
    {
        Console.WriteLine("-------------------------------");
        Console.WriteLine("Average Checking Account Balance");
        Console.WriteLine("-------------------------------");
        var averageCheckingBalance = customerList.Where(c => c.Account_type == AccountType.Checking).Average(c => c.Balance);
        Console.WriteLine($"Average Checking Account Balance: {averageCheckingBalance:C}");
    }

    public void TotalCheckingBalance(List<Customer> customerList)
    {
        Console.WriteLine("----------------------------");
        Console.WriteLine("Total Checking Account Balance");
        Console.WriteLine("----------------------------");
        var totalCheckingBalance = customerList.Where(c => c.Account_type == AccountType.Checking).Sum(c => c.Balance);
        Console.WriteLine($"Total Checking Account Balance: {totalCheckingBalance:C}");
    }

    public void AccountsPerAccountType(List<Customer> customerList)
    {
        Console.WriteLine("-------------------------------------");
        Console.WriteLine("Number of Accounts for each Account Type");
        Console.WriteLine("-------------------------------------");
        var accountTypeCounts = customerList
            .GroupBy(c => c.Account_type)
            .Select(g => new { AccountType = g.Key, Count = g.Count() });

        foreach (var accountTypeCount in accountTypeCounts)
        {
            Console.WriteLine($"{accountTypeCount.AccountType}: {accountTypeCount.Count}");
        }
    }

    public void LoansPerLoanType(List<Customer> customerList)
    {
        Console.WriteLine("-------------------------------------");
        Console.WriteLine("Number of Loans for each Loan Type");
        Console.WriteLine("-------------------------------------");
        var loanTypeCounts = customerList
            .GroupBy(c => c.Loan_type)
            .Select(g => new { LoanType = g.Key, Count = g.Count() });

        foreach (var loanTypeCount in loanTypeCounts)
        {
            Console.WriteLine($"{loanTypeCount.LoanType}: {loanTypeCount.Count}");
        }
    }

    public void TotalLoanBalancePerLoanType(List<Customer> customerList)
    {
        Console.WriteLine("-------------------------------------");
        Console.WriteLine("Total Loan Balance for each Loan Type");
        Console.WriteLine("-------------------------------------");
        var totalLoanBalances = customerList
            .GroupBy(c => c.Loan_type)
            .Select(g => new { LoanType = g.Key, TotalBalance = g.Sum(c => c.Loan_balance) });

        foreach (var totalLoanBalance in totalLoanBalances)
        {
            Console.WriteLine($"{totalLoanBalance.LoanType}: {totalLoanBalance.TotalBalance:C}");
        }
    }

    public void AverageLoanBalancePerLoanType(List<Customer> customerList)
    {
        Console.WriteLine("-------------------------------------");
        Console.WriteLine("Average Loan Balance for each Loan Type");
        Console.WriteLine("-------------------------------------");
        var averageLoanBalances = customerList
            .GroupBy(c => c.Loan_type)
            .Select(g => new { LoanType = g.Key, AverageBalance = g.Average(c => c.Loan_balance) });

        foreach (var averageLoanBalance in averageLoanBalances)
        {
            Console.WriteLine($"{averageLoanBalance.LoanType}: {averageLoanBalance.AverageBalance:C}");
        }
    }

    public override void GetInfo()
    {
        Console.WriteLine("---------------");
        Console.WriteLine("Admin Info");
        Console.WriteLine("---------------");
        foreach (var employee in this.EmployeeList)
        {
            Console.WriteLine($"Name: {employee.GetFirstName()} {employee.GetLastName()} - Title: {employee.Title}");
        }
    }

}