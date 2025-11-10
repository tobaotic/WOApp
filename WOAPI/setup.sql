-- Drop tables if they exist to ensure a clean setup
DROP TABLE IF EXISTS Policies;
DROP TABLE IF EXISTS Partners;

-- Create Partners table
CREATE TABLE Partners (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    FirstName TEXT NOT NULL CHECK(LENGTH(FirstName) >= 2 AND LENGTH(FirstName) <= 255),
    LastName TEXT NOT NULL CHECK(LENGTH(LastName) >= 2 AND LENGTH(LastName) <= 255),
    Address TEXT NULL,
    PartnerNumber TEXT NOT NULL CHECK(LENGTH(PartnerNumber) = 20 AND PartnerNumber NOT GLOB '*[^0-9]*'),
    CroatianPIN TEXT NULL,
    PartnerTypeId INTEGER NOT NULL CHECK(PartnerTypeId IN (1, 2)),
    CreatedAtUtc TEXT NOT NULL DEFAULT (datetime('now')),
    CreateByUser TEXT NOT NULL,
    IsForeign INTEGER NOT NULL, -- 0 for false, 1 for true
    ExternalCode TEXT NULL UNIQUE CHECK(LENGTH(ExternalCode) >= 10 AND LENGTH(ExternalCode) <= 20),
    Gender TEXT NOT NULL CHECK(Gender IN ('M', 'F', 'N'))
);

-- Create Policies table
CREATE TABLE Policies (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    PartnerId INTEGER NOT NULL,
    PolicyNumber TEXT NOT NULL CHECK(LENGTH(PolicyNumber) >= 10 AND LENGTH(PolicyNumber) <= 15),
    PolicyAmount REAL NOT NULL,
    FOREIGN KEY (PartnerId) REFERENCES Partners(Id) ON DELETE CASCADE
);

-- Insert sample data
INSERT INTO Partners (FirstName, LastName, Address, PartnerNumber, CroatianPIN, PartnerTypeId, CreateByUser, IsForeign, ExternalCode, Gender)
VALUES
('Ivo', 'Ivić', 'Ilica 123, Zagreb', '12345678901234567890', '11223344556', 1, 'test@user.com', 0, 'EXTCODE12345', 'M'),
('Ana', 'Anić', 'Vukovarska 45, Split', '09876543210987654321', NULL, 1, 'test@user.com', 0, 'EXTCODE67890', 'F');

INSERT INTO Policies (PartnerId, PolicyNumber, PolicyAmount)
VALUES
(1, 'POLICY123456', 1200.50),
(1, 'POLICY123457', 400.00),
(2, 'POLICY987654', 3000.00);