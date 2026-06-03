// searchWorker.js

onmessage = function (e) {
    const { rows, codeItem } = e.data;
    const matches = [];

    for (let i = 0; i < rows.length; i++) {
        const row = rows[i];
        const code = (row[3] || "").toLowerCase();
        const serie = (row[7] || "").toLowerCase();
        const isSerie = (row[row.length - 1] || "").toLowerCase();

        let serieMatch = false;

        if (serie) {
            const serieArray = serie.split(',');
            serieMatch = serieArray.some(s => s.slice(0, 18) === codeItem);
        }

        if ((code === codeItem || serie.includes(codeItem) || serieMatch) && row.join(' ').toLowerCase().includes(codeItem)) {
            matches.push({ index: i, code, isSerie });
        }
    }

    postMessage(matches);
};



