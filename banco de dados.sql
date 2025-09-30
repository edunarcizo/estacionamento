CREATE DATABASE estacionamento;
USE estacionamento;


CREATE TABLE Vagas (
    IdVaga INT AUTO_INCREMENT PRIMARY KEY,
    Numero INT NOT NULL,
    Status VARCHAR(20) DEFAULT 'Livre'
);
SELECT * from Vagas;

CREATE TABLE Veiculos (
    IdVeiculo INT AUTO_INCREMENT PRIMARY KEY,
    Placa VARCHAR(10) NOT NULL,
    Modelo VARCHAR(50),
    Cor VARCHAR(30),
    IdVaga INT,
    DataEntrada DATETIME,
    DataSaida DATETIME,
    FOREIGN KEY (IdVaga) REFERENCES Vagas(IdVaga)
);
SELECT * from Veiculos;