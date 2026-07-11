use dbEmp_Mgt
go
--- Select * from Employee
-- usp_save_EmpDetail 3,'Meet Van','2007-06-20','9874563210',3,0
-- usp_save_EmpDetail 0,'Jayesh','1976-09-05','9879513483',3,0
Create or alter proc usp_save_EmpDetail
@EmpId int,
@EmpName varchar(50),
@Dob date,
@MobNo varchar(10),
@DeptId int,
@return int out
as
begin
	Begin try
	BEGIN TRANSACTION;
		if @EmpId=0
		begin
			insert into Employee (EmpName,Dob,MobNo,DeptId,CreatedDate)
			Select @EmpName,@Dob,@MobNo,@DeptId,getdate()
		end
		else
		begin
			update Employee
			set 
				EmpName=@EmpName,
				Dob=@Dob,
				MobNo=@MobNo,
				DeptId=@DeptId,
				ModifyDate=getdate()
			where EmpId=@EmpId
		end
	set @return=1
	commit
	End try
	BEGIN CATCH
		set @return=0
		Rollback
		SELECT 
		ERROR_NUMBER() AS ErrorNumber,
		ERROR_MESSAGE() AS ErrorMessage,
		ERROR_LINE() AS ErrorLine,
		ERROR_SEVERITY() AS ErrorSeverity,
		ERROR_STATE() AS ErrorState;
	END CATCH;
End