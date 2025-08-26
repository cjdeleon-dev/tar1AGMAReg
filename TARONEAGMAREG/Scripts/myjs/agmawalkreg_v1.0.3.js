
function memTypeOnChange() {
    if ($('#cboMemberType').val() == 3) {
        $('#divAcctNo').hide();
        $('#lblName').text("Name:*");
        $('#txtAccountNo').val("");
    } else {
        $('#divAcctNo').show();
        if ($('#cboMemberType').val() == 2)
            $('#lblName').text("C/O Name:*");
        else if ($('#cboMemberType').val() == 1)
            $('#lblName').text("Name:*");
    }
        
}

function isNumber(evt) {
    var ch = String.fromCharCode(evt.which);
    if (!(/[0-9]/.test(ch))) {
        evt.preventDefault();
    }

}

function getAcctDetails() {
    if ($('#txtAccountNo').val() != "") {
        if ($('#cboMemberType').val() == 1) {
            var acctno = $('#txtAccountNo').val();
            checkAccount(acctno);
        }
    }
    
}

function checkAccount(actno) {
    
    $.ajax({
        url: "/AGMA/IsExistAccountNo?acctno=" + actno,
        type: "GET",
        contentType: "application/json;charset=UTF-8",
        dataType: "json",
        success: function (result) {
            console.log(result);
            if (result) {
                //display data info
                $.ajax({
                    url: "/AGMA/GetDetailsOfAccountNo?acctno=" + actno,
                    type: "GET",
                    contentType: "application/json;charset=UTF-8",
                    dataType: "json",
                    success: function (result2) {
                        if (result2.data != null) {
                            //display data info
                            var nme = result2.data.Name;
                            var address = result2.data.Address;
                            $('#txtName').val(nme);
                            $('#txtAddress').val(address);
                        } else {
                            alert("Invalid Account Number");
                            $('#txtAccountNo').val("");
                            $('#txtAccountNo').focus();
                            $('#txtName').val("");
                            $('#txtAddress').val("");
                        }
                    },
                    error: function (errormessage) {
                        //document.body.style.cursor = 'default';
                        //waitingDialog.hide();
                        alert(errormessage.responseText);
                    }
                });
            } else {
                $('#txtAccountNo').val("");
                $('#txtAccountNo').focus();
                $('#txtName').val("");
                $('#txtAddress').val("");
                alert("Invalid Account Number");
            }
        },
        error: function (errormessage) {
            //document.body.style.cursor = 'default';
            //waitingDialog.hide();
            alert(errormessage.responseText);
        }
    });
}


function registerNow() {
    //Clear all warnings
    clearPTags();
    //check if valid entry
    if (validEntry()) {
        var acctno = $('#txtAccountNo').val();

        var objData = {
            Id: 0,
            AccountNo: acctno,
            Name: $('#txtName').val(),
            Address: $('#txtAddress').val(),
            VenueId: $('#txtvenueid').val(),
            MemberTypeId: $('#cboMemberType').val()
        }
        if (objData != null) {
            $.ajax({
                type: "POST",
                url: "/AGMA/AGMAWalkInRegNow/",
                contentType: 'application/json; charset=UTF-8',
                data: JSON.stringify(objData),
                dataType: "json",
                success: function (result4) {
                    if (result4 != null) {
                        //display raffle stub.
                        if (parseInt(result4.result) > 0) {
                            var id = parseInt(result4.result);
                            //Show Modal for printing raffle ticket.
                            var parent = $('embed#rticket').parent();
                            var newElement = '<embed src="/AGMA/PrintPreviewRaffleTicket?id=' + id + '" width="100%" height="800" type="application/pdf" id="rticket">';

                            $('embed#rticket').remove();
                            parent.append(newElement);

                            $('#myRTicketModal').modal('show');
                        }
                    } else
                        alert("Data cannot be displayed.\nSomething went wrong.");
                },
                error: function (errormessage) {
                    alert(errormessage.responseText);
                }
            });
        }
    }
}

function clearPTags() {
    document.getElementById("pName").innerText = "";
    document.getElementById("pAccountNo").innerText = "";
    document.getElementById("pAddress").innerText = "";
}

//function isExistAccountNo(actno) {
//    let res = true;

//    $.ajax({
//        url: "/AGMA/IsExistAccountNo?acctno=" + actno,
//        type: "GET",
//        contentType: "application/json;charset=UTF-8",
//        dataType: "json",
//        success: function (result) {
//            res = result;
//        },
//        error: function (errormessage) {
//            //document.body.style.cursor = 'default';
//            //waitingDialog.hide();
//            alert(errormessage.responseText);
//        }
//    });

//    return res;
//}

//function isAlreadyAGMARegistered(actno) {
//    let res = true;

//    $.ajax({
//        url: "/Home/IsAlreadyAGMARegistered?acctno=" + actno,
//        type: "GET",
//        contentType: "application/json;charset=UTF-8",
//        dataType: "json",
//        success: function (result) {
//            res = result;
//        },
//        error: function (errormessage) {
//            //document.body.style.cursor = 'default';
//            //waitingDialog.hide();
//            alert(errormessage.responseText);
//        }
//    });

//    return res;
//}

function validEntry() {

    let genRes = true;


    //Name
    if ($('#txtName').val().trim() == '') {
        document.getElementById("pName").innerText = "Name is required.";
        genRes = false;
    }

    //Accountno
    if ($('#cboMemberType').val() != 3) {
        if ($('#txtAccountNo').val().trim() == '') {
            document.getElementById("pAccountNo").innerText = "Account Number is required.";
            genRes = false;
        } else {
            if ($('#txtAccountNo').val().length < 10) {
                document.getElementById("pAccountNo").innerText = "Account Number must be 10 digits long.";
                genRes = false;
            }
        }
    }

    //Address
    if ($('#txtAddress').val().trim() == '') {
        document.getElementById("pAddress").innerText = "Address is required.";
        genRes = false;
    }
   
    return genRes;
}


//function closeModal() {
//    $('#exampleModalCenter').modal('show');
//    window.location = "/AGMA/AGMAPreReg";
//}