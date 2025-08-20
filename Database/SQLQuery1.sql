--Tạo cơ sở dữ liệu QLPhongTro
create database QLPhongTro
go

use QLPhongTro
go

--Tạo bảng Nhân viên
create table Employees (
	EmployeeID nchar(10) primary key,
	FirstName nvarchar(50),
	LastName nvarchar(50),
	IdentityNumber nvarchar(50),
	PhoneNumber nvarchar(50),
	DateOfBirth date,
	Address nvarchar(255),
	Ward nvarchar(255),
	District nvarchar(255),
	City nvarchar(255),
	INDENTIFY_FIRST_IMG VARBINARY(MAX),
	INDENTIFY_BACK_IMG VARBINARY(MAX),
	CreatedAt datetime default getdate(),
	UpdatedAt datetime default getdate()
)
go

--Tạo bảng tài khoản nhân viên
create table EmployeeAccounts (
	AccountID int identity(1,1) primary key,
	EmployeeID nchar(10) unique foreign key references Employees (EmployeeID),
	Username nvarchar(50),
	PasswordHash nvarchar(255),
	Status int,
	Role nvarchar(50),
	CreatedAt datetime default getdate(),
	UpdatedAt datetime default getdate()
)
go

--Tạo bảng loại phòng
create table TypeRooms (
	TypeRoomID int identity(1,1) primary key,
	TypeRoomName nvarchar(50),
	Quantity int,
	CreatedAt datetime default getdate(),
	UpdatedAt datetime default getdate()
)
go

--Tạo bảng phòng
create table Rooms (
	RoomID int identity(1,1) primary key,
	TypeRoomID int foreign key references TypeRooms (TypeRoomID),
	RoomNumber nvarchar(50),
	Price decimal(10,2),
	Status int,
	CreatedAt datetime default getdate(),
	UpdatedAt datetime default getdate()
)
go

--Tạo bảng khách hàng
create table Customers (
	CustomerID nchar(10) primary key,
	FirstName nvarchar(50),
	LastName nvarchar(50),
	IdentityNumber nvarchar(50),
	PhoneNumber nvarchar(50),
	DateOfBirth date,
	Address nvarchar(255),
	Ward nvarchar(255),
	District nvarchar(255),
	City nvarchar(255),
	INDENTIFY_FIRST_IMG VARBINARY(MAX),
	INDENTIFY_BACK_IMG VARBINARY(MAX),
	CreatedAt datetime default getdate(),
	UpdatedAt datetime default getdate()
)
go

--Tạo bảng hợp đồng
create table Contracts (
	ContractID nchar(50) primary key,
	RoomID int foreign key references Rooms (RoomID),
	CustomerID nchar(10) foreign key references Customers (CustomerID),
	EmployeeID nchar(10) foreign key references Employees (EmployeeID),
	StartDate date,
	EndDate date,
	Deposit decimal(10,2),
	Status nvarchar(50), --Status: Hợp đồng có hiệu lực || Hợp đồng đã hết hạn
	CreatedAt datetime default getdate(),
)
go

--Tạo bảng lịch sử hợp đồng
create table ContractsHistory (
	ContractsHistory int identity(1,1) primary key,
	ContractID nchar(50) foreign key references Contracts (ContractID),
	Content nvarchar(255),
	UpdatedAt datetime default getdate(),
)
go

--Tạo bảng dịch vụ (điện, nước,..)
create table Utilities (
	UtilityID nchar(10) primary key,
	UtilityName nvarchar(50),
	UnitPrice decimal(10,2),
	CreatedAt datetime default getdate(),
	UpdatedAt datetime default getdate()
)
go

--Tạo bảng hóa đơn
create table Bills (
	BillID nchar(50) primary key,
	ContractID nchar(50) foreign key references Contracts (ContractID),
	EmployeeID nchar(10) foreign key references Employees (EmployeeID),
	TotalAmount decimal(10,2),
	PaymentDate date, 
	Status nvarchar(50), --(1): Đang chờ thanh toán (2): Đã thanh toán
	CreatedAt datetime default getdate(),
	UpdatedAt datetime default getdate()
)
go

--Tạo bảng chi tiết hóa đơn
create table BillDetails (
	BillDetailID int identity(1,1) primary key,
	BillID nchar(50) foreign key references Bills (BillID),
	UtilityID nchar(10) foreign key references Utilities (UtilityID),
	Amount decimal(10,2),
	CreatedAt datetime default getdate(),
)
go

--Tạo bảng tỉnh thành
create table Provinces (
	IdProvinces int identity(1,1) primary key,
	NameProvinces nvarchar(255),
)
go

--Tạo bảng quận huyện
create table Districts(
	IdDistricts int identity(1,1) primary key,
	NameDistricts nvarchar(255),
	IdProvinces int foreign key references Provinces (IdProvinces),
)
go

--Tạo bảng phường xã
create table Ward (
	IdWards int identity(1,1) primary key,
	NameWards nvarchar(255),
	IdDistricts int foreign key references Districts (IdDistricts),
)
go

-- Tạo bảng lưu số điện của từng phòng theo tháng
create table ElectricityReadings (
    ReadingID int identity(1,1) primary key,
    ContractID nchar(50) foreign key references Contracts (ContractID), -- Khóa ngoại đến hợp đồng
    MonthYear nvarchar(7), -- Định dạng: 'YYYY-MM' để xác định tháng và năm (VD: '2024-11')
    OldReading decimal(10,2), -- Số điện cũ
    NewReading decimal(10,2), -- Số điện mới
    CreatedAt datetime default getdate(),
    UpdatedAt datetime default getdate()
)
go

-- Tạo bảng lưu số nước của từng phòng theo tháng
create table WaterReadings (
    ReadingID int identity(1,1) primary key,
    ContractID nchar(50) foreign key references Contracts (ContractID), -- Khóa ngoại đến hợp đồng
    MonthYear nvarchar(7), -- Định dạng: 'YYYY-MM' để xác định tháng và năm (VD: '2024-11')
    OldReading decimal(10,2), -- Số nước cũ
    NewReading decimal(10,2), -- Số nước mới
    CreatedAt datetime default getdate(),
    UpdatedAt datetime default getdate()
)
go

-- Tạo bảng nhóm khách hàng
create table CustomerGroups (
    GroupID int identity(1,1) primary key,  -- Khóa chính là GroupID
    ContractID nchar(50) unique,  -- Mỗi hợp đồng chỉ có một nhóm khách hàng
    GroupName nvarchar(255),      -- Tên nhóm khách hàng
    CreatedAt datetime default getdate(),
    UpdatedAt datetime default getdate(),
    foreign key (ContractID) references Contracts (ContractID)  -- Khóa ngoại liên kết với hợp đồng
)
go

-- Tạo bảng liên kết khách hàng với nhóm khách hàng
create table CustomerGroupMembers (
    GroupID int foreign key references CustomerGroups (GroupID),  -- Khóa ngoại liên kết với nhóm khách hàng
    CustomerID nchar(10) foreign key references Customers (CustomerID),  -- Khóa ngoại liên kết với khách hàng
    CreatedAt datetime default getdate(),  -- Thời gian thêm khách hàng vào nhóm
    primary key (GroupID, CustomerID)   -- Khóa chính là sự kết hợp giữa nhóm và khách hàng
)
go

create table CustomerGroups (
    ContractID nchar(50), 
	CustomerID nchar(10) unique foreign key references Customers (CustomerID),
    CreatedAt datetime default getdate(),
    UpdatedAt datetime default getdate(),
    foreign key (ContractID) references Contracts (ContractID),
	primary key(ContractID, CustomerID)
)
go



select * from ElectricityReadings where ContractID = 'CON-20241114005819' order by CreatedAt desc
select * from Utilities
select * from ElectricityReadings
select * from WaterReadings
select * from Employees
select * from Bills
select * from BillDetails
select * from Contracts
select * from CustomerGroups
select * from EmployeeAccounts