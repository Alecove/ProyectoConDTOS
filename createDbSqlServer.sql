CREATE DATABASE RestauranteDB;

SELECT name, database_id, create_date 
FROM sys.databases 
WHERE name = 'RestauranteDB';

USE RestauranteDB;

CREATE TABLE PlatoPrincipal (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL,
    Precio DECIMAL(10, 2) NOT NULL CHECK (Precio >= 0),
    Ingredientes NVARCHAR(MAX) NOT NULL
);

CREATE TABLE Postre (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL,
    Precio DECIMAL(10, 2) NOT NULL CHECK (Precio >= 0),
    Calorias INT NOT NULL
);

CREATE TABLE Bebida (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL,
    Precio DECIMAL(10, 2) NOT NULL CHECK (Precio >= 0),
    EsAlcoholica BIT
);

CREATE TABLE Entrante (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL,
    Precio DECIMAL(10, 2) NOT NULL CHECK (Precio >= 0),
    Ingredientes NVARCHAR(100) NOT NULL
);


CREATE TABLE Combo (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL, 
    PrecioTotal DECIMAL(10, 2) NOT NULL, 
    PlatoPrincipalId INT NOT NULL,
    BebidaId INT NOT NULL,
    EntranteId INT NOT NULL,
    PostreId INT NOT NULL,
    FOREIGN KEY (PlatoPrincipalId) REFERENCES PlatoPrincipal(Id),
    FOREIGN KEY (BebidaId) REFERENCES Bebida(Id),
    FOREIGN KEY (EntranteId) REFERENCES Entrante(Id),
    FOREIGN KEY (PostreId) REFERENCES Postre(Id)
);

CREATE TABLE MenuDelDia (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Fecha DATE NOT NULL,  
    PlatoPrincipalId INT NOT NULL,
    BebidaId INT NOT NULL,
    PostreId INT NOT NULL,
    PrecioTotal DECIMAL(10, 2) NOT NULL,
    FOREIGN KEY (PlatoPrincipalId) REFERENCES PlatoPrincipal(Id),
    FOREIGN KEY (BebidaId) REFERENCES Bebida(Id),
    FOREIGN KEY (PostreId) REFERENCES Postre(Id)
);

INSERT INTO PlatoPrincipal (Nombre, Precio, Ingredientes)
VALUES 
('Plato combinado', 12.50, 'Pollo, patatas, tomate'),
('Plato vegetariano', 10.00, 'Tofu, verduras, arroz');

INSERT INTO Postre (Nombre, Precio, Calorias)
VALUES 
('Postre dulce', 5.00, 300),
('Postre dulzón', 8.00, 600);

INSERT INTO Bebida (Nombre, Precio, EsAlcoholica)
VALUES 
('Bebida mojada', 4.40, 1),
('Bebida húmeda', 5.70, 0);

INSERT INTO Entrante (Nombre, Precio, Ingredientes)
VALUES 
('Nachos con queso', 4.40, 'nachos y queso'),
('Ensalada César', 5.70, 'lechuga y cosas');


SELECT * FROM PlatoPrincipal;

SELECT * 
FROM PlatoPrincipal
WHERE Ingredientes LIKE '%Tofu%';

SELECT * 
FROM PlatoPrincipal
ORDER BY Precio ASC;

SELECT DISTINCT Nombre, Precio FROM PlatoPrincipal;


