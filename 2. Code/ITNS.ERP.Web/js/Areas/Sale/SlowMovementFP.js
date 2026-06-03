'use strict';
$(start);

function start()
{

    if (dataValues.ValueWithExistence == 'True')
        document.getElementById("WithExistence_true").checked = true;
    else
        document.getElementById("WithExistence_false").checked = true;
}