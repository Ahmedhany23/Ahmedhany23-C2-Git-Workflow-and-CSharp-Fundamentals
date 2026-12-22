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
  decimal achievement = netSales / monthlyTarget * 100;


  decimal commissionRate = 0;

  if (achievement >= 150)
  {
    commissionRate = 0.08m;
  }
  else if (achievement >= 100)
  {
    commissionRate = 0.05m;
  }
  else if (achievement >= 50)
  {
    commissionRate = 0.02m;
  }

  decimal originalCommission = netSales * commissionRate;

  // ========== REPORT ==========
  Console.WriteLine(employeeName);
  Console.WriteLine(netSales);
  Console.WriteLine(achievement);
  Console.WriteLine(originalCommission);
}
else
{
  Console.WriteLine(errorMessage);
}