function AddStudent() {
    debugger
    var StudenName = $("#txtStudenName").val();
    var MobileNo = $("#txtMobileNo").val();
    var VechicalNo = $("#txtVechicalNo").val();
    var Password = $("#txtPassword").val();

    if (StudenName == "") {
        toastr.error("Please enter the Name.");
        $("#txtStudenName").focus();
        return false;
    }
    if (MobileNo == "") {
        toastr.error("Please enter the MobileNo");
        $("#txtMobileNo").focus();
        return false;
    }
    if (VechicalNo == "") {
        toastr.error("Please enter the VechicalNo.");
        $("#txtVechicalNo").focus();
        return false;
    }
    if (Password == "") {
        toastr.error("Please enter the Password.");
        $("#txtPassword").focus();
        return false;
    }
    var obj = {};
    obj.StudenName = StudenName;
    obj.MobileNo = MobileNo;
    obj.VechicalNo = VechicalNo;
    obj.Password = Password;
    $.ajax({
        type: "POST",
        url: "/Login/AddStudent",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        data: JSON.stringify(obj),
        success: function (response) {
            SuccessMessage(response.Message);
        },
        error: function (xhr, status, error) {
            toastr.error("Error while saving member details: " + error);
        }
    });

}

function ErrorMessage(Msg) {
    Swal.fire({
        title: '',
        text: Msg,
        icon: 'error',
        customClass: {
            confirmButton: 'btn btn-primary waves-effect waves-light'
        },
        buttonsStyling: false
    });
}
function SuccessMessage(msg) {
    var timerInterval;
    Swal.fire({
        icon: 'success',
        title: '',
        html: msg,
        timer: 1500,
        customClass: {
            confirmButton: 'btn btn-primary waves-effect waves-light'
        },
        buttonsStyling: false,
        willClose: function () {
            clearInterval(timerInterval);
        }
    }).then(function (result) {
        if (
            result.dismiss === Swal.DismissReason.timer
        ) {
            console.log('I was closed by the timer');
        }
    });
}