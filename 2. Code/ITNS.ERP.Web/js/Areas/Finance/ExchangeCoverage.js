'use stric';
$(start);


function start() {
    $('.btnDeletePO').click(deletePO);
}

function deletePO() {
    var tr = $(this).parent().parent();

    tr.remove();
    updateIndexTablePo_related();
}


function updateIndexTablePo_related() {
    var index = 0;
    var tbody = $("#Po_related tbody tr");

  

    $.each(tbody, function (a, b) {
        var tr = $(b);
        tr.find('input').each(function (i, element) {
            var input = $(element);

            if (input.hasClass('index'))
                input.val(index + 1);

            var id = input.attr('id');
            var name = input.attr('name');

            if (id !== undefined) {
                id = id.replace(/[0-9]/g, index);
            }

            if (name !== undefined) {
                name = name.replace(/[0-9]/g, index);
            }

            input.attr('id', id).attr('name', name);
        });
      
        index++;
    });

}
