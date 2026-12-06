DELETE FROM ParkingLogsHistory;
DELETE FROM ParkingLogAudits;
DELETE FROM ParkingLogs;

-- 2. Clear Dependent Master Tables
DELETE FROM Vehicles;
DELETE FROM Slots;

-- 3. Clear Parent Profile & Account Tables
DELETE FROM Drivers;
DELETE FROM Admins
DELETE FROM Accounts;

DBCC CHECKIDENT ('ParkingLogs', RESEED, 0);
DBCC CHECKIDENT ('ParkingLogsHistory', RESEED, 0);
DBCC CHECKIDENT ('ParkingLogAudits', RESEED, 0);
DBCC CHECKIDENT ('Slots', RESEED, 0);

INSERT INTO Accounts (UserID, Email, Password, Role)
VALUES 
    -- Students
    ('12412345', 'mikaela.arcos@benilde.edu.ph', 'mika123', 'Student'),
    ('12473560', 'juliana.mendoza@benilde.edu.ph', 'juli1234', 'Student'),
    ('12404911', 'julian.tulao@benilde.edu.ph', 'juls2024', 'Student'),
    ('12409876', 'matt.limjoco@benilde.edu.ph', 'jack1234', 'Student'),
    ('12455432', 'enrico.carpena@benilde.edu.ph', 'eni2026', 'Student'),
    ('12488392', 'ashley.careng@benilde.edu.ph', 'ash123', 'Student'),
    ('12033481', 'alessandra.rosa@benilde.edu.ph', 'aless123', 'Student'),
    ('12555667', 'samuel.vy@benilde.edu.ph', 'sammy99', 'Student'),
    ('12277889', 'chloe.santos@benilde.edu.ph', 'chloe2026', 'Student'),
    ('12344332', 'mateo.alonso@benilde.edu.ph', 'mateo123', 'Student'),
    ('12011223', 'gabriel.reyes@benilde.edu.ph', 'gaby2020', 'Student'),
    ('12088990', 'sophia.cruz@benilde.edu.ph', 'sophiPass', 'Student'),
    ('12044556', 'lucas.gonzales@benilde.edu.ph', 'lucas120', 'Student'),
    ('12122334', 'isabella.ramos@benilde.edu.ph', 'bella2021', 'Student'),
    ('12199887', 'ethan.bautista@benilde.edu.ph', 'ethan121', 'Student'),
    ('12144556', 'mia.villanueva@benilde.edu.ph', 'miav2021', 'Student'),
    ('12233445', 'noah.garcia@benilde.edu.ph', 'noah2022', 'Student'),
    ('12288776', 'charlotte.torres@benilde.edu.ph', 'charlie22', 'Student'),
    ('12255667', 'liam.navarro@benilde.edu.ph', 'liam122', 'Student'),
    ('12311223', 'ava.castillo@benilde.edu.ph', 'ava2023', 'Student'),
    ('12377665', 'oliver.aquino@benilde.edu.ph', 'oli1234', 'Student'),
    ('12399001', 'amelia.flores@benilde.edu.ph', 'amelia23', 'Student'),
    ('12422334', 'benjamin.santiago@benilde.edu.ph', 'benj124', 'Student'),
    ('12466778', 'harper.delario@benilde.edu.ph', 'harp2024', 'Student'),
    ('12499112', 'alexander.valdez@benilde.edu.ph', 'alex124', 'Student'),
    ('12511445', 'evelyn.mercado@benilde.edu.ph', 'eve2025', 'Student'),
    ('12588332', 'elijah.ocampo@benilde.edu.ph', 'elijah125', 'Student'),
    ('12566778', 'abigail.sison@benilde.edu.ph', 'abby2025', 'Student'),
    ('12500998', 'james.soriano@benilde.edu.ph', 'james125', 'Student'),
    ('12533445', 'emily.vergara@benilde.edu.ph', 'emily25', 'Student'),

    -- Faculty
    ('20051122', 'joed.goh@benilde.edu.ph', 'dbmaster', 'Faculty'),
    ('20098877', 'eisen.sy@benilde.edu.ph', 'proggadz', 'Faculty'),
    ('20044556', 'jakob.catayoc@benilde.edu.ph', 'legend', 'Faculty'),
    ('20066778', 'alexie.ballon@benilde.edu.ph', 'subnetting', 'Faculty'),
    ('20035925', 'catherine.mojado@benilde.edu.ph', 'isqueen', 'Faculty'),
    ('20021037', 'rogelio.delcano@benilde.edu.ph', 'powerbipro', 'Faculty'),
    ('20017395', 'henry.castro@benilde.edu.ph', 'businessminded', 'Faculty'),
    ('20047829', 'jj.sale@benilde.edu.ph', 'flowchart', 'Faculty'),
    ('20081037', 'ryan.azur@benilde.edu.ph', 'aymami', 'Faculty'),
    ('20082061', 'ruth.simbulan@benilde.edu.ph', 'sixsigma', 'Faculty'),

    -- Admins
    ('90000001', 'bea.admin@benilde.edu.ph', 'adminpass1', 'Admin'),
    ('90000002', 'bianca.admin@benilde.edu.ph', 'adminpass2', 'Admin'),
    ('90000003', 'jethro.admin@benilde.edu.ph', 'adminpass3', 'Admin');
GO

INSERT INTO Drivers (DriverID, LastName, FirstName, ContactNumber)
VALUES 
    -- Students
    ('12412345', 'Arcos', 'Mikaela', '09171234567'),
    ('12473560', 'Mendoza', 'Juliana', '09189876543'),
    ('12404911', 'Tulao', 'Julian', '09191112222'),
    ('12409876', 'Limjoco', 'Matt', '09173334444'),
    ('12455432', 'Carpena', 'Enrico', '09225556666'),
    ('12488392', 'Careng', 'Ashley', '09187778888'),
    ('12033481', 'Rosa', 'Alessandra', '09209990000'),
    ('12555667', 'Vy', 'Samuel', '09178881122'),
    ('12277889', 'Santos', 'Chloe', '09229993344'),
    ('12344332', 'Alonso', 'Mateo', '09181115566'),
    ('12011223', 'Reyes', 'Gabriel', '09172223344'),
    ('12088990', 'Cruz', 'Sophia', '09223334455'),
    ('12044556', 'Gonzales', 'Lucas', '09184445566'),
    ('12122334', 'Ramos', 'Isabella', '09205556677'),
    ('12199887', 'Bautista', 'Ethan', '09176667788'),
    ('12144556', 'Villanueva', 'Mia', '09227778899'),
    ('12233445', 'Garcia', 'Noah', '09188889900'),
    ('12288776', 'Torres', 'Charlotte', '09209991122'),
    ('12255667', 'Navarro', 'Liam', '09171112233'),
    ('12311223', 'Castillo', 'Ava', '09222223344'),
    ('12377665', 'Aquino', 'Oliver', '09183334455'),
    ('12399001', 'Flores', 'Amelia', '09204445566'),
    ('12422334', 'Santiago', 'Benjamin', '09175556677'),
    ('12466778', 'Delario', 'Harper', '09226667788'),
    ('12499112', 'Valdez', 'Alexander', '09187778899'),
    ('12511445', 'Mercado', 'Evelyn', '09208889900'),
    ('12588332', 'Ocampo', 'Elijah', '09179990011'),
    ('12566778', 'Sison', 'Abigail', '09220001122'),
    ('12500998', 'Soriano', 'James', '09181112233'),
    ('12533445', 'Vergara', 'Emily', '09202223344'),

    -- Faculty
    ('20051122', 'Goh', 'Joed', '09170001111'),
    ('20098877', 'Sy', 'Eisen', '09180002222'),
    ('20044556', 'Catayoc', 'Jakob', '09204445555'),
    ('20066778', 'Ballon', 'Alexie', '09176667777'),
    ('20035925', 'Mojado', 'Catherine', '09228889999'),
    ('20021037', 'Del Cano', 'Rogelio', '09181112244'),
    ('20017395', 'Castro', 'Henry', '09203334455'),
    ('20047829', 'Sale', 'JJ', '09175556666'),
    ('20081037', 'Azur', 'Ryan', '09227778888'),
    ('20082061', 'Simbulan', 'Ruth', '09189990000');

-- Admins
INSERT INTO Admins (AdminID, LastName, FirstName, AssignedBuilding)
VALUES 
    ('90000001', 'Botabara', 'Bea', 'SDA'),
    ('90000002', 'Legaspi', 'Bianca', 'ATRI'),
    ('90000003', 'Garcia', 'Jethro', 'AKIC');
GO

INSERT INTO Vehicles (PlateNumber, DriverID, Type)
VALUES 
    -- Students
    ('MIK1234', '12412345', 'Hatchback'),
    ('JUL5678', '12473560', 'Sedan'),
    ('JLN2024', '12404911', 'Motorcycle'),
    ('MAT9876', '12409876', 'SUV'),
    ('ENR5432', '12455432', 'Sedan'),
    ('ASH8839', '12488392', 'Hatchback'),
    ('ALE3481', '12033481', 'Motorcycle'),
    ('SAM5566', '12555667', 'Sedan'),
    ('CHL7788', '12277889', 'Crossover'),
    ('MAT4433', '12344332', 'Sedan'),
    ('GAB1122', '12011223', 'SUV'),
    ('SOP8899', '12088990', 'Sedan'),
    ('LUC4455', '12044556', 'Hatchback'),
    ('ISA1223', '12122334', 'Sedan'),
    ('ETH1998', '12199887', 'Crossover'),
    ('MIA1445', '12144556', 'Motorcycle'),
    ('NOA2233', '12233445', 'SUV'),
    ('CHA2288', '12288776', 'Sedan'),
    ('LIA2255', '12255667', 'Hatchback'),
    ('AVA3112', '12311223', 'Sedan'),
    ('OLI3776', '12377665', 'SUV'),
    ('AME3990', '12399001', 'Crossover'),
    ('BEN4223', '12422334', 'Sedan'),
    ('HAR4667', '12466778', 'Hatchback'),
    ('ALE4991', '12499112', 'SUV'),
    ('EVE5114', '12511445', 'Sedan'),
    ('ELI5883', '12588332', 'Motorcycle'),
    ('ABI5667', '12566778', 'Hatchback'),
    ('JAM5009', '12500998', 'Sedan'),
    ('EMI5334', '12533445', 'Crossover'),

    -- Faculty
    ('JDG2026', '20051122', 'Crossover'),
    ('EIS2026', '20098877', 'Sedan'),
    ('JAK1896', '20044556', 'SUV'),
    ('ALX1899', '20066778', 'Sedan'),
    ('CAT3592', '20035925', 'Hatchback'),
    ('ROG2103', '20021037', 'SUV'),
    ('HEN1739', '20017395', 'Sedan'),
    ('JJS4782', '20047829', 'Crossover'),
    ('RYA8103', '20081037', 'Sedan'),
    ('RUT8206', '20082061', 'SUV');
GO

ALTER TABLE Slots DISABLE TRIGGER TriggerParkingLogAudits;
GO

INSERT INTO Slots (SlotNumber, Building, StudentOrFaculty, IsAvailable)
VALUES 
    -- SDA Campus (25 Slots out of 100 Total)
    -- Student Slots
    ('AS001', 'SDA', 'Student', 1),
    ('AS002', 'SDA', 'Student', 1),
    ('AS003', 'SDA', 'Student', 1),
    ('AS004', 'SDA', 'Student', 1),
    ('AS005', 'SDA', 'Student', 1),
    ('AS006', 'SDA', 'Student', 1),
    ('AS007', 'SDA', 'Student', 1),
    ('AS008', 'SDA', 'Student', 1),
    ('AS009', 'SDA', 'Student', 1),
    ('AS010', 'SDA', 'Student', 1),
    ('AS011', 'SDA', 'Student', 1),
    ('AS012', 'SDA', 'Student', 1),
    ('AS013', 'SDA', 'Student', 1),
    ('AS014', 'SDA', 'Student', 1),
    ('AS015', 'SDA', 'Student', 1),
    -- Faculty Slots
    ('AF001', 'SDA', 'Faculty', 1),
    ('AF002', 'SDA', 'Faculty', 1),
    ('AF003', 'SDA', 'Faculty', 1),
    ('AF004', 'SDA', 'Faculty', 1),
    ('AF005', 'SDA', 'Faculty', 1),
    ('AF006', 'SDA', 'Faculty', 1),
    ('AF007', 'SDA', 'Faculty', 1),
    ('AF008', 'SDA', 'Faculty', 1),
    ('AF009', 'SDA', 'Faculty', 1),
    ('AF010', 'SDA', 'Faculty', 1),

    -- AKIC Campus (18 Slots out of 50 Total)
    -- Student Slots
    ('IS001', 'AKIC', 'Student', 1),
    ('IS002', 'AKIC', 'Student', 1),
    ('IS003', 'AKIC', 'Student', 1),
    ('IS004', 'AKIC', 'Student', 1),
    ('IS005', 'AKIC', 'Student', 1),
    ('IS006', 'AKIC', 'Student', 1),
    ('IS007', 'AKIC', 'Student', 1),
    ('IS008', 'AKIC', 'Student', 1),
    ('IS009', 'AKIC', 'Student', 1),
    ('IS010', 'AKIC', 'Student', 1),
    ('IS011', 'AKIC', 'Student', 1),
    ('IS012', 'AKIC', 'Student', 1),
    -- Faculty Slots
    ('IF001', 'AKIC', 'Faculty', 1),
    ('IF002', 'AKIC', 'Faculty', 1),
    ('IF003', 'AKIC', 'Faculty', 1),
    ('IF004', 'AKIC', 'Faculty', 1),
    ('IF005', 'AKIC', 'Faculty', 1),
    ('IF006', 'AKIC', 'Faculty', 1),

    -- Atrium Campus (10 Slots out of 15 Total)
    -- Student Slots
    ('RS001', 'ATRI', 'Student', 1),
    ('RS002', 'ATRI', 'Student', 1),
    ('RS003', 'ATRI', 'Student', 1),
    ('RS004', 'ATRI', 'Student', 1),
    ('RS005', 'ATRI', 'Student', 1),
    ('RS006', 'ATRI', 'Student', 1),
    -- Faculty Slots
    ('RF001', 'ATRI', 'Faculty', 1),
    ('RF002', 'ATRI', 'Faculty', 1),
    ('RF003', 'ATRI', 'Faculty', 1),
    ('RF004', 'ATRI', 'Faculty', 1);
GO

-- Re-enable the trigger
ALTER TABLE Slots ENABLE TRIGGER TriggerParkingLogAudits;
GO

INSERT INTO ParkingLogs (Slot, PlateNumber, TimeIn, TimeOut)
VALUES 
    -- Past / Completed Parking Sessions (TimeOut IS NOT NULL)
    (1,  'MIK1234', '07:30:00', '10:15:00'), -- AS001
    (2,  'JUL5678', '08:00:00', '11:00:00'), -- AS002
    (3,  'JLN2024', '07:45:00', '09:30:00'), -- AS003
    (4,  'MAT9876', '08:15:00', '12:00:00'), -- AS004
    (5,  'ENR5432', '09:00:00', '13:00:00'), -- AS005
    (16, 'JDG2026', '08:30:00', '12:30:00'), -- AF001
    (17, 'EIS2026', '09:15:00', '14:00:00'), -- AF002
    (18, 'JAK1896', '08:00:00', '11:45:00'), -- AF003
    (26, 'ALE3481', '08:15:00', '11:30:00'), -- IS001
    (27, 'SAM5566', '09:00:00', '12:45:00'), -- IS002
    (38, 'CAT3592', '08:45:00', '13:15:00'), -- IF001
    (44, 'CHL7788', '08:00:00', '10:30:00'), -- RS001
    (45, 'MAT4433', '10:00:00', '12:30:00'), -- RS002
    (50, 'ROG2103', '09:00:00', '14:30:00'), -- RF001

    -- Active / Currently Parked Sessions (TimeOut IS NULL)
    (1,  'MIK1234', '11:00:00', NULL), -- AS001 Occupied
    (3,  'ASH8839', '10:30:00', NULL), -- AS003 Occupied
    (6,  'GAB1122', '12:15:00', NULL), -- AS006 Occupied
    (7,  'SOP8899', '13:00:00', NULL), -- AS007 Occupied
    (16, 'HEN1739', '13:00:00', NULL), -- AF001 Occupied
    (19, 'ALX1899', '10:00:00', NULL), -- AF004 Occupied
    (26, 'LUC4455', '12:00:00', NULL), -- IS001 Occupied
    (28, 'ISA1223', '11:30:00', NULL), -- IS003 Occupied
    (38, 'JJS4782', '14:15:00', NULL), -- IF001 Occupied
    (39, 'RYA8103', '13:30:00', NULL), -- IF002 Occupied
    (44, 'NOA2233', '11:00:00', NULL), -- RS001 Occupied
    (46, 'ETH1998', '13:15:00', NULL), -- RS003 Occupied
    (50, 'RUT8206', '15:00:00', NULL); -- RF001 Occupied
GO

INSERT INTO ParkingLogsHistory (SlotNumber, OldAvailability, NewAvailability, ChangeDate, Admin)
VALUES 
    -- SDA Slots
    ('AS001', 1, 0, '2026-07-25 07:30:00', SYSTEM_USER),
    ('AS001', 0, 1, '2026-07-25 10:15:00', SYSTEM_USER),
    ('AS001', 1, 0, '2026-07-25 11:00:00', SYSTEM_USER),
    ('AS002', 1, 0, '2026-07-25 08:00:00', SYSTEM_USER),
    ('AS002', 0, 1, '2026-07-25 11:00:00', SYSTEM_USER),
    ('AS003', 1, 0, '2026-07-25 07:45:00', SYSTEM_USER),
    ('AS003', 0, 1, '2026-07-25 09:30:00', SYSTEM_USER),
    ('AS003', 1, 0, '2026-07-25 10:30:00', SYSTEM_USER),
    ('AS004', 1, 0, '2026-07-25 08:15:00', SYSTEM_USER),
    ('AS004', 0, 1, '2026-07-25 12:00:00', SYSTEM_USER),
    ('AS005', 1, 0, '2026-07-25 09:00:00', SYSTEM_USER),
    ('AS005', 0, 1, '2026-07-25 13:00:00', SYSTEM_USER),
    ('AS006', 1, 0, '2026-07-25 12:15:00', SYSTEM_USER),
    ('AS007', 1, 0, '2026-07-25 13:00:00', SYSTEM_USER),
    ('AF001', 1, 0, '2026-07-25 08:30:00', SYSTEM_USER),
    ('AF001', 0, 1, '2026-07-25 12:30:00', SYSTEM_USER),
    ('AF001', 1, 0, '2026-07-25 13:00:00', SYSTEM_USER),
    ('AF002', 1, 0, '2026-07-25 09:15:00', SYSTEM_USER),
    ('AF002', 0, 1, '2026-07-25 14:00:00', SYSTEM_USER),
    ('AF003', 1, 0, '2026-07-25 08:00:00', SYSTEM_USER),
    ('AF003', 0, 1, '2026-07-25 11:45:00', SYSTEM_USER),
    ('AF004', 1, 0, '2026-07-25 10:00:00', SYSTEM_USER),

    -- AKIC Slots
    ('IS001', 1, 0, '2026-07-25 08:15:00', SYSTEM_USER),
    ('IS001', 0, 1, '2026-07-25 11:30:00', SYSTEM_USER),
    ('IS001', 1, 0, '2026-07-25 12:00:00', SYSTEM_USER),
    ('IS002', 1, 0, '2026-07-25 09:00:00', SYSTEM_USER),
    ('IS002', 0, 1, '2026-07-25 12:45:00', SYSTEM_USER),
    ('IS003', 1, 0, '2026-07-25 11:30:00', SYSTEM_USER),
    ('IF001', 1, 0, '2026-07-25 08:45:00', SYSTEM_USER),
    ('IF001', 0, 1, '2026-07-25 13:15:00', SYSTEM_USER),
    ('IF001', 1, 0, '2026-07-25 14:15:00', SYSTEM_USER),
    ('IF002', 1, 0, '2026-07-25 13:30:00', SYSTEM_USER),

    -- Atrium Slots
    ('RS001', 1, 0, '2026-07-25 08:00:00', SYSTEM_USER),
    ('RS001', 0, 1, '2026-07-25 10:30:00', SYSTEM_USER),
    ('RS001', 1, 0, '2026-07-25 11:00:00', SYSTEM_USER),
    ('RS002', 1, 0, '2026-07-25 10:00:00', SYSTEM_USER),
    ('RS002', 0, 1, '2026-07-25 12:30:00', SYSTEM_USER),
    ('RS003', 1, 0, '2026-07-25 13:15:00', SYSTEM_USER),
    ('RF001', 1, 0, '2026-07-25 09:00:00', SYSTEM_USER),
    ('RF001', 0, 1, '2026-07-25 14:30:00', SYSTEM_USER),
    ('RF001', 1, 0, '2026-07-25 15:00:00', SYSTEM_USER);
GO

INSERT INTO ParkingLogAudits (SlotNumber, Building, ModifiedDate, ModifiedBy, AppName, OperationType)
VALUES 
    -- SDA Audits
    ('AS001', 'SDA', '2026-07-25 07:30:00', 'SYSTEM_USER', 'APP_NAME', 'I'),
    ('AS001', 'SDA', '2026-07-25 10:15:00', 'SYSTEM_USER', 'APP_NAME', 'U'),
    ('AS001', 'SDA', '2026-07-25 11:00:00', 'SYSTEM_USER', 'APP_NAME', 'I'),
    ('AS002', 'SDA', '2026-07-25 08:00:00', 'SYSTEM_USER', 'APP_NAME', 'I'),
    ('AS002', 'SDA', '2026-07-25 11:00:00', 'SYSTEM_USER', 'APP_NAME', 'U'),
    ('AS003', 'SDA', '2026-07-25 07:45:00', 'SYSTEM_USER', 'APP_NAME', 'I'),
    ('AS003', 'SDA', '2026-07-25 09:30:00', 'SYSTEM_USER', 'APP_NAME', 'U'),
    ('AS003', 'SDA', '2026-07-25 10:30:00', 'SYSTEM_USER', 'APP_NAME', 'I'),
    ('AS004', 'SDA', '2026-07-25 08:15:00', 'SYSTEM_USER', 'APP_NAME', 'I'),
    ('AS004', 'SDA', '2026-07-25 12:00:00', 'SYSTEM_USER', 'APP_NAME', 'U'),
    ('AS005', 'SDA', '2026-07-25 09:00:00', 'SYSTEM_USER', 'APP_NAME', 'I'),
    ('AS005', 'SDA', '2026-07-25 13:00:00', 'SYSTEM_USER', 'APP_NAME', 'U'),
    ('AS006', 'SDA', '2026-07-25 12:15:00', 'SYSTEM_USER', 'APP_NAME', 'I'),
    ('AS007', 'SDA', '2026-07-25 13:00:00', 'SYSTEM_USER', 'APP_NAME', 'I'),
    ('AF001', 'SDA', '2026-07-25 08:30:00', 'SYSTEM_USER', 'APP_NAME', 'I'),
    ('AF001', 'SDA', '2026-07-25 12:30:00', 'SYSTEM_USER', 'APP_NAME', 'U'),
    ('AF001', 'SDA', '2026-07-25 13:00:00', 'SYSTEM_USER', 'APP_NAME', 'I'),
    ('AF002', 'SDA', '2026-07-25 09:15:00', 'SYSTEM_USER', 'APP_NAME', 'I'),
    ('AF002', 'SDA', '2026-07-25 14:00:00', 'SYSTEM_USER', 'APP_NAME', 'U'),
    ('AF003', 'SDA', '2026-07-25 08:00:00', 'SYSTEM_USER', 'APP_NAME', 'I'),
    ('AF003', 'SDA', '2026-07-25 11:45:00', 'SYSTEM_USER', 'APP_NAME', 'U'),
    ('AF004', 'SDA', '2026-07-25 10:00:00', 'SYSTEM_USER', 'APP_NAME', 'I'),

    -- AKIC Audits
    ('IS001', 'AKIC', '2026-07-25 08:15:00', 'SYSTEM_USER', 'APP_NAME', 'I'),
    ('IS001', 'AKIC', '2026-07-25 11:30:00', 'SYSTEM_USER', 'APP_NAME', 'U'),
    ('IS001', 'AKIC', '2026-07-25 12:00:00', 'SYSTEM_USER', 'APP_NAME', 'I'),
    ('IS002', 'AKIC', '2026-07-25 09:00:00', 'SYSTEM_USER', 'APP_NAME', 'I'),
    ('IS002', 'AKIC', '2026-07-25 12:45:00', 'SYSTEM_USER', 'APP_NAME', 'U'),
    ('IS003', 'AKIC', '2026-07-25 11:30:00', 'SYSTEM_USER', 'APP_NAME', 'I'),
    ('IF001', 'AKIC', '2026-07-25 08:45:00', 'SYSTEM_USER', 'APP_NAME', 'I'),
    ('IF001', 'AKIC', '2026-07-25 13:15:00', 'SYSTEM_USER', 'APP_NAME', 'U'),
    ('IF001', 'AKIC', '2026-07-25 14:15:00', 'SYSTEM_USER', 'APP_NAME', 'I'),
    ('IF002', 'AKIC', '2026-07-25 13:30:00', 'SYSTEM_USER', 'APP_NAME', 'I'),

    -- Atrium Audits
    ('RS001', 'ATRI', '2026-07-25 08:00:00', 'SYSTEM_USER', 'APP_NAME', 'I'),
    ('RS001', 'ATRI', '2026-07-25 10:30:00', 'SYSTEM_USER', 'APP_NAME', 'U'),
    ('RS001', 'ATRI', '2026-07-25 11:00:00', 'SYSTEM_USER', 'APP_NAME', 'I'),
    ('RS002', 'ATRI', '2026-07-25 10:00:00', 'SYSTEM_USER', 'APP_NAME', 'I'),
    ('RS002', 'ATRI', '2026-07-25 12:30:00', 'SYSTEM_USER', 'APP_NAME', 'U'),
    ('RS003', 'ATRI', '2026-07-25 13:15:00', 'SYSTEM_USER', 'APP_NAME', 'I'),
    ('RF001', 'ATRI', '2026-07-25 09:00:00', 'SYSTEM_USER', 'APP_NAME', 'I'),
    ('RF001', 'ATRI', '2026-07-25 14:30:00', 'SYSTEM_USER', 'APP_NAME', 'U'),
    ('RF001', 'ATRI', '2026-07-25 15:00:00', 'SYSTEM_USER', 'APP_NAME', 'I');
GO
