CREATE DATABASE ConsultorioMedico

CREATE TABLE Pacientes (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Nombre NVARCHAR(100) NOT NULL,
    Apellido NVARCHAR(100) NOT NULL,
    Genero NVARCHAR(10) NOT NULL,
    FechaNacimiento DATE,
    Telefono NVARCHAR(20),
    Email NVARCHAR(100),
    Direccion NVARCHAR(200),
    Ciudad NVARCHAR(100),
    MotivoConsulta NVARCHAR(200)
);
select * from Pacientes