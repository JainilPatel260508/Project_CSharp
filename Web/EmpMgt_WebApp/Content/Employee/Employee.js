$(document).ready(function () {
    GetEmployee();
    fetchDept();
});

function GetEmployee()
{
    $.ajax({
        url: "/Home/GetEmployeeDetail?EmpId=" + 0,
        type: "GET",
        dataType: "json",
        async: true,
        contentType: "application/json",
        success: function (data) {
            if (data != null) {
                BindEmpGrid(data);
            }
            else {
                console.log("not found");
            }
        },
        error: function (error) {
            console.log(error);
        }
    })
       
}
function BindEmpGrid(dataSet)
{
        var empgrid = new DataTable('#grdEmp', {
            data: dataSet,
            columns:
            [
                { data: 'EmpId', title: 'Emp Id' },
                { data: 'EmpName', title: 'Emp Name' },
                { data: 'Dob', title: 'Date Of Birth' },
                { data: 'MobNo', title: 'Mob. No.' },
                { data: 'DeptName', title: 'Dept. Name' },
                {   title: 'Action',
                    data: 'EmpId',
                    orderable: false,
                    searchable: false,
                    render: function (data, type, row, meta) {
                        return `
                        <a onclick="window.location.href='/Home/Form?EmpId=${data}'" class="btn btn-sm btn-warning">Edit</a>
                        <a class="btn btn-sm btn-danger" onclick="EmpDelete(${data})">Delete</a>`;
                    }
                }
            ]
        });
}
function EmpSave() {

    if ($("#EmpName").val() == "" || $("#DOB").val() == null || $("#MobNo").val().length != 10) {
        alert("Invalid Employee Details!!!");
        return;
    }

    emp = {
        EmpId: $("#EmpId").val().length == 0 ? 0 : $("#EmpId").val(),
        EmpName: $("#EmpName").val(),
        Dob: $("#DOB").val(),
        MobNo: $("#MobNo").val(),
        DeptId: $("#DeptId").val()
    }



    //console.log(emp);
    $.ajax({
        url: "/Home/SaveEmployeeDetail",
        type: "POST",
        data: JSON.stringify(emp),
        dataType: "json",
        async: true,
        contentType: "application/json",
        success: function (data) {
            if (data != null) {
                GetEmployee();
                window.location.href = '/Home/Index';
            }
            else {
                console.log("not found");
            }
        },
        error: function (error) {
            console.log(error);
        }
    })
}
function fetchDept()
{
    $.ajax({
        url: '/Home/GetDeptartmnetName',
        type: 'GET',
        dataType: 'json',
        success: function (data) {
            var select = $('#DeptId');
            select.empty();

            $.each(data, function (index, item) {
                select.append($('<option>').val(item.id).text(item.DeptName));
            });
        },
        error: function () {
            alert('Failed to load data.');
        }
    });
}

function EmpDelete(EmpId)
{

    if (confirm('Are you sure to delete this record?'))
    {
        $.ajax({
            url: "/Home/DelEmployeeDetail?EmpId=" + EmpId,
            type: "POST",
           // dataType: "int",
            async: true,
            success: function (data) {
                if (data == 1)
                {
                    alert("Deleted Suscessfully!!");
                }
                else {
                    alert("Fail to delete Item!!!");
                }
            },
            error: function (error) {
                console.log(error);
                alert("Fail to delete Item!!");
            }
        })
        window.location.href = "/Home/Index";
    }
}