/*Autor: Wilmy Medina Batista.
Matricula: 100681393.
Fecha: 01/12/2025.
Servicios Corporativos Caribe SRL, empresa dominicana dedicada a servicios administrativos, 
requiere un sistema computacional sencillo para gestionar su proceso de nómina mensual. 
Actualmente, los registros se manejan en hojas de cálculo, lo que genera errores frecuentes, 
duplicidad de datos y cálculos inconsistentes.*/

using Microsoft.Data.Sqlite;
using TempoControl.Data;
using TempoControl.Models;
using System.Collections.Generic;
using System.Linq;

namespace TempoControl.Repositories

{
public class PayrollRepository : IPayrollRepository
    
{
        
private readonly Database _db;
private readonly IEmployeeRepository _empRepo;
// Deducciones fijas:
private const decimal AFP_RATE = 0.0287m; // 2.87%
private const decimal ARS_RATE = 0.0304m; // 3.04%

public PayrollRepository(Database db, IEmployeeRepository empRepo)
        
{
            
_db = db;
_empRepo = empRepo;
        
}

public Payroll? CreatePayrollForEmployee(int employeeId, int year, int month, decimal hoursWorked = 0)
        
{
            
var emp = _empRepo.GetById(employeeId);
if (emp == null) return null;

// Regla simple: si horas > 0, se prorratea el salario base: (base / 160) * horas
decimal gross = emp.BaseSalary;
if (hoursWorked > 0)
            
{
                
var hourly = emp.BaseSalary / 160m; // asumir 160 horas por mes
gross = hourly * hoursWorked;
            
}

decimal afp = Decimal.Round(gross * AFP_RATE, 2);
decimal ars = Decimal.Round(gross * ARS_RATE, 2);
decimal isr = CalculateISR(gross);

decimal totalDed = afp + ars + isr;
decimal net = gross - totalDed;

using var conn = new SqliteConnection(_db.ConnectionString);
conn.Open();
var cmd = conn.CreateCommand();
cmd.CommandText = @"
INSERT INTO Payrolls (EmployeeId, Year, Month, GrossSalary, AFP, ARS, ISR, TotalDeductions, NetSalary, HoursWorked)
VALUES (@empId,@year,@month,@gross,@afp,@ars,@isr,@total,@net,@hours)
";
cmd.Parameters.AddWithValue("@empId", employeeId);
cmd.Parameters.AddWithValue("@year", year);
cmd.Parameters.AddWithValue("@month", month);
cmd.Parameters.AddWithValue("@gross", gross);
cmd.Parameters.AddWithValue("@afp", afp);
cmd.Parameters.AddWithValue("@ars", ars);
cmd.Parameters.AddWithValue("@isr", isr);
cmd.Parameters.AddWithValue("@total", totalDed);
cmd.Parameters.AddWithValue("@net", net);
cmd.Parameters.AddWithValue("@hours", hoursWorked);
cmd.ExecuteNonQuery();

return new Payroll
            
{
                
EmployeeId = employeeId,
Year = year,
Month = month,
GrossSalary = gross,
AFP = afp,
ARS = ars,
ISR = isr,
TotalDeductions = totalDed,
NetSalary = net,
HoursWorked = hoursWorked
};
        
}

private decimal CalculateISR(decimal gross)
        
{
            
// ISR opcional: se implementa una regla simple y documentada:
// Si bruto <= 50000 => 0
// Si bruto > 50000 => 10% del bruto
if (gross <= 50000m) return 0m;
return Decimal.Round(gross * 0.10m, 2);
        
}

public IEnumerable<PayrollReportRow> GetPayrollReport(int month, int year)
        
{
            
var list = new List<PayrollReportRow>();
using var conn = new SqliteConnection(_db.ConnectionString);
conn.Open();
var cmd = conn.CreateCommand();
cmd.CommandText = @"
SELECT p.Id, p.EmployeeId, e.Name, p.GrossSalary, p.AFP, p.ARS, p.ISR, p.TotalDeductions, p.NetSalary
FROM Payrolls p
JOIN Employees e ON e.Id = p.EmployeeId
WHERE p.Month = @month AND p.Year = @year
ORDER BY e.Name;
";
cmd.Parameters.AddWithValue("@month", month);
cmd.Parameters.AddWithValue("@year", year);
using var reader = cmd.ExecuteReader();
while (reader.Read())
            
{
                
list.Add(new PayrollReportRow
                
{
                    
EmployeeId = reader.GetInt32(1),
EmployeeName = reader.GetString(2),
GrossSalary = reader.GetDecimal(3),
AFP = reader.GetDecimal(4),
ARS = reader.GetDecimal(5),
ISR = reader.GetDecimal(6),
TotalDeductions = reader.GetDecimal(7),
NetSalary = reader.GetDecimal(8)
});
            
}

return list;
        
}
    
}

}