CREATE TABLE Clients (
    ClientID INT AUTO_INCREMENT PRIMARY KEY,
    FirstName VARCHAR(100) NOT NULL,
    LastName VARCHAR(100) NOT NULL,
    MiddleName VARCHAR(100),
    ContactEmail VARCHAR(100) NOT NULL,
    CreatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    IsArchived BOOLEAN NOT NULL DEFAULT FALSE,
    ImageOption VARCHAR(50)
);


CREATE TABLE PhoneNumbers (
    PhoneNumberID INT AUTO_INCREMENT PRIMARY KEY,
    ClientID INT NOT NULL,
    PhoneNumber VARCHAR(15) NOT NULL,
    PhoneType VARCHAR(50),
    CreatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (ClientID) REFERENCES Clients(ClientID)
);

INSERT INTO Clients (FirstName, LastName, MiddleName, ContactEmail, IsArchived, ImageOption) VALUES
('Nathan', 'Lyon', 'Daniel.', 'nathan.lyon@gmail.com', FALSE, 'Louie'),
('John', 'Doe', 'A.', 'john.doe@example.com', FALSE, 'Poe'),
('Jane', 'Smith', NULL, 'jane.smith@example.com', TRUE, NULL),
('Michael', 'Johnson', 'B.', 'michael.johnson@example.com', FALSE, 'Archie'),
('Emily', 'Davis', NULL, 'emily.davis@example.com', TRUE, NULL);

INSERT INTO PhoneNumbers (ClientID, PhoneNumber, PhoneType) VALUES
(1, '123-456-7890', 'Mobile'),
(1, '098-765-4321', 'Home'),
(2, '555-555-5555', 'Work'),
(3, '111-222-3333', 'Mobile'),
(4, '444-555-6666', 'Home'),
(5, '777-888-9999', 'Work');
