-- Criação de banco de dados se não existir
CREATE DATABASE IF NOT EXISTS plataforma;

-- Usar a base
USE plataforma;


-- Criar tabela de customers
CREATE TABLE IF NOT EXISTS customers (
    id CHAR(36) NOT NULL PRIMARY KEY,
    name VARCHAR(150) NOT NULL,
    email VARCHAR(150) NOT NULL,
    document VARCHAR(14) NOT NULL,
    birthDate DATETIME NULL,
    zipcode VARCHAR(8) NULL,
    street VARCHAR(150) NULL,
    number VARCHAR(20) NULL,
    complement VARCHAR(100) NULL,
    neighborhood VARCHAR(100) NULL,
    state VARCHAR(100) NULL,
    city VARCHAR(100) NULL,
    createdDate DATETIME DEFAULT CURRENT_TIMESTAMP,
    isActive BOOLEAN NOT NULL DEFAULT TRUE
);

-- Criar tabela de produtos
CREATE TABLE IF NOT EXISTS products (
    id CHAR(36) NOT NULL PRIMARY KEY,
    description VARCHAR(150) NOT NULL,
    productCode VARCHAR(50) NOT NULL,
    price decimal(15,9) NOT NULL default 0,
    createdDate DATETIME DEFAULT CURRENT_TIMESTAMP,
    isActive BOOLEAN not null DEFAULT TRUE
);

-- Criar tabela de pedidos
CREATE TABLE IF NOT EXISTS orders (
    id CHAR(36) NOT NULL PRIMARY KEY,
    document VARCHAR(14) NOT NULL,
    total decimal(15,9) NOT NULL default 0,
    status tinyint NOT NULL default 0, -- 0 = em aberto, 1 = fechado, 2 = cancelado
    createdDate DATETIME DEFAULT CURRENT_TIMESTAMP
);

-- Criar tabela de itens do pedido
CREATE TABLE IF NOT EXISTS orderItems (
    id CHAR(36) NOT NULL PRIMARY KEY,
    orderId CHAR(36) NOT NULL,
    productId CHAR(36) NOT NULL,
    description VARCHAR(50) NOT NULL,
    price decimal(15,9) NOT NULL default 0,
    quantity decimal(15,9) NOT NULL default 0,
    total decimal(15,9) NOT NULL default 0,
    createdDate DATETIME DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT `fk_orderId` FOREIGN KEY (`orderId`) REFERENCES orders (`id`),
    CONSTRAINT `fk_productId` FOREIGN KEY (`productId`) REFERENCES products (`id`)
);
-- Criar tabela de api clients
CREATE TABLE IF NOT EXISTS api_clients (
    id CHAR(36) NOT NULL PRIMARY KEY,
    client VARCHAR(100) NOT NULL,
    secret VARCHAR(100) NOT NULL,
    createdDate DATETIME DEFAULT CURRENT_TIMESTAMP,
    active BOOLEAN NOT NULL DEFAULT TRUE
    );