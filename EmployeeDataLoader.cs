namespace BankingApplication;

public static class EmployeeDataLoader{
    private static int NumItemsInRow = 5;

    public static List<Employee> Load(string employeeDataFilePath) {
        List<Employee> employeeDataList = new List<Employee>();

        try
        {
            using (StreamReader reader = new StreamReader(employeeDataFilePath))
            {
                int lineNumber = 0;
                while (!reader.EndOfStream)
                {
                    string line = reader.ReadLine()!;
                    lineNumber++;
                    if (lineNumber == 1) {
                        continue;
                    }

                    string[] values = line.Split(',')!;

                    if (values.Length != NumItemsInRow)
                    {
                        throw new Exception($"Row {lineNumber} contains {values.Length} values. It should contain {NumItemsInRow}.");
                    }
                    try
                    {
                        string username = values[0];
                        int password = Int32.Parse(values[1]);
                        string firstName = values[2];
                        string lastName = values[3];
                        EmployeeTitle title;
                        if (values[4].Contains(" ")) {
                            title = (EmployeeTitle)Enum.Parse(typeof(EmployeeTitle), values[4].Replace(" ", "_"));
                        } else {
                            title = (EmployeeTitle)Enum.Parse(typeof(EmployeeTitle), values[4]);
                        }
                        Employee employeeData = new Employee(username, password, firstName, lastName, title);
                        employeeDataList.Add(employeeData);
                    }
                    catch (FormatException e)
                    {
                        throw new Exception($"Row {lineNumber} contains invalid data. ({e.Message})");
                    }
                }
            }
        } catch (Exception e){
            throw new Exception($"Unable to open {employeeDataFilePath} ({e.Message}).");
        }

        return employeeDataList;
    }
}