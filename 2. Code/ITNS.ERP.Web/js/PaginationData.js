'use strict';
$(start);

function start() {

}

var params = { limit: $(".page-size").text(), offset: 0, page: 1, TableName: "" }


function GetJsonModel() {
    if (!urls.PaginationData) {
        return;
    }

    var inputs = {
        limit: params.limit,
        offset: params.offset
    };
    var inputsConfig = [];

    $('form').each(function () {
        if (this.id !== "logoutForm") {
            const $form = $("#" + this.id);

            $form.find('select, :input').each(function () {
                const name = this.name;
                if (!name || name === "__RequestVerificationToken") return;

                if (!inputsConfig.includes(name)) {
                    let value = null;

                    switch (this.type) {
                        case 'select-multiple':
                            const vals = $(this).val()?.filter(v => v !== "0" && v !== "" && v !== null);
                            value = (vals && vals.length > 0) ? vals : null;
                            break;

                        case 'select-one':
                        case 'text':
                            value = this.value;
                            break;

                        case 'checkbox':
                        case 'radio':
                            const checkedVal = $('input[name="' + name + '"]:checked').val();
                            value = typeof checkedVal === "undefined" || checkedVal === "0" ? null : checkedVal;
                            break;
                        case 'number':
                            value = this.value === "" ? null : Number(this.value);
                            break;

                    }

                    inputs[name] = value;
                    inputsConfig.push(name);
                }
            });
        }
    });

    return inputs;
}





function SearchPage(Search, model, TableName) {
    params.TableName = TableName;
    showLoading(labels.processing);
    $("#btnSearch").hide();
    var request = $.ajax({
        url: urls.PaginationData
        , method: "POST"
        , data: model
        , cache: false
    });

    request.done(function (data) {
        hideLoading();
        $("#btnSearch").show();
        console.log("esto trae " + data)



        for (const key in data) {
            if (data.hasOwnProperty(key)) {
                const target = $('[data-field="' + key + '"]');
                if (target.length > 0) {
                    const value = data[key];
                    if (typeof value === 'number') {
                        target.html(DivisaFormatt(value));
                    } else {
                        target.html(value);
                    }
                }
            }
        }



        if (data) {
            $('#' + TableName).bootstrapTable('load', data);
            $('.page-link').click(PageCLick);
            $('.page-list').find('.dropdown-item').click(PageCLick);

            if (Search === 1) {
                $('.page-item').removeClass("active");
                $(".pagination li:contains('1')").each(function () {
                    if ($(this).text() == '1') {
                        $(this).addClass("active");
                        return;
                    }
                });
            }
            hideLoading();

        } else {
            alertModal(labels.error, labels.anUnexpectedError, "fa fa-check-circle");
        }
    });
    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        Swal.fire({
            icon: "error",
            title: "Oops...",
            html: labels.failConnectServer,
            timer: 2000,
        });
    });
}
function PageCLick() {
    params.limit = parseInt($("#" + params.TableName).closest(".bootstrap-table").find(".page-size").text());
    var pageNumber = $(this).text();

    if ($.isNumeric(pageNumber)) {
        params.page = parseInt(pageNumber);
    } else {
        var currentPage = $('#' + params.TableName).bootstrapTable('getOptions').pageNumber;
        if ($(this).parent().hasClass('page-pre')) {
            params.page = currentPage - 1;
        }
        if ($(this).parent().hasClass('page-next')) {
            params.page = currentPage + 1;
        }
    }

    params.offset = (params.page - 1) * params.limit;

    const model = {
        ...GetJsonModel(),
        page: params.page
    };

    SearchPage(0, model, params.TableName);
}

function poFormatter(value, row, index) {
    if (row.HasLotOfItems) {
        return `<a href="/Purchases/PurchaseOrders/Detail?Id=${row.PoId}&Area=Purchases" 
                   class="btn btn-outline-info btn-xs" target="_blank" title="${labels.Detail}">
                   ${value}
                </a>`;
    }
    return value || '';
}

///formatos 

/// formato con horas
function dateFormatter(value, row, index) {
    if (!value) return '';


    const timestampMatch = /\/Date\((\d+)\)\//.exec(value);
    if (!timestampMatch) return '';

    const date = new Date(parseInt(timestampMatch[1]));

    const yyyy = date.getFullYear();
    const mm = String(date.getMonth() + 1).padStart(2, '0');
    const dd = String(date.getDate()).padStart(2, '0');

    let hours = date.getHours();
    const minutes = String(date.getMinutes()).padStart(2, '0');
    const ampm = hours >= 12 ? 'PM' : 'AM';
    hours = hours % 12 || 12;

    return `${yyyy}-${mm}-${dd} ${String(hours).padStart(2, '0')}:${minutes} ${ampm}`;
}


function DivisaFormatt(value, row) {
    if (value == null || isNaN(value)) return "$0.000000";

    return '$' + Number(value).toLocaleString('es-MX', {
        minimumFractionDigits: 6,
        maximumFractionDigits: 6
    });
}
function DivisaFormattSinSigno(value, row) {
    if (value == null || isNaN(value)) return "0.000000";

    return Number(value).toLocaleString('es-MX', {
        minimumFractionDigits: 6,
        maximumFractionDigits: 6
    });
}

///fromato sin horas 

function dateNoHoursFormatter(value, row, index) {
    if (!value) return '';

  
    const match = /\/Date\((\d+)\)\//.exec(value);
    if (!match) return '';

    const timestamp = parseInt(match[1], 10);
    const date = new Date(timestamp);

    
    const day = String(date.getDate()).padStart(2, '0');
    const month = String(date.getMonth() + 1).padStart(2, '0'); 
    const year = date.getFullYear();

    return `${year}-${month}-${day}`;
}
