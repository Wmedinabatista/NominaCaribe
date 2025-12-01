/*Autor: Wilmy Medina Batista.
Matricula: 100681393.
Fecha: 01/12/2025.
Servicios Corporativos Caribe SRL, empresa dominicana dedicada a servicios administrativos, 
requiere un sistema computacional sencillo para gestionar su proceso de nómina mensual. 
Actualmente, los registros se manejan en hojas de cálculo, lo que genera errores frecuentes, 
duplicidad de datos y cálculos inconsistentes.*/

using System;
using System.Globalization;
using TempoControl.Data;
using TempoControl.Models;
using TempoControl.Repositories;

class Program

{
static void Main()
    
{
        
Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("=== TempoControl - Prototipo Nómina (Servicios Corporativos Caribe SRL) ===");
string dbPath = "payroll.db";
var db = new Database(dbPath);
db.Initialize(); // crea tablas si no existen

IEmployeeRepository empRepo = new EmployeeRepository(db);
IPayrollRepository payrollRepo = new PayrollRepository(db, empRepo);

bool exit = false;
while (!exit)
        
{
            
Console.WriteLine("\nMenú:");
Console.WriteLine("1. Agregar empleado");
Console.WriteLine("2. Listar empleados");
Console.WriteLine("3. Editar empleado");
Console.WriteLine("4. Eliminar empleado");
Console.WriteLine("5. Registrar horas / calcular nómina de un empleado (mes actual)");
Console.WriteLine("6. Generar reporte mensual (mes y año)");
Console.WriteLine("7. Exportar reporte a CSV (mes y año)");
Console.WriteLine("0. Salir");
Console.Write("Opción: ");
var opt = Console.ReadLine();

try
            
{
                
switch (opt)
                
{

case "1":
AddEmployee(empRepo);
break;
case "2":
ListEmployees(empRepo);
break;
case "3":
EditEmployee(empRepo);
break;
case "4":
DeleteEmployee(empRepo);
break;
case "5":
RegisterAndCalculate(empRepo, payrollRepo);
break;
case "6":
GenerateReport(payrollRepo);
break;
case "7":
ExportReportCsv(payrollRepo);
break;
case "0":
exit = true;
break;
default:
Console.WriteLine("Opción inválida.");
break;
}
            
}
            
catch (Exception ex)
            
{

Console.WriteLine($"Error: {ex.Message}");
            
}
        
}

Console.WriteLine("Saliendo... ¡éxitos!");
    
}

static void AddEmployee(IEmployeeRepository repo)
    
{
        
Console.Write("Código (único): ");
string code = Console.ReadLine()!.Trim();
Console.Write("Nombre: ");
string name = Console.ReadLine()!.Trim();
Console.Write("Departamento: ");
string dept = Console.ReadLine()!.Trim();
Console.Write("Salario base (números): ");
if (!decimal.TryParse(Console.ReadLine(), NumberStyles.Number, CultureInfo.InvariantCulture, out decimal salary))
        
{
            
Console.WriteLine("Salario inválido.");
return;
        
}

var emp = new Employee { Code = code, Name = name, Department = dept, BaseSalary = salary };
var result = repo.Add(emp);
if (result)
Console.WriteLine("Empleado agregado.");
else
Console.WriteLine("No se pudo agregar empleado. Verifica duplicados o datos.");
    
}

static void ListEmployees(IEmployeeRepository repo)
    
{
        
var list = repo.GetAll();
Console.WriteLine("\nEmpleados:");
foreach (var e in list)
        
{
            
Console.WriteLine($"Id:{e.Id} | Code:{e.Code} | {e.Name} | Dept:{e.Department} | Salario:{e.BaseSalary:C}");
        
}
    
}

static void EditEmployee(IEmployeeRepository repo)
    
{
        
Console.Write("Id del empleado a editar: ");
if (!int.TryParse(Console.ReadLine(), out int id)) { Console.WriteLine("Id inválido."); return; }
var e = repo.GetById(id);
if (e == null) { Console.WriteLine("Empleado no encontrado."); return; }
Console.WriteLine($"Editando {e.Name} (dejar vacío para no cambiar)");
Console.Write("Nuevo nombre: "); var name = Console.ReadLine()!.Trim();
Console.Write("Nuevo departamento: "); var dept = Console.ReadLine()!.Trim();
Console.Write("Nuevo salario base: ");
var salInput = Console.ReadLine()!.Trim();

if (!string.IsNullOrEmpty(name)) e.Name = name;
if (!string.IsNullOrEmpty(dept)) e.Department = dept;
if (!string.IsNullOrEmpty(salInput))
        
{
            
if (!decimal.TryParse(salInput, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal s)) { Console.WriteLine("Salario inválido."); return; }
e.BaseSalary = s;
        
}

repo.Update(e);
Console.WriteLine("Empleado actualizado.");
    
}

static void DeleteEmployee(IEmployeeRepository repo)
    
{

Console.Write("Id del empleado a eliminar: ");
if (!int.TryParse(Console.ReadLine(), out int id)) { Console.WriteLine("Id inválido."); return; }
repo.Delete(id);
Console.WriteLine("Empleado eliminado (si existía).");
    
}

static void RegisterAndCalculate(IEmployeeRepository empRepo, IPayrollRepository payrollRepo)
    
{
        
Console.Write("Id empleado: ");
if (!int.TryParse(Console.ReadLine(), out int id)) { Console.WriteLine("Id inválido."); return; }
var emp = empRepo.GetById(id);
if (emp == null) { Console.WriteLine("Empleado no encontrado."); return; }
Console.Write("Mes (1-12): ");
if (!int.TryParse(Console.ReadLine(), out int month) || month < 1 || month > 12) { Console.WriteLine("Mes inválido."); return; }
Console.Write("Año (ej. 2025): ");
if (!int.TryParse(Console.ReadLine(), out int year)) { Console.WriteLine("Año inválido."); return; }
Console.Write("Horas trabajadas (opcional, dejar vacío para usar salario base): ");
var hoursInput = Console.ReadLine()!.Trim();
decimal hours = 0;
if (!string.IsNullOrEmpty(hoursInput) && !decimal.TryParse(hoursInput, NumberStyles.Number, CultureInfo.InvariantCulture, out hours))

{

Console.WriteLine("Horas inválidas."); return;
        
}

// Crear registro de nómina y calcular
var payroll = payrollRepo.CreatePayrollForEmployee(emp.Id, year, month, hours);
if (payroll != null)
        
{
            
Console.WriteLine("Nómina registrada:");
Console.WriteLine($"Empleado: {emp.Name}");
Console.WriteLine($"Bruto: {payroll.GrossSalary:C}");
Console.WriteLine($"AFP: {payroll.AFP:C}, ARS: {payroll.ARS:C}, ISR: {payroll.ISR:C}");
Console.WriteLine($"Total Deducciones: {payroll.TotalDeductions:C}");
Console.WriteLine($"Neto: {payroll.NetSalary:C}");
        
}
        
else Console.WriteLine("No se pudo crear nómina.");
    
}

static void GenerateReport(IPayrollRepository payrollRepo)
    
{
        
Console.Write("Mes (1-12): ");
if (!int.TryParse(Console.ReadLine(), out int month) || month < 1 || month > 12) { Console.WriteLine("Mes inválido."); return; }
Console.Write("Año: ");
if (!int.TryParse(Console.ReadLine(), out int year)) { Console.WriteLine("Año inválido."); return; }

var report = payrollRepo.GetPayrollReport(month, year);
Console.WriteLine($"\nReporte Nómina {month}/{year}");
decimal totalPaid = 0;
foreach (var r in report)
        
{
            
Console.WriteLine($"Empleado:{r.EmployeeName} | Bruto:{r.GrossSalary:C} | Deducciones:{r.TotalDeductions:C} (AFP:{r.AFP:C}, ARS:{r.ARS:C}, ISR:{r.ISR:C}) | Neto:{r.NetSalary:C}");
totalPaid += r.NetSalary;
        
}
        
Console.WriteLine($"Total pagado por la empresa (neto): {totalPaid:C}");
    
}

static void ExportReportCsv(IPayrollRepository payrollRepo)
    
{
        
Console.Write("Mes (1-12): ");
if (!int.TryParse(Console.ReadLine(), out int month) || month < 1 || month > 12) { Console.WriteLine("Mes inválido."); return; }
Console.Write("Año: ");
if (!int.TryParse(Console.ReadLine(), out int year)) { Console.WriteLine("Año inválido."); return; }

var report = payrollRepo.GetPayrollReport(month, year);
var fileName = $"payroll_report_{year}_{month:D2}.csv";
using var sw = new System.IO.StreamWriter(fileName);
sw.WriteLine("EmployeeId,EmployeeName,GrossSalary,AFP,ARS,ISR,TotalDeductions,NetSalary");
foreach (var r in report)
        
{
            
sw.WriteLine($"{r.EmployeeId},{EscapeCsv(r.EmployeeName)},{r.GrossSalary},{r.AFP},{r.ARS},{r.ISR},{r.TotalDeductions},{r.NetSalary}");
        
}
        
Console.WriteLine($"CSV exportado: {fileName}");
    
}

static string EscapeCsv(string s) => $"\"{s.Replace("\"", "\"\"")}\"";

}