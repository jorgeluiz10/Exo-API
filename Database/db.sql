CREATE DATABASE ExoApi
GO

USE ExoApi
GO

CREATE TABLE Projetos (
    Id INT PRIMARY KEY IDENTITY,
    Nome VARCHAR(150) NOT NULL UNIQUE,
    Descricao VARCHAR(500) NULL,
    DataInicio DATE NOT NULL,
    Status VARCHAR(20) NOT NULL DEFAULT 'Planejado'
        CHECK (Status IN ('Planejado', 'EmAndamento', 'Concluido', 'Cancelado'))
)
GO

CREATE TABLE Usuarios (
    Id INT PRIMARY KEY IDENTITY,
    Email VARCHAR(255) NOT NULL UNIQUE,
    Senha VARCHAR(120) NOT NULL, -- hash BCrypt, nunca texto puro
    Perfil VARCHAR(20) NOT NULL DEFAULT 'Comum'
        CHECK (Perfil IN ('Administrador', 'Comum'))
)
GO

INSERT INTO Projetos (Nome, Descricao, DataInicio, Status)
VALUES ('Projeto Exemplo', 'Projeto inicial de demonstração', '2026-01-15', 'Planejado')
GO

-- O usuário administrador é criado automaticamente pela API na primeira execução
-- (com a senha já em hash BCrypt). Veja appsettings.json > AdminInicial.
