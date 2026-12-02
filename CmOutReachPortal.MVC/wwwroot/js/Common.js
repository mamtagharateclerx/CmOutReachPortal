/// <reference path="../Views/Shared/_Layout.cshtml" />
/// <reference path="../Views/Shared/_Layout.cshtml" />
$.ajaxSetup({

    statusCode: {

        408: function (e) {
            //alert('Session has expired');
            LogAjaxError(e.responseText);
            window.location.href = ListError.ErrorUrl;
        },
        500: function (e) {
            LogAjaxError(e.responseText);
            window.location.href = ListError.InternalServerError;
        },
        404: function (e) {
            LogAjaxError(e.responseText);
            window.location.href = ListError.NotFound;
        }
        //200: function () {
        //    //if (distance > 0) {
        //    //    distance = 20 * 60000;
        //    //}
        //}
    }
});


function callSuccessMSG(msg) {
    $.bootstrapGrowl(msg, { type: 'success', delay: 2000 });
}
function callErrorMSG(msg) {
    $.bootstrapGrowl(msg, { type: 'danger', delay: 2000 });
}
function callNotificationMSG(msg) {
    $.bootstrapGrowl(msg, { type: 'info', delay: 2000 });
}
function callWarningMSG(msg) {
    $.bootstrapGrowl(msg, { type: 'warning', delay: 2000 });
}

function closeMSG(divId) {

    $(divId).fadeOut(500);
}

function activeLoader() {

    $('#loading').fadeIn();
    $('.overlay').fadeIn();
}

function CloseLoader() {
    $('#loading').fadeOut();
    $('.overlay').fadeOut();
}

// Date Format :- dd mmm yyyy 
function GetDateFormatCustom(date) {
    var monthNames = ["Jan", "Feb", "Mar", "Apr", "May", "Jun",
    "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"];
    return (
        ("00" + date.getDate()).slice(-2) + " " +
        ((monthNames[date.getMonth()])) + " " +
        date.getFullYear()
    );
}

function GetDateFormat(date) {
    var monthNames = ["Jan", "Feb", "Mar", "Apr", "May", "Jun",
    "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"];
    return (
        ("00" + date.getDate()).slice(-2) + "-" +
        ((monthNames[date.getMonth()])) + "-" +
        date.getFullYear() + " " +
        ("00" + date.getHours()).slice(-2) + ":" +
        ("00" + date.getMinutes()).slice(-2) + ":" +
        ("00" + date.getSeconds()).slice(-2)
    );
}



function LogAjaxError(error) {
    $.ajax({
        type: "Post",
        url: ListError.LogError,
        //contentType: false,
        data: { Exception: error, controllerName: '', ActionName: '' },
        //  processData: false,
        async: false
    });
}

function isNullOrUndefinedOrEmpty(o) {
    return o === null || o === undefined || o === "";
}

function isNullOrUndefined(o) {
    return o === null || o === undefined;
}