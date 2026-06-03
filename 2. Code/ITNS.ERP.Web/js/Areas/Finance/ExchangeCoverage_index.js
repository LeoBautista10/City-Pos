'use stric';
$(start);
var table = $('#dtPO_external_ec');

function start() {
    $('#btnSearch').click(search);
    $('#Search_Pos').click(searchPOs);
    $('#btnSavePoSelect').click(saveSelectPO);
}



function search() {
    showLoading(labels.processing);
    $('#btnSearch').hide();
    $('#ExchangeCoverageForm').submit();
}


function clickAddPO(IdContract) {

    $('#IdContract').val(IdContract);
    getPos();
   
}

function searchPOs() {

 getPos();
}

function getPos() {
    var dateStart = $('#DateStart_PO').val();
    var dateEnd = $('#DateEnd_PO').val();
    
    table.bootstrapTable('resetView');

    showLoading(labels.processing);
    var request = $.ajax({
        url: urls.GetPOs
        , method: 'POST'
        , data: {
            DateStart: dateStart
            , DateEnd: dateEnd
        }
        , cache: false
    });

    request.done(function (data) {
        if (data === 0) {
            Alert(labels.anUnexpectedError, "error");
            hideLoading();
            return;
        }

        if (data == 1)
            Alert(labels.NoDataFound, "warning");

        


        $('#Modal_AddPO').appendTo('body').modal('show');
        table.bootstrapTable('load', data);
        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        Alert(labels.failConnectServer, "error");
    });
}

function activeFormatter(value, row) {
    if (value === "true" || value === true) 
        return '<input type="checkbox" checked disabled>';
    else
        return '<input type="checkbox" disabled>';
    
    
}

function saveSelectPO() {
    //
    var dataPos = JSON.stringify(table.bootstrapTable('getSelections'));
    var IdContract = $('#IdContract').val();

    if (IdContract === "" && IdContract === null) {
        Alert(labels.anUnexpectedError, "error");
        return;
    }

    if (dataPos === "" || dataPos === null || dataPos === undefined) {
        Alert(labels.SelectAnOption, "warning");
        return;
    }
        


    showLoading(labels.processing);
    var request = $.ajax({
        url: urls.AddPosExchangeCoverage
        , method: 'POST'
        , data: {
            ExchangeCoverageId: IdContract
            , json_Pos: dataPos
        }
        , cache: false
    });

    request.done(function (data) {
        if (data === 0) {
            Alert(labels.anUnexpectedError, "error");
            hideLoading();
            return;
        }

        if (data == 1)
            Alert(labels.NoDataFound, "warning");

        

        alertModal(labels.successfullyProcessed, labels.successfullyProcessed, 'fa fa-times-circle');

        hideLoading();
        search();
        
    }); 

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        Alert(labels.failConnectServer, "error");
    });
}