    -- Users: login accounts
CREATE TABLE Users (
    UserId       INT IDENTITY(1,1) PRIMARY KEY,
    Username     NVARCHAR(50)  NOT NULL UNIQUE,
    PasswordHash NVARCHAR(64)  NOT NULL,          -- SHA256 hex
    FullName     NVARCHAR(100) NOT NULL,
    Role         NVARCHAR(20)  NOT NULL
                 CHECK (Role IN ('Admin','Staff'))
);

CREATE TABLE Stations (
    StationId   INT IDENTITY(1,1) PRIMARY KEY,
    StationName NVARCHAR(100) NOT NULL UNIQUE,
    City        NVARCHAR(100) NOT NULL
);

CREATE TABLE Trains (
    TrainId     INT IDENTITY(1,1) PRIMARY KEY,
    TrainNumber NVARCHAR(20)  NOT NULL UNIQUE,
    TrainName   NVARCHAR(100) NOT NULL,
    Capacity    INT NOT NULL CHECK (Capacity > 0)
);

CREATE TABLE Schedules (
    ScheduleId           INT IDENTITY(1,1) PRIMARY KEY,
    TrainId              INT NOT NULL REFERENCES Trains(TrainId),
    OriginStationId      INT NOT NULL REFERENCES Stations(StationId),
    DestinationStationId INT NOT NULL REFERENCES Stations(StationId),
    DepartureTime        DATETIME NOT NULL,
    ArrivalTime          DATETIME NOT NULL,
    FarePerSeat          DECIMAL(10,2) NOT NULL CHECK (FarePerSeat >= 0),
    CHECK (OriginStationId <> DestinationStationId),
    CHECK (ArrivalTime > DepartureTime)
);

CREATE TABLE Reservations (
    ReservationId INT IDENTITY(1,1) PRIMARY KEY,
    ScheduleId    INT NOT NULL REFERENCES Schedules(ScheduleId),
    UserId        INT NOT NULL REFERENCES Users(UserId),
    PassengerName NVARCHAR(100) NOT NULL,
    ContactNumber NVARCHAR(20)  NOT NULL,
    SeatCount     INT NOT NULL CHECK (SeatCount > 0),
    DiscountPercent INT NOT NULL DEFAULT 0 CHECK (DiscountPercent BETWEEN 0 AND 100),    DiscountType  NVARCHAR(30) NOT NULL DEFAULT 'None',
    Fare          DECIMAL(10,2) NOT NULL,          -- SeatCount x FarePerSeat
    PaymentStatus NVARCHAR(20)  NOT NULL DEFAULT 'Pending'
                  CHECK (PaymentStatus IN ('Pending','Paid','Cancelled')),
    ReservedOn    DATETIME NOT NULL DEFAULT GETDATE()
);