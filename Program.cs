namespace BankingApplication;

class Program
{
    static void Main(string[] args)
    {
        // Load customer data from CSV file
        string customerDataFilePath = "customer_data.csv";
        List<Customer> customerList = null!;
        try
        {
            customerList = CustomerDataLoader.Load(customerDataFilePath);
        } catch (Exception e) {
            Console.WriteLine(e.Message);
            Environment.Exit(2);
        }

        //Load employee data from CSV file
        string employeeDataFilePath = "employee_data.csv";
        List<Employee> employeeList = null!;
        try
        {
            employeeList = EmployeeDataLoader.Load(employeeDataFilePath);
        } catch (Exception e) {
            Console.WriteLine(e.Message);
            Environment.Exit(2);
        }

        // Display main menu
        MainMenu(customerList, employeeList, customerDataFilePath);
    }

    public static void MainMenu(List<Customer> customerList, List<Employee> employeeList, string customerDataFilePath)
    {
        Console.WriteLine("-----------------");
        Console.WriteLine("MAIN MENU");
        Console.WriteLine("-----------------");
        Console.WriteLine("1. Account Login");
        Console.WriteLine("2. Create Account");
        Console.WriteLine("3. Administrator Login");
        Console.WriteLine("4. Quit");
        string input;
        do
        {
            Console.WriteLine("\nSelect Option:");
            input = Console.ReadLine()!;
            if (input != "1" && input != "2" && input != "3" && input != "4")
            {
                Console.WriteLine("Invalid input: Please enter 1, 2, 3, or 4.");
            }
        } while (input != "1" && input != "2" && input != "3" && input != "4");
        
        switch (input)
        {
            case "1":
                // User Login
                UserLogin(customerList, customerDataFilePath);
                MainMenu(customerList, employeeList, customerDataFilePath);
                break;
            case "2":
                // Create Account
                CreateAccount(customerList, customerDataFilePath);
                MainMenu(customerList, employeeList, customerDataFilePath);
                break;
            case "3":
                // Administrator Login
                AdminLogin(customerList, employeeList);
                MainMenu(customerList, employeeList, customerDataFilePath);
                break;
            case "4":
                // Quit
                Console.WriteLine("Goodbye! :-)");
                break;
        }
    }
    public static void UserLogin(List<Customer> customerList, string customerDataFilePath)
    {
        Console.WriteLine("-----------------");
        Console.WriteLine("USER LOGIN");
        Console.WriteLine("-----------------");
        bool invalidAccountNumber = true;
        bool invalidPIN = true;
        Customer? foundCustomer = null!;
        int pin;

        // Prompt user for valid account numer
        do
        {
            Console.WriteLine("\nEnter your Account Number:");
            string? accountNumberInput = Console.ReadLine();
            if (!String.IsNullOrWhiteSpace(accountNumberInput) && long.TryParse(accountNumberInput, out long accountNumber) && accountNumberInput.Length == 16)
            {
                //use LINQ to find account number in customer list
                foundCustomer = customerList.FirstOrDefault(c => c.Account_number == accountNumber);
                if (foundCustomer != null)
                {
                    invalidAccountNumber = false;
                }
                else
                {
                    Console.WriteLine("ERROR: Account number not found.");
                    continue;
                }
            }
            else
            {
                Console.WriteLine("ERROR: You must enter a valid account number.");
            }
        } while (invalidAccountNumber);

        // Prompt user for valid PIN
        do
        {
            Console.WriteLine("\nEnter your PIN:");
            string pinInput = Console.ReadLine()!;
            if (!String.IsNullOrWhiteSpace(pinInput) && int.TryParse(pinInput, out pin) && pinInput.Length == 4)
            {
                if (foundCustomer.PIN == pin)
                {
                    invalidPIN = false;
                } else
                {
                    Console.WriteLine("ERROR: Incorrect PIN for the given account number.");
                    continue;
                }
                invalidPIN = false;
            } else
            {
                Console.WriteLine("ERROR: You must enter a valid PIN.");
            }
        } while (invalidPIN);

        Console.WriteLine($"\nWelcome back {foundCustomer.GetFirstName()} {foundCustomer.GetLastName()}. How can we help you today?\n");
        foundCustomer.AccountServices(customerList, customerDataFilePath);
    }
    public static void CreateAccount(List<Customer> customerList, string customerDataFilePath)
    {
        // Implementation for creating a new account
        Console.WriteLine("-----------------");
        Console.WriteLine("CREATE ACCOUNT");
        Console.WriteLine("-----------------\n");
        Console.WriteLine("Enter your first name:");
        string? firstName = Console.ReadLine();
        if (String.IsNullOrWhiteSpace(firstName))
        {
            Console.WriteLine("Account creation failed: First name cannot be empty.");
            return;
        }
        Console.WriteLine("Enter your last name:");
        string? lastName = Console.ReadLine();
        if (String.IsNullOrWhiteSpace(lastName))
        {
            Console.WriteLine("Account creation failed: Last name cannot be empty.");
            return;
        }
        Console.WriteLine("Select a PIN (4 digits):");
        string? pinInput = Console.ReadLine();
        if (String.IsNullOrWhiteSpace(pinInput) || pinInput.Length != 4 || !int.TryParse(pinInput, out int pin))
        {
            Console.WriteLine("Account creation failed: PIN must be 4 digits.");
            return;
        }
        Console.WriteLine("What type of account do you want to open?");
        Console.WriteLine("1. Savings");
        Console.WriteLine("2. Checking");
        Console.WriteLine("\nSelect Option:");
        string? accountType = Console.ReadLine();
        if (String.IsNullOrWhiteSpace(accountType) || (accountType != "1" && accountType != "2"))
        {
            Console.WriteLine("Account creation failed: Input must be 1 or 2.");
            return;
        }

        // Successfully create new account
        Customer newCustomer = new Customer(
            account_number: GenerateNewAccountNumber(customerList),
            pin: pin,
            first_name: firstName!,
            last_name: lastName!,
            balance: 100.0,
            account_type: accountType == "1" ? AccountType.Savings : AccountType.Checking,
            loan_type: LoanType.None,
            loan_balance: 0.0
        );
        customerList.Add(newCustomer);
        try
        {
            using(StreamWriter customerDataWriter = File.AppendText(customerDataFilePath)){
                customerDataWriter.WriteLine($"{newCustomer.Account_number},{newCustomer.PIN},{newCustomer.GetFirstName()},{newCustomer.GetLastName()},{newCustomer.Balance},{newCustomer.Account_type},{newCustomer.Loan_type},{newCustomer.Loan_balance}");
            }
        } catch (Exception e) {
            Console.WriteLine(e.Message);
            Environment.Exit(3);
        }
        
        Console.WriteLine($"Congratulations {firstName} {lastName}! Your account is open with an initial deposit of $100");
        Console.WriteLine($"Your new account number is: {newCustomer.Account_number}. Please log in to access account services.");
    }

    public static long GenerateNewAccountNumber(List<Customer> customerList)
    {
        Random rand = new Random();
        long newAccountNumber;
        bool isUnique;
        do
        {
            newAccountNumber = 183977 * 10000000000L + rand.Next(0, 1000000) * 10000L + rand.Next(0, 10000);
            isUnique = !customerList.Any(c => c.Account_number == newAccountNumber);
        } while (!isUnique);
        return newAccountNumber;
    }
    public static void AdminLogin(List<Customer> customerList, List<Employee> employeeList)
    {
        Console.WriteLine("-----------------");
        Console.WriteLine("ADMIN LOGIN");
        Console.WriteLine("-----------------");

        bool invalidUsername = true;
        bool invalidPassword = true;
        Employee? foundEmployee = null!;

        //Prompt user for valid username
        do
        {
            Console.WriteLine("\nEnter employee username:");
            string? username = Console.ReadLine();
            if (!String.IsNullOrWhiteSpace(username))
            {
                //use LINQ to find account number in customer list
                foundEmployee = employeeList.FirstOrDefault(c => c.Username == username);
                if (foundEmployee != null)
                {
                    invalidUsername = false;
                }
                else
                {
                    Console.WriteLine("Admin Login failed: Account not found.");
                    continue;
                }
            }
            else
            {
                Console.WriteLine("ERROR: You must enter a valid username.");
            }
        } while (invalidUsername);

        //Prompt user for valid password
        do
        {
            Console.WriteLine("\nEnter employee password:");
            string? passwordInput = Console.ReadLine();
            if (!String.IsNullOrWhiteSpace(passwordInput) && int.TryParse(passwordInput, out int password))
            {
                if (foundEmployee.Password == password)
                {
                    invalidPassword = false;
                }
                else
                {
                    Console.WriteLine("Admin Login failed: Incorrect password.");
                    continue;
                }
            }
            else
            {
                Console.WriteLine("ERROR: You must enter a valid password.");
            }
        } while (invalidPassword);

        foundEmployee.EmployeeList = employeeList;

        Console.WriteLine($"\nWelcome to the Admin Portal {foundEmployee.GetFirstName()}");
        foundEmployee.AdminPortal(customerList);
    }
}
