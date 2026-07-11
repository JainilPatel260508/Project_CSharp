use dbEmp_Mgt
go

CREATE PROCEDURE usp_DeleteEmployee
    @EmpId INT
AS
BEGIN
    -- Optional: check if record exists
    IF EXISTS (SELECT 1 FROM Employee WHERE EmpId=@EmpId)
    BEGIN
        DELETE FROM Employee
        WHERE EmpId = @EmpId;
        return 1;    
    END
    ELSE
    BEGIN
        return 0;
    END
END;
-- Select * from Employee
--DROP PROCEDURE usp_DeleteEmployee
--usp_DeleteEmployee 2