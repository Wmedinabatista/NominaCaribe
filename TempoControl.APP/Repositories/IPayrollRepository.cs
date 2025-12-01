/*Autor: Wilmy Medina Batista.
Matricula: 100681393.
Fecha: 01/12/2025.
Servicios Corporativos Caribe SRL, empresa dominicana dedicada a servicios administrativos, 
requiere un sistema computacional sencillo para gestionar su proceso de nómina mensual. 
Actualmente, los registros se manejan en hojas de cálculo, lo que genera errores frecuentes, 
duplicidad de datos y cálculos inconsistentes.*/

using System.Collections.Generic;
using TempoControl.Models;

namespace TempoControl.Repositories

{
public class PayrollReportRow
    
{
public int EmployeeId { get; set; }
public string EmployeeName { get; set; } = "";
public decimal GrossSalary { get; set; }
public decimal AFP { get; set; }
public decimal ARS { get; set; }
public decimal ISR { get; set; }
public decimal TotalDeductions { get; set; }
public decimal NetSalary { get; set; }
    
}

public interface IPayrollRepository
    
{
Payroll? CreatePayrollForEmployee(int employeeId, int year, int month, decimal hoursWorked = 0);
IEnumerable<PayrollReportRow> GetPayrollReport(int month, int year);
    
}

}