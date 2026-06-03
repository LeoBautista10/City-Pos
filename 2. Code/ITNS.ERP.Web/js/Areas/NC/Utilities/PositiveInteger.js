'use strict';

$('[class*="positive-integer"]').on('input', function () {
    var value = this.value;

    value = value.replace(/[^0-9]/g, '');

    if (value.length > 1) {
        value = value.replace(/^0+/, '');
    }

    this.value = value;
});