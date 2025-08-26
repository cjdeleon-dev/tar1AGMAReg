function cboMemberOnChange() {
    if ($('#cboMemberType').val() == 3) {
        $('#divAcctNo').hide();
        $('#divMobileNo').hide();
    } else {
        $('#divAcctNo').show();
        $('#divMobileNo').show();
    }
    
}

function getDetailOfAcctNo() {
    if ($('#txtAccountNo').val() != "") {
        if ($('#cboMemberType').val() == 1) {
            var actno = $('#txtAccountNo').val();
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
                    }
                },
                error: function (errormessage) {
                    //document.body.style.cursor = 'default';
                    //waitingDialog.hide();
                    alert(errormessage.responseText);
                }
            });
        }
    }
}

function registerNow() {
    //Clear all warnings
    clearPTags();
    //check if valid entry
    if (validEntry()) {
        var acctno = $('#txtAccountNo').val();
        var mobino = $('#txtMobileNo').val();

        if (mobino != "")
            mobino = "0" + mobino;

        if ($('#cboMemberType').val() != 3) {
            //check if account number is exists.
            $.ajax({
                url: "/AGMA/IsExistAccountNo?acctno=" + acctno,
                type: "GET",
                contentType: "application/json;charset=UTF-8",
                dataType: "json",
                success: function (result1) {
                    if (result1) {
                        //Post to the database.
                        var objData = {
                            Id: 0,
                            AccountNo: acctno,
                            Name: $('#txtName').val(),
                            Address: $('#txtAddress').val(),
                            VenueId: $('#cboVenue').val(),
                            Venue: "",
                            MemberTypeId: $('#cboMemberType').val(),
                            MemberType: "",
                            MobileNo: mobino
                        }
                        if (objData != null) {
                            $.ajax({
                                type: "POST",
                                url: "/AGMA/AGMAPreRegNow/",
                                contentType: 'application/json; charset=UTF-8',
                                data: JSON.stringify(objData),
                                dataType: "json",
                                success: function (result4) {
                                    console.log(result4);
                                    if (result4 != null) {
                                        //display barcode.
                                        $('#exampleModalCenter').modal('show');
                                        $('#image').attr('src', result4);
                                    } else
                                        alert("Data cannot be displayed.\nSomething went wrong.");
                                },
                                error: function (errormessage) {
                                    alert(errormessage.responseText);
                                }
                            });
                        }
                    } else {
                        alert("Account Number is not exist.");
                    }
                },
                error: function (errormessage) {
                    //document.body.style.cursor = 'default';
                    //waitingDialog.hide();
                    alert(errormessage.responseText);
                }
            });
        } else {
            //Post to the database.
            var objData = {
                Id: 0,
                AccountNo: "",
                Name: $('#txtName').val(),
                Address: $('#txtAddress').val(),
                VenueId: $('#cboVenue').val(),
                Venue: "",
                MemberTypeId: $('#cboMemberType').val(),
                MemberType: "",
                MobileNo: ""
            }
            if (objData != null) {
                $.ajax({
                    type: "POST",
                    url: "/AGMA/AGMAPreRegNow/",
                    contentType: 'application/json; charset=UTF-8',
                    data: JSON.stringify(objData),
                    dataType: "json",
                    success: function (result5) {
                        console.log(result5);
                        if (result5 != null) {
                            //display barcode.
                            $('#exampleModalCenter').modal('show');
                            $('#image').attr('src', result5);
                        } else
                            alert("Data cannot be displayed.\nSomething went wrong.");
                    },
                    error: function (errormessage) {
                        alert(errormessage.responseText);
                    }
                });
            }
            //alert('Others');
        }
        
    }
}

function clearPTags() {
    document.getElementById("pName").innerText = "";
    document.getElementById("pAccountNo").innerText = "";
    document.getElementById("pVenue").innerText = "";
    document.getElementById("pAddress").innerText = "";
}

function isExistAccountNo(actno) {
    let res = true;

    $.ajax({
        url: "/AGMA/IsExistAccountNo?acctno=" + actno,
        type: "GET",
        contentType: "application/json;charset=UTF-8",
        dataType: "json",
        success: function (result) {
            res = result;
        },
        error: function (errormessage) {
            //document.body.style.cursor = 'default';
            //waitingDialog.hide();
            alert(errormessage.responseText);
        }
    });

    return res;
}

function isAlreadyAGMARegistered(actno) {
    let res = true;

    $.ajax({
        url: "/Home/IsAlreadyAGMARegistered?acctno=" + actno,
        type: "GET",
        contentType: "application/json;charset=UTF-8",
        dataType: "json",
        success: function (result) {
            res = result;
        },
        error: function (errormessage) {
            //document.body.style.cursor = 'default';
            //waitingDialog.hide();
            alert(errormessage.responseText);
        }
    });

    return res;
}

function validEntry() {

    let genRes = true;

    //Membership Type
    if ($('#cboMemberType').val() == 0) {
        document.getElementById("pMemberType").innerText = "Please select Member Type.";
        genRes = false;
    }

    //Name
    if ($('#txtName').val().trim() == '') {
        document.getElementById("pName").innerText = "Name is required.";
        genRes = false;
    }

    if ($('#cboMemberType').val() != 3) {
        //Accountno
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
    
    //Venue
    if ($('#cboVenue').val() == 0) {
        document.getElementById("pVenue").innerText = "Please select Venue.";
        genRes = false;
    }
    //Address
    if ($('#txtAddress').val().trim() == '') {
        document.getElementById("pAddress").innerText = "Address is required.";
        genRes = false;
    }
    ////Mobileno
    ////if ($('#txtMobileNo').val() == '') {
    ////    document.getElementById("pMobileNo").innerText = "Mobile Number is required.";
    ////    genRes = false;
    ////} else {
    ////    if ($('#txtMobileNo').val().length < 10) {
    ////        document.getElementById("pMobileNo").innerText = "Mobile Number must be 10 digits long.";
    ////        genRes = false;
    ////    }  
    ////}

    return genRes;
}

function isNumber(evt) {
    var ch = String.fromCharCode(evt.which);
    if (!(/[0-9]/.test(ch))) {
        evt.preventDefault();
    }
    if (evt.keyCode === 13) {
        //evt.preventDefault();
        registerNow();
    }
}


function closeModal() {
    $('#exampleModalCenter').modal('show');
    window.location = "/AGMA/AGMAPreReg";
}