
//Filtrar manteniendo estructura (nodos coincidentes + ancestros)
function filterTreeKeepStructure(data, property, search) {
    if (!search || search.trim() === "") return data;

    const needle = search.toLowerCase();

    function filterNode(node) {
        const match = String(node[property] || "").toLowerCase().includes(needle);

        const filteredChildren = (node.items || [])
            .map(child => filterNode(child))
            .filter(child => child !== null);

        if (match || filteredChildren.length > 0) {
            return {
                ...node,
                items: filteredChildren
            };
        }

        return null;
    }

    return data
        .map(node => filterNode(node))
        .filter(node => node !== null);
}


//Filtrar sin estructura (solo los nodos que coinciden, sin ancestros)
function filterTreeFlat(data, property, search) {
    const result = [];
    if (!search || search.trim() === "") return result;

    const needle = search.toLowerCase();

    function searchNode(node) {
        if (String(node[property] || "").toLowerCase().includes(needle)) {
            result.push(node);
        }

        (node.items || []).forEach(searchNode);
    }

    data.forEach(searchNode);
    return result;
}

//Filtrar por múltiples propiedades
//(ej. buscar en fullName, text, id)

function filterTreeMultiProp(data, properties, search) {
    if (!search || search.trim() === "") return data;

    const needle = search.toLowerCase();

    function matchNode(node) {
        return properties.some(prop =>
            String(node[prop] || "").toLowerCase().includes(needle)
        );
    }

    function filterNode(node) {
        const match = matchNode(node);

        const filteredChildren = (node.items || [])
            .map(child => filterNode(child))
            .filter(child => child !== null);

        if (match || filteredChildren.length > 0) {
            return {
                ...node,
                items: filteredChildren
            };
        }

        return null;
    }

    return data
        .map(node => filterNode(node))
        .filter(node => node !== null);
}


//Buscar usando Expresiones Regulares (Regex)
//const result = filterTreeRegex(items, "fullName", /9300|256/i);
function filterTreeRegex(data, property, regex) {
    function filterNode(node) {
        const match = regex.test(String(node[property] || ""));

        const filteredChildren = (node.items || [])
            .map(child => filterNode(child))
            .filter(child => child !== null);

        if (match || filteredChildren.length > 0) {
            return {
                ...node,
                items: filteredChildren
            };
        }

        return null;
    }

    return data
        .map(node => filterNode(node))
        .filter(node => node !== null);
}


//Obtener la ruta completa hacia cada coincidencia
//Devuelve una lista donde cada elemento es la ruta desde la raíz hasta el nodo encontrado.
function getMatchingPaths(data, property, search) {
    const needle = search.toLowerCase();
    const results = [];

    function recurse(node, path) {
        const match = String(node[property] || "").toLowerCase().includes(needle);

        const newPath = [...path, node];

        if (match) {
            results.push(newPath);  // guarda la ruta completa
        }

        (node.items || []).forEach(child => recurse(child, newPath));
    }

    data.forEach(node => recurse(node, []));

    return results;
}


//Filtrar y a la vez marcar coincidencias sin remover nodos
//(Se usa en árboles UI donde se quiere expandir y resaltar)
function markTreeMatches(data, property, search) {
    const needle = search.toLowerCase();

    function markNode(node) {
        const match = String(node[property] || "").toLowerCase().includes(needle);

        const newNode = {
            ...node,
            match,
            items: (node.items || []).map(markNode)
        };

        return newNode;
    }

    return data.map(markNode);
}


//Búsqueda que expande automáticamente los nodos con coincidencias
//(para árboles tipo Kendo, DevExtreme, PrimeTree)
function expandOnMatch(data, property, search) {
    const needle = search.toLowerCase();

    function updateNode(node) {
        const match = String(node[property] || "").toLowerCase().includes(needle);

        const updatedChildren = (node.items || []).map(updateNode);

        const hasChildMatch = updatedChildren.some(c => c.expandedBySearch);

        return {
            ...node,
            expandedBySearch: match || hasChildMatch,
            items: updatedChildren
        };
    }

    return data.map(updateNode);
}


