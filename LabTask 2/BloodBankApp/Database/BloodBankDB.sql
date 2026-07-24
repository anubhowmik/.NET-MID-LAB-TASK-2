/* ============================================================
   BloodBankDB - Run this entire script in SSMS
   (New Query window connected to your SQL Server instance)
   ============================================================ */

CREATE DATABASE BloodBankDB;
GO

USE BloodBankDB;
GO

CREATE TABLE Donor (
    DonorId            INT IDENTITY(1,1) PRIMARY KEY,
    FullName            NVARCHAR(100)   NOT NULL,
    BloodGroup          NVARCHAR(5)     NOT NULL,
    ContactNo           NVARCHAR(20)    NOT NULL,
    City                NVARCHAR(50)    NOT NULL,
    LastDonationDate     DATETIME        NULL
);
GO

CREATE TABLE Donation (
    DonationId    INT IDENTITY(1,1) PRIMARY KEY,
    DonorId       INT             NOT NULL,
    DonationDate  DATETIME        NOT NULL,
    VolumeMl      INT             NOT NULL,
    CampName      NVARCHAR(100)   NULL,
    CONSTRAINT FK_Donation_Donor FOREIGN KEY (DonorId)
        REFERENCES Donor(DonorId)
        ON DELETE CASCADE
);
GO

/* ----------------------------------------------------------
   Optional: sample seed data so the LINQ pages show something
   right away. Feel free to delete this block.
   ---------------------------------------------------------- */
INSERT INTO Donor (FullName, BloodGroup, ContactNo, City, LastDonationDate) VALUES
('Rafiq Hasan',   'A+',  '017111111', 'Dhaka',      '2026-06-15'),
('Sumaiya Akter', 'O-',  '017222222', 'Chittagong', '2026-07-01'),
('Kabir Ahmed',   'B+',  '017333333', 'Dhaka',      '2026-05-20'),
('Nusrat Jahan',  'AB+', '017444444', 'Sylhet',     NULL);
GO

INSERT INTO Donation (DonorId, DonationDate, VolumeMl, CampName) VALUES
(1, '2026-06-15', 450, 'City Blood Drive'),
(1, '2026-02-10', 450, 'University Camp'),
(2, '2026-07-01', 400, 'Red Crescent Camp'),
(3, '2026-05-20', 450, 'City Blood Drive');
GO
