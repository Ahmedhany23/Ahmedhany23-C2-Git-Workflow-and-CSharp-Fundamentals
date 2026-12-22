// Employee data
string employeeName = "Mona Adel";
decimal basicSalary = 8000;
decimal grossSales = 210000;
decimal returnedProducts = 6000;
decimal monthlyTarget = 120000;


// ========== VALIDATION ==========
bool isValid = true;
string errorMessage = "";

if (isValid)
{
// ========== CALCULATIONS ==========
   decimal netSales = grossSales - returnedProducts;

// ========== REPORT ==========
  Console.WriteLine(employeeName);
    Console.WriteLine(netSales);
}
else
{
 Console.WriteLine(errorMessage);
}