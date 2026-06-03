async function CRE_Request_Data_POS(formData, url) {
    try {
        const response = await fetch(url, {
            method: "POST",
            body: formData,
        });
        const result = await response.json();
        return result;
    } catch (error) {
        return { error: error };
    }
}

async function CRE_Request_API(formData, url, token) {
    let headers = new Headers();
    headers.append("Content-Type", "application/json");
    if (token != null) {
        headers.append("Authorization", `Bearer ${token}`);
    }
    try {
        const response = await fetch(url, {
            method: "POST",
            body: formData,
            headers: headers,
            redirect: "follow",
            contentType: 'Content-Type: application/json',
        });
        const result = await response.json();
        return result;
    } catch (error) {
        return { error: error };
    }
}


function formato_moneda(amount) {
    return new Intl.NumberFormat("es-MX", {
        style: "currency",
        currency: "MXN",
    }).format(amount);
}

function formato_miles(amount) {
    return new Intl.NumberFormat("es-MX", {
        currency: "MXN",
    }).format(amount);
}
