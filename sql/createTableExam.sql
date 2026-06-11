-- create table Patient_tab (
--     id INTEGER identity(1, 1) PRIMARY KEY,
--     login nvarchar(100) UNIQUE,
--     password NVARCHAR(100)
-- )

-- create table Service_tab (
--     id int identity(1, 1) PRIMARY KEY,
--     name nvarchar(100),
--     price decimal
-- )

-- CREATE table exam.dbo.Application_tab (
--     id int identity(1, 1) primary key,
--     patient_id int,
--     foreign key (patient_id) references Patient_tab(id),
--     cost DECIMAL,
--     date DATETIME
-- )

-- drop TABLE exam.dbo.Application_service_tab;
-- drop table exam.dbo.Application_tab;

-- ALTER TABLE exam.dbo.Application_tab ALTER COLUMN date DATETIME;
-- DELETE from exam.dbo.Application_service_tab;
-- DELETE FROM exam.dbo.Application_tab;
-- SELECT * from exam.dbo.Service_tab;
SELECT * FROM exam.dbo.Application_tab;
-- SELECT TOP 1 * FROM exam.dbo.Application_tab 
-- SELECT * from exam.dbo.Application_tab WHERE id=1010;
-- SELECT * FROM exam.dbo.Application_service_tab;
-- select * from exam.dbo.Service_tab;

-- create TABLE exam.dbo.Application_service_tab (
--     id int identity(1, 1) primary key,
--     application_id int,
--     FOREIGN KEY (application_id) REFERENCES Application_tab(id),
--     service_id int,
--     foreign key (service_id) REFERENCES Service_tab(id)
-- )

-- insert into Patient_tab (login, password) values 
-- (N'test@mail.ru', N'test'),
-- (N'test2@mail.ru', N'test2');

-- insert into Service_tab (name, price) values 
-- (N'Удаление зуба', 1200),
-- (N'Установка пломб', 1500),
-- (N'Лечение кариеса', 1000),
-- (N'Очистка зубов', 800);

-- insert into Application_tab (patient_id, date) values 
-- (1, '2026-05-23 12:20'),
-- (2, '2026-06-21 13:35')