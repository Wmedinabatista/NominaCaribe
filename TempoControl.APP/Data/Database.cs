/*Autor: Wilmy Medina Batista.
Matricula: 100681393.
Fecha: 01/12/2025.
Servicios Corporativos Caribe SRL, empresa dominicana dedicada a servicios administrativos, 
requiere un sistema computacional sencillo para gestionar su proceso de nómina mensual. 
Actualmente, los registros se manejan en hojas de cálculo, lo que genera errores frecuentes, 
duplicidad de datos y cálculos inconsistentes.*/

using Microsoft.Data.Sqlite;
using System.IO;

namespace TempoControl.Data

{
public class Database

{
private readonly string _dbPath;
public string ConnectionString => $"Data Source={_dbPath}";

public Database(string dbPath)
        
{
            
_dbPath = dbPath;
        
}

public void Initialize()
        
{
            
var needCreate = !File.Exists(_dbPath);
using var conn = new SqliteConnection(ConnectionString);
conn.Open();

// Crear tablas si no existen
var cmd = conn.CreateCommand();
cmd.CommandText = @"
CREATE TABLE IF NOT EXISTS Employees (
Id INTEGER PRIMARY KEY AUTOINCREMENT,
Code TEXT NOT NULL UNIQUE,
Name TEXT NOT NULL,
Department TEXT,
BaseSalary REAL NOT NULL
);

CREATE TABLE IF NOT EXISTS Payrolls (
Id INTEGER PRIMARY KEY AUTOINCREMENT,
EmployeeId INTEGER NOT NULL,
Year INTEGER NOT NULL,
Month INTEGER NOT NULL,
GrossSalary REAL NOT NULL,
AFP REAL NOT NULL,
ARS REAL NOT NULL,
ISR REAL NOT NULL,
TotalDeductions REAL NOT NULL,
NetSalary REAL NOT NULL,
HoursWorked REAL DEFAULT 0,
FOREIGN KEY(EmployeeId) REFERENCES Employees(Id)
);
";
cmd.ExecuteNonQuery();
        
}
    
}

}