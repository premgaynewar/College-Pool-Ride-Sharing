var UserLogin = function (event) {
    debugger;

    var userName = $("#UserName").val();
    var userPassword = $("#Password").val();
    var IsRider = $("#chkIsRider").is(":checked"); // Fix for checkbox value

    // Validate inputs
    var isValid = true;
    if (userName === '') {
        $('#UserName').css('border-color', 'red');
        $("#lblvalusername").text('Username is required').show();
        setTimeout(function () { $("#lblvalusername").hide(); $('#UserName').css('border-color', 'red'); }, 2000);
        isValid = false;
    }
    if (userPassword === '') {
        $('#Password').css('border-color', 'red');
        $('#eyecolor').css('border-color', 'red');
        $("#lblvalpassword").text('Password is required').show();
        setTimeout(function () { $("#lblvalpassword").hide(); $('#Password').css('border-color', 'red'); }, 2000);
        isValid = false;
    }

    if (!isValid) {
        return false;
    }

    // Get user location (if available)
    if (navigator.geolocation) {
        navigator.geolocation.getCurrentPosition(
            function (position) {
                // Success: Get coordinates
                var latitude = position.coords.latitude;
                var longitude = position.coords.longitude;

                // Send login data + location to server
                sendLoginRequest(userName, userPassword, IsRider, latitude, longitude);
            },
            function (error) {
                // If location access is denied, proceed without it
                console.error("Geolocation error:", error.message);
                sendLoginRequest(userName, userPassword, IsRider, null, null);
            }
        );
    } else {
        // If not a rider or geolocation is not supported, proceed without location
        sendLoginRequest(userName, userPassword, IsRider, null, null);
    }
};

// Helper function to send login request
function sendLoginRequest(userName, userPassword, IsRider, latitude, longitude) {
    debugger
    var data = {
        UserName: userName,
        Password: userPassword,
        IsRider: IsRider,
        Latitude: latitude,
        Longitude: longitude
    };

    $.ajax({
        type: "POST",
        url: '/Login/GetUserAccess',
        data: JSON.stringify(data),
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            debugger;
            if (response.success && response.success.MobileNo != "") {
                location.href = '/Ride/RiderIndex';
            } else {
                toastr.error(response.message || 'Your account is inactive. Please wait for activation.');
            }
        },
        error: function (xhr, status, error) {
            toastr.error('An error occurred while processing your request.');
        }
    });
}
