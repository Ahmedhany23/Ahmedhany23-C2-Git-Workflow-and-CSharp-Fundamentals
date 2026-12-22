// Employee data
string employeeName = "Mona Adel";
decimal basicSalary = 8000;
decimal grossSales = 210000;
decimal returnedProducts = 6000;
decimal monthlyTarget = 120000;


// ========== VALIDATION ==========
bool isValid = true;
string errorMessage = "";


if (basicSalary < 0)
{
  isValid = false;
  errorMessage = "Error: Basic salary cannot be negative.";
}
else if (grossSales < 0)
{
  isValid = false;
  errorMessage = "Error: Gross sales cannot be negative.";
}
else if (returnedProducts < 0)
{
  isValid = false;
  errorMessage = "Error: Returned products value cannot be negative.";
}
else if (returnedProducts > grossSales)
{
  isValid = false;
  errorMessage = "Error: Returned products value cannot exceed gross sales.";
}
else if (monthlyTarget <= 0)
{
  isValid = false;
  errorMessage = "Error: Monthly target must be greater than zero.";
}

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

  decimal returnRate = 0;
  if (grossSales > 0)
  {
    returnRate = returnedProducts / grossSales * 100;
  }

  decimal commissionDeduction = 0;
  if (returnRate > 10)
  {
    commissionDeduction = originalCommission * 0.5m;
  }
  decimal finalCommission = originalCommission - commissionDeduction;

  decimal performanceBonus = 0;
  if (achievement >= 150 && returnRate <= 5)
  {
    performanceBonus = 2000;
  }

  decimal finalCompensation = basicSalary + finalCommission + performanceBonus;

  string performanceStatus = "Needs Improvement";
  if (achievement >= 150)
  {
    performanceStatus = "Outstanding";
  }
  else if (achievement >= 100)
  {
    performanceStatus = "Target Achieved";
  }
  else if (achievement >= 50)
  {
    performanceStatus = "Below Target";
  }


  // ========== REPORT ==========
  Console.WriteLine("==================================================");
  Console.WriteLine("MONTHLY SALES COMPENSATION REPORT");
  Console.WriteLine("==================================================");
  Console.WriteLine($"Employee Name : {employeeName}");
  Console.WriteLine($"Basic Salary : {basicSalary:N2} EGP");
  Console.WriteLine("--------------------------------------------------");
  Console.WriteLine($"Gross Sales : {grossSales:N2} EGP");
  Console.WriteLine($"Returned Products : {returnedProducts:N2} EGP");
  Console.WriteLine($"Net Sales : {netSales:N2} EGP");
  Console.WriteLine($"Monthly Target : {monthlyTarget:N2} EGP");
  Console.WriteLine($"Target Achievement : {achievement:N2}%");
  Console.WriteLine($"Return Rate : {returnRate:N2}%");
  Console.WriteLine("--------------------------------------------------");
  Console.WriteLine($"Commission Rate : {commissionRate * 100:0}%");
  Console.WriteLine($"Original Commission : {originalCommission:N2} EGP");
  Console.WriteLine($"Commission Deduction : {commissionDeduction:N2} EGP");
  Console.WriteLine($"Final Commission : {finalCommission:N2} EGP");
  Console.WriteLine($"Performance Bonus : {performanceBonus:N2} EGP");
  Console.WriteLine("--------------------------------------------------");
  Console.WriteLine($"Final Compensation : {finalCompensation:N2} EGP");
  Console.WriteLine($"Performance Status : {performanceStatus}");
  Console.WriteLine("==================================================");


}
else
{
  Console.WriteLine(errorMessage);
}