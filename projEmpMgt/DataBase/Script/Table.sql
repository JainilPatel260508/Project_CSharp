use dbEmp_Mgt
go
--use ReportServerTempDB
--go

Create table Employee
(
	Empid int identity(1,1) Primary key,
	EmpName varchar(50) not null,
	Dob date,
	MobNo varchar(10),
	DeptId int,	
	CreatedDate Datetime,
	ModifyDate DateTime
)

Create table Student
(
	Rollno int identity(1,1) Primary key,
	StudName varchar(50) not null,
	Dob date,
	MobNo varchar(10),
	SemNo smallint,	
	CreatedDate Datetime,
	ModifyDate DateTime
)

Insert into Student(StudName,Dob,MobNo,SemNo)
Select 'Jainil','2008-05-26','9856232599',1

--select @@IDENTITY
Insert into Student(StudName,Dob,MobNo,SemNo)
values ('Meet','2007-06-20','987456321',2)

Insert into Student(StudName,Dob,MobNo,SemNo)
Select 'Shrey','2007-07-04','9316700822',1

Insert into Student(StudName,Dob,MobNo,SemNo)
Select 'Jay','1976-07-04','9879513483',6



Create table mstDepartment
(
	id smallint  identity(1,1) Primary key,
	DeptName varchar(100)
)

-- Select * from dbEmp_Mst.dbo.mstdepartment
--truncate table mstDepartment
Select *from mstDepartment
Insert into mstDepartment (DeptName)
values ('Purchase')

insert into mstDepartment (DeptName)
Select 'Account'

insert into mstDepartment (DeptName)
Select 'Admin'

Insert into Employee(EmpName,Dob,MobNo,DeptId)
Select 'Shrey','2007-07-04','9316700822',1

Select * from Employee

/*update Employee
set EmpName='Moksh',dob='2007-05-12',MobNo='986532147',DeptId=2
where EmpId=4*/

/*Delete from Employee where Empid=2*/

/*
Insert into Employee(EmpName,Dob,MobNo,DeptId)
Select 'Jainil','2008-05-26','9856232546',2
*/
--select @@IDENTITY
Insert into Employee(EmpName,Dob,MobNo,DeptId)
values ('Meet','2007-06-20','987456321',9)

Select * from mstDepartment
Select EmpName,Dob,MobNo,DeptId from Employee
Select * from Student

Select EmpName,MobNo
from Employee
union
Select StudName,MobNo
from Student

Select EmpName,MobNo
from Employee
Intersect
Select StudName,MobNo
from Student

Select EmpName,MobNo
from Employee
EXCEPT
Select StudName,MobNo
from Student

Select StudName,MobNo
from Student
EXCEPT
Select EmpName,MobNo
from Employee



Select EmpName,Dob,MobNo,DeptId,b.DeptName 
from Employee as a
join mstDepartment b on a.DeptId=b.id
order by 1,dob desc
--as b on a.DeptId=b.id

/*
--Table Data
Select 
insert 
Delete
Update
--Multiple table
	--> Join
		--> Inner join
		--> Left join
		--> Right join
		--> Cross join

--Table 
--Physical table
Altere table 
Trucate Table
drop table

--Logical table
View 

--Transation
Store Procedure
	get
	save/update
	delete
	
Function
	--> 
*/



