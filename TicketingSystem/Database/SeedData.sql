-- Login: admin / admin123 (hash made by SQL; C# must compare uppercase hex)
INSERT INTO Users (Username, PasswordHash, FullName, Role)
VALUES ('admin', CONVERT(NVARCHAR(64), HASHBYTES('SHA2_256','admin123'), 2),
        'System Admin', 'Admin');

INSERT INTO Users (Username, PasswordHash, FullName, Role)
VALUES ('staff', CONVERT(NVARCHAR(64), HASHBYTES('SHA2_256','staff123'), 2), 'Staff User', 'Staff');

INSERT INTO Stations (StationName, City) VALUES
 ('Central Station','Manila'), ('North Terminal','Quezon City'), ('South Terminal','Laguna');

INSERT INTO Trains (TrainNumber, TrainName, Capacity) VALUES
 ('T-100','Metro Express',200), ('T-200','Provincial Line',150);