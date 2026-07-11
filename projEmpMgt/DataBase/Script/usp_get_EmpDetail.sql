-- usp_get_EmpDetail 0
-- usp_get_EmpDetail 1
use dbEmp_Mgt
go
Create or alter proc usp_get_EmpDetail
@EmpId int=0
as
begin
	Begin try
	
	Select Empid,EmpName,cast(Dob as varchar) Dob,MobNo,b.DeptName
	from Employee a
	left join mstDepartment b on a.DeptId=b.Id
	where EmpId= case when @EmpId<>0 then @EmpId else EmpId end

	End try
	BEGIN CATCH
	
	
		SELECT 
		ERROR_NUMBER() AS ErrorNumber,
		ERROR_MESSAGE() AS ErrorMessage,
		ERROR_LINE() AS ErrorLine,
		ERROR_SEVERITY() AS ErrorSeverity,
		ERROR_STATE() AS ErrorState;
	END CATCH;
End