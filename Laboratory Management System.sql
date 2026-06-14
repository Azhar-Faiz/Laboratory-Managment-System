create database Proj1;

create table NON_ADMIN(
PName varchar(50),
Age int,
Gender varchar(10),
PAddress varchar(100),
Phone_Number varchar(11));

create table ADMIN_T(
username varchar(50),
A_password varchar(50));

CREATE TABLE PATIENT(
Patient_Id INT PRIMARY KEY,
Patient_Name VARCHAR(50),
Age INT,
Gender VARCHAR(10),
Arrival_Date varchar(10),
Patient_Address VARCHAR(100),
Cell_Number varchar(12),
Referred_By VARCHAR(20),
Sample_Type VARCHAR(20)
);



create table TEST(
Test_Id int Primary key,
Test_Name varchar(20),
Test_Price int,
Measuring_Unit varchar(10),
Normal_Range varchar(20));

create table REPORT(
Patient_Id int,
Test_Name varchar(20),
Entry_Date varchar(20),
total int,
discount int,
amount int,
Constraint FK3 Foreign Key(Patient_Id) References PATIENT (Patient_Id) on delete cascade);


create table LAB_TECHNICIAN(
LT_Id INT PRIMARY KEY,
LT_Name VARCHAR(50),
Age INT,
Gender VARCHAR(10),
Degree_Diplome varchar(10),
University varchar(50),
Experience int,
Doctor_Address VARCHAR(100),
Cell_Number varchar(12),
CNIC varchar(20),
Salary int
);


create table EXPENDITURE(
Exp_Date varchar(10),
Electricity_Bill int,
Gas_Bill int,
Water_Bill int,
Machine_Exp int,
Total int);


create table MACHINE(
Machine_Id int PRIMARY KEY,
Company_Name varchar(20),
Machine_Name Varchar(20),
Warrenty int,
Model varchar(20),
Price int,
Purchasing_Date varchar(10),
);

