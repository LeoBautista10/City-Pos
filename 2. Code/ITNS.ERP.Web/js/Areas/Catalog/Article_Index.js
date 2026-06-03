'use strict';

$(start);

function start() {
    $('#btnSearch').click(search);
}

function search() {
    GetJson();
    showLoading(labels.processing);
    //$('#btnSearch').hide();
    params.limit = 100;
    params.offset = 0;
    SearchPage(1, GetJsonModel(), 'dtArticle');
}


function GetJson() {
    var o = {};
    $('#divExtrafield').find('input').each(function () {
        if (this.type != "hidden") {
            if (this.type != "checkbox") {
                if (o[this.name]) {
                    if (!o[this.name].push) {
                        o[this.name] = [o[this.name]];
                    }
                    o[this.name].push(this.value || '');
                } else {
                    o[this.name] = this.value || '';
                }
            }
            else {
                if (o[this.name]) {
                    if (!o[this.name].push) {
                        o[this.name] = [o[this.name]];
                    }
                    o[this.name].push(this.checked);
                } else {
                    o[this.name] = this.checked;
                }
            }
        }
    })
    $("#JsonExtraField").val(JSON.stringify(o));
    console.log($("#JsonExtraField").val());
}

function ButtonFormat(value, row, index) {
    var buttons = '<div class="btn-group" role="group">';
    
    buttons += `<a href="/Catalog/Article/Edit/${row.Id}" class="btn btn-outline-warning btn-xs" title="${labels.Edit}">
                        <i class="fas fa-edit"></i>
                    </a>`;
    
    buttons += `<a href="/Catalog/Article/Detail/${row.Id}" class="btn btn-outline-info btn-xs" title="${labels.Detail}">
                    <i class="fas fa-search-plus"></i>
                </a>`;

    buttons += `<a href="/Catalog/Article/Clone/${row.Id}" class="btn btn-outline-success btn-xs" title="${labels.Clone}">
                        <i class="fas fa-clone"></i>
                    </a>`;
    
    buttons += '</div>';
    return buttons;
}

function ExtraFieldFormat(value, row, index) {
    var result = '';

    if (row.ExtraField && row.ExtraField.length > 0) {
        var foundField = null;

        for (var i = 0; i < row.ExtraField.length; i++) {
            if (row.ExtraField[i].Code === value) {
                foundField = row.ExtraField[i];
                break;
            }
        }

        if (foundField) {
            result = foundField.DefaultValue || '';
        }
    }

    return result;
}

function CostFormat(value, row, index) {
    return '$' + row.AverageCost.toFixed(6);
}
function ActiveFormat(value, row, index) {
    return row.Active ? "Sí" : "No";
}