use dbEmp_Mgt
go
CREATE PROCEDURE usp_GetDept
AS
BEGIN
    SELECT * FROM mstDepartment
END
--usp_GetDept
--DROP PROCEDURE usp_GetDept;