function filterTreeAPI(options) {
    const {
        data,
        props = ["fullName"],     // propiedades donde buscar
        search = "",
        regex = null,             // si se usa regex, se ignora 'search'
        mode = "keepStructure",   // keepStructure | flat | paths | mark | expand
    } = options;

    if (!data) return [];

    // Crear función de coincidencia
    let matcher;
    if (regex instanceof RegExp) {
        matcher = (value) => regex.test(String(value || ""));
    } else {
        const needle = search.toLowerCase();
        matcher = (value) =>
            String(value || "").toLowerCase().includes(needle);
    }

    // Verifica si un node coincide con alguna propiedad
    function matches(node) {
        return props.some(prop => matcher(node[prop]));
    }

    // --------------------------------------------
    // MODE: MARK (marcar nodos sin filtrar)
    // --------------------------------------------
    if (mode === "mark") {
        function markNode(node) {
            return {
                ...node,
                match: matches(node),
                items: (node.items || []).map(markNode)
            };
        }
        return data.map(markNode);
    }

    // --------------------------------------------
    // MODE: FLAT (lista plana de coincidencias)
    // --------------------------------------------
    if (mode === "flat") {
        const result = [];

        function collect(node) {
            if (matches(node)) result.push(node);
            (node.items || []).forEach(collect);
        }

        data.forEach(collect);
        return result;
    }

    // --------------------------------------------
    // MODE: PATHS (ruta completa hacia cada nodo coincidente)
    // --------------------------------------------
    if (mode === "paths") {
        const result = [];

        function recurse(node, path) {
            const newPath = [...path, node];

            if (matches(node)) result.push(newPath);

            (node.items || []).forEach(child => recurse(child, newPath));
        }

        data.forEach(node => recurse(node, []));
        return result;
    }

    // --------------------------------------------
    // SHARED for keepStructure and expand
    // --------------------------------------------

    function processNode(node) {
        const nodeMatch = matches(node);

        const processedChildren = (node.items || [])
            .map(processNode)
            .filter(res => res !== null);

        // KEEP STRUCTURE
        if (mode === "keepStructure") {
            if (nodeMatch || processedChildren.length > 0) {
                return {
                    ...node,
                    items: processedChildren
                };
            }
            return null;
        }

        // EXPAND MODE
        if (mode === "expand") {
            const hasChildMatch = processedChildren.some(c => c.expandedBySearch);

            return {
                ...node,
                match: nodeMatch,
                expandedBySearch: nodeMatch || hasChildMatch,
                items: processedChildren
            };
        }

        return null; // fallback
    }

    return data
        .map(processNode)
        .filter(node => node !== null);
}
