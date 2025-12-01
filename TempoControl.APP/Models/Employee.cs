/*Autor: Wilmy Medina Batista.
Matricula: 100681393.
Fecha: 01/12/2025.
Servicios Corporativos Caribe SRL, empresa dominicana dedicada a servicios administrativos, 
requiere un sistema computacional sencillo para gestionar su proceso de nómina mensual. 
Actualmente, los registros se manejan en hojas de cálculo, lo que genera errores frecuentes, 
duplicidad de datos y cálculos inconsistentes.*/

namespace TempoControl.Models

{
public class Employee
    
{
public int Id { get; set; }
public string Code { get; set; } = "";
public string Name { get; set; } = "";
public string Department { get; set; } = "";
public decimal BaseSalary { get; set; }
    
}

}