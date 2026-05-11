$(document).ready(function () {

    $("#employeeGrid").jqGrid({
        url: "/Admin/GetAllEmployeeJson",
        datatype: "json",
        mtype: "GET",

        colModel: [
            { label: "Employee ID", name: "employee_ID", width: 100, key: true },
            { label: "Employee Name", name: "employee_Name", width: 200 },
            { label: "Email", name: "email_ID", width: 250 },
            { label: "Phone", name: "phone", width: 150 },
            { label: "DOB", name: "dob", width: 150 },
            { label: "DOJ", name: "doj", width: 150 },
            { label: "Active", name: "active", width: 100 }
        ],

        jsonReader: {
            repeatitems: false,
            root: function (obj) {
                return obj;
            }
        },

        viewrecords: true,
        height: 350,
        rowNum: 10,
        pager: "#employeePager",
        caption: "Employee List",
        autowidth: true,
        shrinkToFit: true
    });

});