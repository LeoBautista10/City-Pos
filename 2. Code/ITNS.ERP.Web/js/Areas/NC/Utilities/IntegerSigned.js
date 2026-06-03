'use strict';
$(document).on('input', '.integer-signed', function () {
    var value = this.value;

    if (value.length === 0) return;

    value = value.replace(/[^0-9+\-]/g, '');

    if ((value.match(/[+\-]/g) || []).length > 1) {
        var lastSign = value[value.length - 1];
        value = lastSign;
    }

    var firstChar = value.charAt(0);
    var rest = value.slice(1);

    if (firstChar === '+' || firstChar === '-') {
        rest = rest.replace(/^0+/, '');
        this.value = rest === '' ? firstChar : firstChar + rest;
        return;
    }

    if (/^\d+$/.test(value)) {
        value = value.replace(/^0+/, '') || '0';

        if (value === '0') {
            this.value = '0';
        } else {
            this.value = '+' + value;
        }
        return;
    }

    this.value = '';
});
