function focusOnBarcodeField() {
    document.getElementById("txtbarcode").focus();
}

function isEnter(evt) {
    var ch = String.fromCharCode(evt.which);

    if (!(/[0-9]|-/.test(ch))) {
        evt.preventDefault();
    }

    if (evt.keyCode === 13) {
        var cde = $('#txtbarcode').val();

        if (cde != "") {
            if (cde.length <= 6 && cde.length >= 1) {
                //get barcode by ID
                $.ajax({
                    url: "/AGMA/GetBarcodeById?id=" + parseInt(cde),
                    type: "GET",
                    contentType: "application/json;charset=UTF-8",
                    dataType: "json",
                    success: function (result) {
                        if (result.data != null || result.data != "") {
                            document.getElementById('txtbarcode').value = result.data;
                            validateNow(result.data);
                        } 
                    },
                    error: function (errormessage) {
                        //document.body.style.cursor = 'default';
                        //waitingDialog.hide();
                        alert(errormessage.responseText);
                    }
                });
            }
            if (cde.length >= 7) {
                validateNow(cde);
            }
        } else {
            $('#mySearchModal').modal("show");
        }
    }

    
}


function validateNow(bcode) {
    $.ajax({
        url: "/AGMA/isAGMABarcodeExist?barcode=" + bcode,
        type: "GET",
        contentType: "application/json;charset=UTF-8",
        dataType: "json",
        success: function (data) {
            if (data.ares==true) {
                $.ajax({
                    url: "/AGMA/isAGMAVenueVerified?vid=" + document.getElementById('txtvenueid').value + "&barcode=" + bcode,
                    type: "GET",
                    contentType: "application/json;charset=UTF-8",
                    dataType: "json",
                    success: function (data) {
                        if (data.result==true) {
                            $.ajax({
                                url: "/AGMA/AGMAPreRegVerified?vid=" + document.getElementById('txtvenueid').value + "&barcode=" + bcode,
                                type: "GET",
                                contentType: "application/json;charset=UTF-8",
                                dataType: "json",
                                success: function (result) {
                                    if (result.data != null) {
                                        $('#Id').val(result.data.Id);
                                        $('#AccountNo').val(result.data.AccountNo);
                                        $('#Name').val(result.data.Name);
                                        $('#Address').val(result.data.Address);
                                        $('#MobileNo').val(result.data.MobileNo);
                                    }
                                },
                                error: function (errormessage) {
                                    //document.body.style.cursor = 'default';
                                    //waitingDialog.hide();
                                    alert(errormessage.responseText);
                                }
                            });
                        } else {
                            alert('Invalid venue for this barcode.');
                        }
                    },
                    error: function (errormessage) {
                        //document.body.style.cursor = 'default';
                        //waitingDialog.hide();
                        alert(errormessage.responseText);
                    }
                });
            } else {
                alert('Barcode is not exist.');
                //document.getElementById('txtbarcode').value = "";
            }
        },
        error: function (errormessage) {
            //document.body.style.cursor = 'default';
            //waitingDialog.hide();
            alert(errormessage.responseText);
        }
    });

    
}

function saveRaffleEntry() {
    var id = $('#Id').val();

    $.ajax({
        url: "/AGMA/SaveAGMARaffleEntry?id=" + id,
        type: "POST",
        contentType: "application/json;charset=UTF-8",
        dataType: "json",
        success: function (result) {
            console.log(result.result);
            if (result.result==true) {
                //Show Modal for printing raffle ticket.
                var parent = $('embed#rticket').parent();
                var newElement = '<embed src="/AGMA/PrintPreviewRaffleTicket?id=' + id + '" width="100%" height="800" type="application/pdf" id="rticket">';

                $('embed#rticket').remove();
                parent.append(newElement);

                $('#myRTicketModal').modal('show');
            }
        },
        error: function (errormessage) {
            alert(errormessage.responseText);
        }
    });
}

function searchName() {
    var sname = $('#txtSearchName').val();
    var venid = $('#txtvenueid').val();

    if (sname != "") {
        $.ajax({
            url: "/AGMA/CheckName?name=" + sname +"&venueid=" + venid,
            type: "GET",
            contentType: "application/json;charset=UTF-8",
            dataType: "json",
            success: function (result) {
                $('#divSeachResult').empty();
                if (result.data.length > 0) {
                    var html = '';

                    html += '<table class="table table-condensed table-striped table-bordered" id="tblAccounts"> ';
                    html += '    <thead> ';
                    html += '        <tr> ';
                    html += '            <th class="text-center" scope="col">Account No</th> ';
                    html += '            <th class="text-center" scope="col">Name</th> ';
                    html += '            <th class="text-center" scope="col">Address</th> ';
                    html += '            <th class="text-center" scope="col"></th> ';
                    html += '        </tr> ';
                    html += '    </thead> ';
                    html += '    <tbody id="tbodyAccounts"></tbody> ';
                    html += '</table> ';

                    $('#divSeachResult').append(html);

                    $('#tbodyAccounts').empty();

                    appendToSearchTableBody(result.data);
                }
                else {
                    var html = '';
                    html += '<div class="col-lg-offset-3 col-lg-6 text-center">';
                    html += '   <h4 class="text-capitalized">No account(s) found.</h4>'
                    html += '</div>'

                    $('#divSeachResult').append(html);
                }
            },
            error: function (errormessage) {
                alert(errormessage.responseText);
            }
        });
    } else {
        alert('Invalid Name.');
        return false;
    }
}

function appendToSearchTableBody(data) {
    //console.log(data);
    var html = '';
    $.each(data, function (key, item) {
        html += '<tr class="" id="' + item.Id + '">';
        html += '<td id="' + item.AccountNo + '" class="text-center">' + item.AccountNo + '</td>';
        html += '<td id="' + item.AccountName + '" class="text-center">' + item.Name + '</td>';
        html += '<td>' + item.Address + '</td>';
        html += '<td><input type="button" class="btn btn-danger" value="SET THIS ACCOUNT" onclick="setThisAccount(' + parseInt(item.Id) + ')" /></td>';
        html += '</tr>';
    });

    $('#tbodyAccounts').html(html);
}

function setThisAccount(id) {
    
    document.getElementById('txtbarcode').value = id;
    
    $('#mySearchModal').modal("hide");

    setTimeout(function () {
        document.getElementById("txtbarcode").focus();
    }, 0)
    
}