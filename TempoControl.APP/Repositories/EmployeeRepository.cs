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

namespace TempoControl.Repositories

{
public class EmployeeRepository : IEmployeeRepository
    
{
        
private readonly Database _db;
public EmployeeRepository(Database db) { _db = db; }

public bool Add(Employee e)
        
{
            
if (string.IsNullOrWhiteSpace(e.Code) || string.IsNullOrWhiteSpace(e.Name)) return false;
if (e.BaseSalary < 0) return false;
if (GetByCode(e.Code) != null) return false;

using var conn = new SqliteConnection(_db.ConnectionString);
conn.Open();
var cmd = conn.CreateCommand();
cmd.CommandText = "INSERT INTO Employees (Code, Name, Department, BaseSalary) VALUES (@code,@name,@dept,@salary)";
cmd.Parameters.AddWithValue("@code", e.Code);
cmd.Parameters.AddWithValue("@name", e.Name);
cmd.Parameters.AddWithValue("@dept", e.Department);
cmd.Parameters.AddWithValue("@salary", e.BaseSalary);
return cmd.ExecuteNonQuery() > 0;
        
}

public IEnumerable<Employee> GetAll()
        
{
            
var list = new List<Employee>();
using var conn = new SqliteConnection(_db.ConnectionString);
conn.Open();
var cmd = conn.CreateCommand();
cmd.CommandText = "SELECT Id, Code, Name, Department, BaseSalary FROM Employees ORDER BY Id";
using var reader = cmd.ExecuteReader();
while (reader.Read())
            
{
                
list.Add(new Employee
                
{

Id = reader.GetInt32(0),
Code = reader.GetString(1),
Name = reader.GetString(2),
Department = reader.IsDBNull(3) ? "" : reader.GetString(3),
BaseSalary = reader.GetDecimal(4)
                
});
            
}
            
return list;
        
}

public Employee? GetById(int id)
        
{
            
using var conn = new SqliteConnection(_db.ConnectionString);
conn.Open();
var cmd = conn.CreateCommand();
cmd.CommandText = "SELECT Id, Code, Name, Department, BaseSalary FROM Employees WHERE Id = @id";
cmd.Parameters.AddWithValue("@id", id);
using var reader = cmd.ExecuteReader();
if (reader.Read())
            
{
return new Employee
                
{
                    
Id = reader.GetInt32(0),
Code = reader.GetString(1),
Name = reader.GetString(2),
Department = reader.IsDBNull(3) ? "" : reader.GetString(3),
BaseSalary = reader.GetDecimal(4)
                
};
            
}
            
return null;
        
}

public Employee? GetByCode(string code)
        
{
            
using var conn = new SqliteConnection(_db.ConnectionString);
conn.Open();
var cmd = conn.CreateCommand();
cmd.CommandText = "SELECT Id, Code, Name, Department, BaseSalary FROM Employees WHERE Code = @code";
cmd.Parameters.AddWithValue("@code", code);
using var reader = cmd.ExecuteReader();
if (reader.Read())
            
{
                
return new Employee
                
{
                    
Id = reader.GetInt32(0),
Code = reader.GetString(1),
Name = reader.GetString(2),
Department = reader.IsDBNull(3) ? "" : reader.GetString(3),
BaseSalary = reader.GetDecimal(4)
                
};
            
}
            
return null;
        
}

public bool Update(Employee e)
        
{
            
if (e.BaseSalary < 0 || string.IsNullOrWhiteSpace(e.Name)) return false;
using var conn = new SqliteConnection(_db.ConnectionString);
conn.Open();
var cmd = conn.CreateCommand();
cmd.CommandText = "UPDATE Employees SET Code=@code, Name=@name, Department=@dept, BaseSalary=@salary WHERE Id=@id";
cmd.Parameters.AddWithValue("@code", e.Code);
cmd.Parameters.AddWithValue("@name", e.Name);
cmd.Parameters.AddWithValue("@dept", e.Department);
cmd.Parameters.AddWithValue("@salary", e.BaseSalary);
cmd.Parameters.AddWithValue("@id", e.Id);
return cmd.ExecuteNonQuery() > 0;
        
}

public bool Delete(int id)
        
{
       
using var conn = new SqliteConnection(_db.ConnectionString);
conn.Open();
var cmd = conn.CreateCommand();
cmd.CommandText = "DELETE FROM Employees WHERE Id=@id";
cmd.Parameters.AddWithValue("@id", id);
return cmd.ExecuteNonQuery() > 0;
        
}
    
}

}