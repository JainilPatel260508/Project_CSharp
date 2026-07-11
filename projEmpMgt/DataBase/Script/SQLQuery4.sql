use dbEmp_Mgt
go
Create table Employee
(
	Empid int identity(1,1) Primary key,
	EmpName  varchar(50) not null,
	Dob date,
	MobNo varchar(10),
	DeptId int,
	CreatedDate DateTime,
	ModifyDate DateTime
)

Create table mstDepartment
(
	id smallint  identity(1,1) Primary key,
	DeptName varchar(100)
)

--select * from dbEmp_Mgt.dbo.mstDepartment

Insert into mstDepartment(DeptName)
values('Admin')

Insert into mstDepartment(DeptName)
values('Account')

Insert into mstDepartment(DeptName)
values('Purchase')

Insert into Employee(EmpName,Dob,MobNo,DeptId)
Select 'Jainil','2008-05-26','7990421199',1

Insert into Employee(EmpName,Dob,MobNo,DeptId)
Select 'Shrey','2007-07-04','9544657474',2

Insert into Employee(EmpName,Dob,MobNo,DeptId)
Select 'Meet','2007-06-20','9458745412',1

--Update Employee set EmpName='Meet',Dob = '2007-06-20',MobNo='9458745411', DeptId=1 where Empid=3

--select * from dbEmp_Mgt.dbo.Employee