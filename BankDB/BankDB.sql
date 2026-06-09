create database BankDB


use BankDB

create table Accounts(ID int identity(1,1) primary key, AccountHolder varchar(100), Balance decimal(10,2));

exec sp_help 'Accounts';

insert into Accounts (AccountHolder, Balance) values('Jochim', 10000.00);

insert into Accounts (AccountHolder, Balance) values
('Alice Johnson', 1500.00),
('Bob Smith', 2450.00),
('Charlie Davis', 500.00),
('Diana Lee', 3200.00),
('Ethan Brown', 780.00);




select * from Accounts