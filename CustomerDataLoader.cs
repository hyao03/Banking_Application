namespace BankingApplication;

public static class CustomerDataLoader{
    private static int NumItemsInRow = 8;

    public static List<Customer> Load(string customerDataFilePath) {
        List<Customer> customerDataList = new List<Customer>();

        try
        {
            using (StreamReader reader = new StreamReader(customerDataFilePath))
            {
                int lineNumber = 0;
                while (!reader.EndOfStream)
                {
                    string line = reader.ReadLine()!;
                    lineNumber++;

                    string[] values = line.Split(',')!;

                    if (values.Length != NumItemsInRow)
                    {
                        throw new Exception($"Row {lineNumber} contains {values.Length} values. It should contain {NumItemsInRow}.");
                    }
                    try
                    {
                        long accountNumber = long.Parse(values[0]);
                        int pin = Int32.Parse(values[1]);
                        string firstName = values[2];
                        string lastName = values[3];
                        double balance = Double.Parse(values[4]);
                        AccountType accountType = (AccountType)Enum.Parse(typeof(AccountType), values[5]);
                        LoanType loanType = (LoanType)Enum.Parse(typeof(LoanType), values[6]);
                        double loanBalance = Double.Parse(values[7]);
                        Customer customerData = new Customer(accountNumber, pin, firstName, lastName, balance, accountType, loanType, loanBalance);
                        customerDataList.Add(customerData);
                    }
                    catch (FormatException e)
                    {
                        throw new Exception($"Row {lineNumber} contains invalid data. ({e.Message})");
                    }
                }
            }
        } catch (Exception e){
            throw new Exception($"Unable to open {customerDataFilePath} ({e.Message}).");
        }

        return customerDataList;
    }
}