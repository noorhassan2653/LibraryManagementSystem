----create database LibraryManagement;
use LibraryManagement;
--CREATE TABLE Books (
--    BookID INT IDENTITY(1,1) PRIMARY KEY,  

--    Title NVARCHAR(100) NOT NULL,
--    Author NVARCHAR(100) NOT NULL,
--    Publisher NVARCHAR(100),
--    Year INT CHECK (Year > 0),
--    Quantity INT NOT NULL CHECK (Quantity >= 0)
--);
--CREATE TABLE Members (
--    MemberID INT IDENTITY(1,1) PRIMARY KEY, 

--    Name NVARCHAR(100) NOT NULL,
--    Email NVARCHAR(100) UNIQUE NOT NULL,
--    Phone NVARCHAR(20) UNIQUE,
--    Address NVARCHAR(200)
--);
--CREATE TABLE Users (
--    UserID INT IDENTITY(1,1) PRIMARY KEY,  

--    Username NVARCHAR(50) UNIQUE NOT NULL,
--    Password NVARCHAR(50) NOT NULL
--);
--CREATE TABLE IssuedBooks (
--    IssueID INT IDENTITY(1,1) PRIMARY KEY, 

--    BookID INT NOT NULL,
--    MemberID INT NOT NULL,

--    IssueDate DATE NOT NULL,
--    DueDate DATE NOT NULL,
--    ReturnDate DATE NULL,

--    Status NVARCHAR(20) DEFAULT 'Issued',

--    FOREIGN KEY (BookID) REFERENCES Books(BookID),
--    FOREIGN KEY (MemberID) REFERENCES Members(MemberID)
--);
--CREATE TABLE Fines (
--    FineID INT IDENTITY(1,1) PRIMARY KEY, 

--    IssueID INT NOT NULL,
--    Amount DECIMAL(10,2) CHECK (Amount >= 0),
--    Reason NVARCHAR(50),

--    FOREIGN KEY (IssueID) REFERENCES IssuedBooks(IssueID)
--);
--CREATE PROCEDURE AddBook
--    @Title NVARCHAR(100),
--    @Author NVARCHAR(100),
--    @Publisher NVARCHAR(100),
--    @Year INT,
--    @Quantity INT
--AS
--BEGIN
--    INSERT INTO Books (Title, Author, Publisher, Year, Quantity)
--    VALUES (@Title, @Author, @Publisher, @Year, @Quantity);
--END;
--CREATE PROCEDURE AddMember
--    @Name NVARCHAR(100),
--    @Email NVARCHAR(100),
--    @Phone NVARCHAR(20),
--    @Address NVARCHAR(200)
--AS
--BEGIN
--    INSERT INTO Members (Name, Email, Phone, Address)
--    VALUES (@Name, @Email, @Phone, @Address);
--END;
--CREATE PROCEDURE IssueBook
--    @BookID INT,
--    @MemberID INT,
--    @IssueDate DATE,
--    @DueDate DATE
--AS
--BEGIN
--    INSERT INTO IssuedBooks (BookID, MemberID, IssueDate, DueDate, Status)
--    VALUES (@BookID, @MemberID, @IssueDate, @DueDate, 'Issued');
--END;

--CREATE PROCEDURE IssueBooks
--    @BookID INT,
--    @MemberID INT,
--    @IssueDate DATE,
--    @DueDate DATE
--AS
--BEGIN
--    INSERT INTO IssuedBooks (BookID, MemberID, IssueDate, DueDate, Status)
--    VALUES (@BookID, @MemberID, @IssueDate, @DueDate, 'Issued');
--END;
--CREATE PROCEDURE ReturnBook
--    @IssueID INT,
--    @ReturnDate DATE
--AS
--BEGIN
--    UPDATE IssuedBooks
--    SET ReturnDate = @ReturnDate,
--        Status = 'Returned'
--    WHERE IssueID = @IssueID;
--END;

--CREATE FUNCTION CalculateFinee
--(
--    @DueDate DATE,
--    @ReturnDate DATE
--)
--RETURNS INT
--AS
--BEGIN
--    DECLARE @Fine INT = 0;

--    IF (@ReturnDate > @DueDate)
--    BEGIN
--        DECLARE @LateDays INT;

--        SET @LateDays = DATEDIFF(DAY, @DueDate, @ReturnDate);

--        SET @Fine = @LateDays * 10;
--    END

--    RETURN @Fine;
--END

--    RETURN @Fine;
--END;

--CREATE TRIGGER trg_IncreaseQuantity
--ON IssuedBooks
--AFTER UPDATE
--AS
--BEGIN
--    IF UPDATE(Status)
--    BEGIN
--        UPDATE Books
--        SET Quantity = Quantity + 1
--        WHERE BookID IN (
--            SELECT BookID FROM inserted WHERE Status = 'Returned'
--        );
--    END
--END;
