/*Autor: Wilmy Medina Batista.
Matricula: 100681393.
Fecha: 01/12/2025.
Servicios Corporativos Caribe SRL, empresa dominicana dedicada a servicios administrativos, 
requiere un sistema computacional sencillo para gestionar su proceso de nómina mensual. 
Actualmente, los registros se manejan en hojas de cálculo, lo que genera errores frecuentes, 
duplicidad de datos y cálculos inconsistentes.*/

using TempoControl.Models;
using System.Collections.Generic;

namespace TempoControl.Repositories

{
public interface IEmployeeRepository
    
{
bool Add(Employee e);
IEnumerable<Employee> GetAll();
Employee? GetById(int id);
Employee? GetByCode(string code);
bool Update(Employee e);
bool Delete(int id);
    
}

}