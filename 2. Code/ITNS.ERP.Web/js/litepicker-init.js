'use strict';

document.addEventListener("DOMContentLoaded", function () {

    document.querySelectorAll("input.datepicker-range").forEach(function (input) {

        var hiddenStartId = input.getAttribute("data-start");
        var hiddenEndId = input.getAttribute("data-end");
        var startDate = input.getAttribute("data-start-value");
        var endDate = input.getAttribute("data-end-value");

        if (!hiddenStartId || !hiddenEndId) return;

        const picker = new Litepicker({
            element: input,
            singleMode: false,
            numberOfMonths: 2,
            numberOfColumns: window.innerWidth <= 575 ? 1 : 2,
            allowRepick: true,
            mobileFriendly: true,
            format: 'YYYY-MM-DD',
            lang: 'es-MX',
            splitView: true,
            tooltipText: {
                one: 'D\u00EDa',
                other: 'D\u00EDas'
            },
            dropdowns: {
                minYear: 2020,
                maxYear: 2030,
                months: true,
                years: true
            },
            setup: (picker) => {
                picker.on('selected', (d1, d2) => {
                    document.getElementById(hiddenStartId).value = d1.format('YYYY-MM-DD');
                    document.getElementById(hiddenEndId).value = d2.format('YYYY-MM-DD');
                    input.value = `${d1.format('YYYY-MM-DD')} a ${d2.format('YYYY-MM-DD')}`;
                });
            }
        });

        input._litepicker = picker;

        window.addEventListener('resize', () => {
            picker.setOptions({
                numberOfColumns: window.innerWidth <= 575 ? 1 : 2
            });
        });

        if (startDate && endDate) {
            picker.setDateRange(startDate, endDate);
            document.getElementById(hiddenStartId).value = startDate;
            document.getElementById(hiddenEndId).value = endDate;
            input.value = `${startDate} a ${endDate}`;
        }
    });

    document.querySelectorAll(".btn-calendar").forEach(btn => {
        btn.addEventListener("click", () => {
            const input = btn.closest(".input-group").querySelector("input.datepicker-range");
            if (input && input._litepicker) {
                input._litepicker.show();
            }
        });
    });

});
