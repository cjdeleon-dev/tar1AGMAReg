
function getCounter() {
    $.ajax({
        url: "/AGMA/AGMAGetCounter/",
        type: "GET",
        contentType: "application/json;charset=UTF-8",
        dataType: "json",
        success: function (result) {
            if (result.data != null || result.data != "") {
                console.log(result.data.length);
                for (let i = 0; i < result.data.length; i++) {
                    if (result.data[i].VenueID == 1) {
                        document.getElementById("ctrMain").innerText = result.data[i].CTR;
                    }
                    if (result.data[i].VenueID == 2) {
                        document.getElementById("ctrCAM").innerText = result.data[i].CTR;
                    }
                    if (result.data[i].VenueID == 3) {
                        document.getElementById("ctrMON").innerText = result.data[i].CTR;
                    }
                    if (result.data[i].VenueID == 4) {
                        document.getElementById("ctrPAN").innerText = result.data[i].CTR;
                    }
                    if (result.data[i].VenueID == 5) {
                        document.getElementById("ctrCUY").innerText = result.data[i].CTR;
                    }
                }
            }
        },
        error: function (errormessage) {
            //document.body.style.cursor = 'default';
            //waitingDialog.hide();
            alert(errormessage.responseText);
        }
    });
}