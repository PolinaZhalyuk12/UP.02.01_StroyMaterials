/* База данных ООО «СтройМатериалы» (MS SQL Server) */
USE master;
GO
IF DB_ID(N'StroyMaterials') IS NOT NULL
BEGIN
    ALTER DATABASE StroyMaterials SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE StroyMaterials;
END
GO
CREATE DATABASE StroyMaterials;
GO
USE StroyMaterials;
GO

CREATE TABLE Roles (
    RoleId   INT IDENTITY(1,1) PRIMARY KEY,
    RoleName NVARCHAR(50) NOT NULL UNIQUE
);

CREATE TABLE Users (
    UserId   INT IDENTITY(1,1) PRIMARY KEY,
    RoleId   INT NOT NULL,
    FullName NVARCHAR(150) NOT NULL,
    Login    NVARCHAR(100) NOT NULL UNIQUE,
    Password NVARCHAR(50)  NOT NULL,
    CONSTRAINT FK_Users_Roles FOREIGN KEY (RoleId) REFERENCES Roles(RoleId)
);

CREATE TABLE Categories (
    CategoryId   INT IDENTITY(1,1) PRIMARY KEY,
    CategoryName NVARCHAR(100) NOT NULL UNIQUE
);

CREATE TABLE Manufacturers (
    ManufacturerId   INT IDENTITY(1,1) PRIMARY KEY,
    ManufacturerName NVARCHAR(100) NOT NULL UNIQUE
);

CREATE TABLE Suppliers (
    SupplierId   INT IDENTITY(1,1) PRIMARY KEY,
    SupplierName NVARCHAR(100) NOT NULL UNIQUE
);

CREATE TABLE Units (
    UnitId   INT IDENTITY(1,1) PRIMARY KEY,
    UnitName NVARCHAR(20) NOT NULL UNIQUE
);

CREATE TABLE Products (
    ProductId      INT IDENTITY(1,1) PRIMARY KEY,
    Article        NVARCHAR(20)  NOT NULL UNIQUE,
    ProductName    NVARCHAR(250) NOT NULL,
    UnitId         INT NOT NULL,
    Price          DECIMAL(10,2) NOT NULL,
    SupplierId     INT NOT NULL,
    ManufacturerId INT NOT NULL,
    CategoryId     INT NOT NULL,
    Discount       DECIMAL(5,2)  NOT NULL DEFAULT 0,
    Stock          INT NOT NULL DEFAULT 0,
    Description    NVARCHAR(MAX) NULL,
    Photo          NVARCHAR(260) NULL,
    CONSTRAINT CK_Products_Price    CHECK (Price >= 0),
    CONSTRAINT CK_Products_Stock    CHECK (Stock >= 0),
    CONSTRAINT CK_Products_Discount CHECK (Discount BETWEEN 0 AND 100),
    CONSTRAINT FK_Products_Units         FOREIGN KEY (UnitId)         REFERENCES Units(UnitId),
    CONSTRAINT FK_Products_Suppliers     FOREIGN KEY (SupplierId)     REFERENCES Suppliers(SupplierId),
    CONSTRAINT FK_Products_Manufacturers FOREIGN KEY (ManufacturerId) REFERENCES Manufacturers(ManufacturerId),
    CONSTRAINT FK_Products_Categories    FOREIGN KEY (CategoryId)     REFERENCES Categories(CategoryId)
);

CREATE TABLE PickupPoints (
    PickupPointId INT IDENTITY(1,1) PRIMARY KEY,
    Address       NVARCHAR(200) NOT NULL
);

CREATE TABLE OrderStatuses (
    StatusId   INT IDENTITY(1,1) PRIMARY KEY,
    StatusName NVARCHAR(50) NOT NULL UNIQUE
);

CREATE TABLE Orders (
    OrderId       INT IDENTITY(1,1) PRIMARY KEY,
    OrderDate     DATE NOT NULL,
    DeliveryDate  DATE NOT NULL,
    PickupPointId INT NOT NULL,
    UserId        INT NOT NULL,
    ReceiveCode   INT NOT NULL,
    StatusId      INT NOT NULL,
    CONSTRAINT CK_Orders_Dates CHECK (DeliveryDate >= OrderDate),
    CONSTRAINT FK_Orders_PickupPoints  FOREIGN KEY (PickupPointId) REFERENCES PickupPoints(PickupPointId),
    CONSTRAINT FK_Orders_Users         FOREIGN KEY (UserId)        REFERENCES Users(UserId),
    CONSTRAINT FK_Orders_OrderStatuses FOREIGN KEY (StatusId)      REFERENCES OrderStatuses(StatusId)
);

CREATE TABLE OrderItems (
    OrderId   INT NOT NULL,
    ProductId INT NOT NULL,
    Quantity  INT NOT NULL,
    CONSTRAINT PK_OrderItems PRIMARY KEY (OrderId, ProductId),
    CONSTRAINT CK_OrderItems_Quantity CHECK (Quantity > 0),
    CONSTRAINT FK_OrderItems_Orders   FOREIGN KEY (OrderId)   REFERENCES Orders(OrderId) ON DELETE CASCADE,
    CONSTRAINT FK_OrderItems_Products FOREIGN KEY (ProductId) REFERENCES Products(ProductId)
);
GO

SET IDENTITY_INSERT Roles ON;
INSERT INTO Roles (RoleId, RoleName) VALUES
    (1, N'Администратор'),
    (2, N'Менеджер'),
    (3, N'Авторизированный клиент');
SET IDENTITY_INSERT Roles OFF;
GO

SET IDENTITY_INSERT Users ON;
INSERT INTO Users (UserId, RoleId, FullName, Login, Password) VALUES
    (1, 1, N'Ворсин Петр Евгеньевич', N'94d5ous@gmail.com', N'uzWC67'),
    (2, 1, N'Старикова Елена Павловна', N'uth4iz@mail.com', N'2L6KZG'),
    (3, 1, N'Одинцов Серафим Артёмович', N'yzls62@outlook.com', N'JlFRCZ'),
    (4, 2, N'Степанов Михаил Артёмович', N'1diph5e@tutanota.com', N'8ntwUp'),
    (5, 2, N'Ворсин Петр Евгеньевич', N'tjde7c@yahoo.com', N'YOyhfR'),
    (6, 2, N'Старикова Елена Павловна', N'wpmrc3do@tutanota.com', N'RSbvHv'),
    (7, 3, N'Михайлюк Анна Вячеславовна', N'5d4zbu@tutanota.com', N'rwVDh9'),
    (8, 3, N'Ситдикова Елена Анатольевна', N'ptec8ym@yahoo.com', N'LdNyos'),
    (9, 3, N'Никифорова Весения Николаевна', N'1qz4kw@mail.com', N'gynQMT'),
    (10, 3, N'Сазонов Руслан Германович', N'4np6se@mail.com', N'AtnDjr');
SET IDENTITY_INSERT Users OFF;
GO

SET IDENTITY_INSERT Categories ON;
INSERT INTO Categories (CategoryId, CategoryName) VALUES
    (1, N'Общестроительные материалы'),
    (2, N'Стеновые и фасадные материалы'),
    (3, N'Сухие строительные смеси и гидроизоляция'),
    (4, N'Ручной инструмент'),
    (5, N'Защита лица, глаз, головы');
SET IDENTITY_INSERT Categories OFF;
GO

SET IDENTITY_INSERT Manufacturers ON;
INSERT INTO Manufacturers (ManufacturerId, ManufacturerName) VALUES
    (1, N'М500'),
    (2, N'Изостронг'),
    (3, N'Knauf'),
    (4, N'MixMaster'),
    (5, N'ЛСР'),
    (6, N'ВОЛМА'),
    (7, N'Vinylon'),
    (8, N'Павловский завод'),
    (9, N'Weber'),
    (10, N'Hesler'),
    (11, N'Armero'),
    (12, N'Wenzo Roma'),
    (13, N'KILIMGRIN'),
    (14, N'Исток'),
    (15, N'RUIZ'),
    (16, N'Husqvarna'),
    (17, N'Delta');
SET IDENTITY_INSERT Manufacturers OFF;
GO

SET IDENTITY_INSERT Suppliers ON;
INSERT INTO Suppliers (SupplierId, SupplierName) VALUES
    (1, N'М500'),
    (2, N'Изостронг'),
    (3, N'Knauf'),
    (4, N'MixMaster'),
    (5, N'ЛСР'),
    (6, N'ВОЛМА'),
    (7, N'Vinylon'),
    (8, N'Павловский завод'),
    (9, N'Weber'),
    (10, N'Hesler'),
    (11, N'Armero'),
    (12, N'Wenzo Roma'),
    (13, N'KILIMGRIN'),
    (14, N'Исток'),
    (15, N'RUIZ'),
    (16, N'Husqvarna'),
    (17, N'Delta');
SET IDENTITY_INSERT Suppliers OFF;
GO

SET IDENTITY_INSERT Units ON;
INSERT INTO Units (UnitId, UnitName) VALUES
    (1, N'шт.');
SET IDENTITY_INSERT Units OFF;
GO

SET IDENTITY_INSERT Products ON;
INSERT INTO Products (ProductId, Article, ProductName, UnitId, Price, SupplierId, ManufacturerId, CategoryId, Discount, Stock, Description, Photo) VALUES
    (1, N'PMEZMH', N'Цемент', 1, 440, 1, 1, 1, 8, 34, N'Цемент Евроцемент М500 Д0 ЦЕМ I 42,5 50 кг', N'Images/products/PMEZMH.jpg'),
    (2, N'BPV4MM', N'Пленка техническая', 1, 8, 2, 2, 1, 8, 2, N'Пленка техническая полиэтиленовая Изостронг 60 мк 3 м рукав 1,5 м, пог.м', N'Images/products/BPV4MM.jpg'),
    (3, N'JVL42J', N'Пленка техническая', 1, 13, 2, 2, 1, 4, 34, N'Пленка техническая полиэтиленовая Изостронг 100 мк 3 м рукав 1,5 м, пог.м', N'Images/products/JVL42J.jpg'),
    (4, N'F895RB', N'Песок строительный', 1, 102, 3, 3, 1, 6, 7, N'Песок строительный 50 кг', N'Images/products/F895RB.jpg'),
    (5, N'3XBOTN', N'Керамзит фракция', 1, 110, 4, 4, 1, 5, 21, N'Керамзит фракция 10-20 мм 0,05 куб.м', N'Images/products/3XBOTN.jpg'),
    (6, N'3L7RCZ', N'Газобетон', 1, 7400, 5, 5, 2, 2, 20, N'Газобетон ЛСР 100х250х625 мм D400', N'Images/products/3L7RCZ.jpg'),
    (7, N'S72AM3', N'Пазогребневая плита', 1, 500, 6, 6, 2, 5, 35, N'Пазогребневая плита ВОЛМА Гидро 667х500х80 мм полнотелая', N'Images/products/S72AM3.jpg'),
    (8, N'2G3280', N'Угол наружный', 1, 795, 7, 7, 2, 9, 20, N'Угол наружный Vinylon 3050 мм серо-голубой', N'Images/products/2G3280.jpg'),
    (9, N'MIO8YV', N'Кирпич', 1, 30, 6, 6, 2, 9, 31, N'Кирпич рядовой Боровичи полнотелый М150 250х120х65 мм 1NF', N'Images/products/MIO8YV.jpg'),
    (10, N'UER2QD', N'Скоба для пазогребневой плиты', 1, 25, 3, 3, 2, 8, 27, N'Скоба для пазогребневой плиты Knauf С1 120х100 мм', N'Images/products/UER2QD.jpg'),
    (11, N'ZR70B4', N'Кирпич', 1, 16, 8, 8, 2, 3, 0, N'Кирпич рядовой силикатный Павловский завод полнотелый М200 250х120х65 мм 1NF', NULL),
    (12, N'LPDDM4', N'Штукатурка гипсовая', 1, 500, 3, 3, 3, 6, 38, N'Штукатурка гипсовая Knauf Ротбанд 30 кг', NULL),
    (13, N'LQ48MW', N'Штукатурка гипсовая', 1, 462, 9, 9, 3, 6, 33, N'Штукатурка гипсовая Knauf МП-75 машинная 30 кг', NULL),
    (14, N'O43COU', N'Шпаклевка', 1, 750, 6, 6, 3, 1, 16, N'Шпаклевка полимерная Weber.vetonit LR + для сухих помещений белая 20 кг', NULL),
    (15, N'M26EXW', N'Клей для плитки, керамогранита и камня', 1, 340, 3, 3, 3, 8, 0, N'Клей для плитки, керамогранита и камня Крепс Усиленный серый (класс С1) 25 кг', NULL),
    (16, N'K0YACK', N'Смесь цементно-песчаная', 1, 160, 4, 4, 3, 8, 19, N'Смесь цементно-песчаная (ЦПС) 300 по ТУ MixMaster Универсал 25 кг', NULL),
    (17, N'ASPXSG', N'Ровнитель', 1, 711, 9, 9, 3, 10, 20, N'Ровнитель (наливной пол) финишный Weber.vetonit 4100 самовыравнивающийся высокопрочный 20 кг', NULL),
    (18, N'ZKQ5FF', N'Лезвие для ножа', 1, 65, 10, 10, 4, 6, 6, N'Лезвие для ножа Hesler 18 мм прямое (10 шт.)', NULL),
    (19, N'4WZEOT', N'Лезвие для ножа', 1, 110, 11, 11, 4, 6, 17, N'Лезвие для ножа Armero 18 мм прямое (10 шт.)', NULL),
    (20, N'4JR1HN', N'Шпатель', 1, 26, 10, 10, 4, 6, 7, N'Шпатель малярный 100 мм с пластиковой ручкой', NULL),
    (21, N'Z3XFSP', N'Нож строительный', 1, 63, 10, 10, 4, 8, 5, N'Нож строительный Hesler 18 мм с ломающимся лезвием пластиковый корпус', NULL),
    (22, N'I6MH89', N'Валик', 1, 326, 12, 12, 4, 12, 3, N'Валик Wenzo Roma полиакрил 250 мм ворс 18 мм для красок грунтов и антисептиков на водной основе с рукояткой', NULL),
    (23, N'83M5ME', N'Кисть', 1, 122, 11, 11, 4, 9, 26, N'Кисть плоская смешанная щетина 100х12 мм для красок и антисептиков на водной основе', NULL),
    (24, N'61PGH3', N'Очки защитные', 1, 184, 13, 13, 5, 6, 25, N'Очки защитные Delta Plus KILIMANDJARO (KILIMGRIN) открытые с прозрачными линзами', NULL),
    (25, N'GN6ICZ', N'Каска защитная', 1, 154, 14, 14, 5, 15, 8, N'Каска защитная Исток (КАС001О) оранжевая', NULL),
    (26, N'Z3LO0U', N'Очки защитные', 1, 228, 15, 15, 5, 9, 11, N'Очки защитные Delta Plus RUIZ (RUIZ1VI) закрытые с прозрачными линзами', NULL),
    (27, N'QHNOKR', N'Маска защитная', 1, 251, 14, 14, 5, 2, 22, N'Маска защитная Исток (ЩИТ001) ударопрочная и термостойкая', NULL),
    (28, N'EQ6RKO', N'Подшлемник', 1, 36, 16, 16, 5, 17, 22, N'Подшлемник для каски одноразовый', NULL),
    (29, N'81F1WG', N'Каска защитная', 1, 1500, 17, 17, 5, 2, 13, N'Каска защитная Delta Plus BASEBALL DIAMOND V UP (DIAM5UPBCFLBS) белая', NULL),
    (30, N'0YGHZ7', N'Очки защитные', 1, 700, 16, 16, 5, 9, 36, N'Очки защитные Husqvarna Clear (5449638-01) открытые с прозрачными линзами', NULL);
SET IDENTITY_INSERT Products OFF;
GO

SET IDENTITY_INSERT PickupPoints ON;
INSERT INTO PickupPoints (PickupPointId, Address) VALUES
    (1, N'420151, г. Лесной, ул. Вишневая, 32'),
    (2, N'125061, г. Лесной, ул. Подгорная, 8'),
    (3, N'630370, г. Лесной, ул. Шоссейная, 24'),
    (4, N'400562, г. Лесной, ул. Зеленая, 32'),
    (5, N'614510, г. Лесной, ул. Маяковского, 47'),
    (6, N'410542, г. Лесной, ул. Светлая, 46'),
    (7, N'620839, г. Лесной, ул. Цветочная, 8'),
    (8, N'443890, г. Лесной, ул. Коммунистическая, 1'),
    (9, N'603379, г. Лесной, ул. Спортивная, 46'),
    (10, N'603721, г. Лесной, ул. Гоголя, 41'),
    (11, N'410172, г. Лесной, ул. Северная, 13'),
    (12, N'614611, г. Лесной, ул. Молодежная, 50'),
    (13, N'454311, г. Лесной, ул. Новая, 19'),
    (14, N'660007, г. Лесной, ул. Октябрьская, 19'),
    (15, N'603036, г. Лесной, ул. Садовая, 4'),
    (16, N'394060, г. Лесной, ул. Фрунзе, 43'),
    (17, N'410661, г. Лесной, ул. Школьная, 50'),
    (18, N'625590, г. Лесной, ул. Коммунистическая, 20'),
    (19, N'625683, г. Лесной, ул. 8 Марта'),
    (20, N'450983, г. Лесной, ул. Комсомольская, 26'),
    (21, N'394782, г. Лесной, ул. Чехова, 3'),
    (22, N'603002, г. Лесной, ул. Дзержинского, 28'),
    (23, N'450558, г. Лесной, ул. Набережная, 30'),
    (24, N'344288, г. Лесной, ул. Чехова, 1'),
    (25, N'614164, г. Лесной, ул. Степная, 30'),
    (26, N'394242, г. Лесной, ул. Коммунистическая, 43'),
    (27, N'660540, г. Лесной, ул. Солнечная, 25'),
    (28, N'125837, г. Лесной, ул. Шоссейная, 40'),
    (29, N'125703, г. Лесной, ул. Партизанская, 49'),
    (30, N'625283, г. Лесной, ул. Победы, 46'),
    (31, N'614753, г. Лесной, ул. Полевая, 35'),
    (32, N'426030, г. Лесной, ул. Маяковского, 44'),
    (33, N'450375, г. Лесной, ул. Клубная, 44'),
    (34, N'625560, г. Лесной, ул. Некрасова, 12'),
    (35, N'630201, г. Лесной, ул. Комсомольская, 17'),
    (36, N'190949, г. Лесной, ул. Мичурина, 26');
SET IDENTITY_INSERT PickupPoints OFF;
GO

SET IDENTITY_INSERT OrderStatuses ON;
INSERT INTO OrderStatuses (StatusId, StatusName) VALUES
    (1, N'Завершен'),
    (2, N'Новый');
SET IDENTITY_INSERT OrderStatuses OFF;
GO

SET IDENTITY_INSERT Orders ON;
INSERT INTO Orders (OrderId, OrderDate, DeliveryDate, PickupPointId, UserId, ReceiveCode, StatusId) VALUES
    (1, N'2025-02-27', N'2025-04-20', 1, 7, 901, 1),
    (2, N'2024-09-28', N'2025-04-21', 11, 8, 902, 1),
    (3, N'2025-03-21', N'2025-04-22', 2, 9, 903, 1),
    (4, N'2025-02-20', N'2025-04-23', 11, 10, 904, 1),
    (5, N'2025-03-17', N'2025-04-24', 2, 7, 905, 1),
    (6, N'2025-03-01', N'2025-04-25', 15, 8, 906, 1),
    (7, N'2025-02-28', N'2025-04-26', 3, 9, 907, 1),
    (8, N'2025-03-31', N'2025-04-27', 19, 10, 908, 2),
    (9, N'2025-04-02', N'2025-04-28', 5, 9, 909, 2),
    (10, N'2025-04-03', N'2025-04-29', 19, 10, 910, 2);
SET IDENTITY_INSERT Orders OFF;
GO

INSERT INTO OrderItems (OrderId, ProductId, Quantity) VALUES
    (1, 1, 2),
    (1, 2, 2),
    (2, 3, 1),
    (2, 4, 1),
    (3, 5, 10),
    (3, 6, 10),
    (4, 7, 5),
    (4, 8, 4),
    (5, 9, 2),
    (5, 10, 2),
    (6, 11, 1),
    (6, 12, 1),
    (7, 13, 10),
    (7, 14, 10),
    (8, 15, 5),
    (8, 16, 4),
    (9, 17, 5),
    (9, 18, 1),
    (10, 19, 5),
    (10, 20, 5);
GO
