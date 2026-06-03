class GS1Interpretacion {
    constructor() {
        this.campos = [];
    }

    agregarCampo(ai, tipo, valor, extraPlaces, group) {



        let valorNumeric = valor;
        try {
            if (extraPlaces > 0) {
                let valueWithoutLeadingZeros = (parseInt(valor)).toString();
                let ValueAtdecimal = valueWithoutLeadingZeros.length - extraPlaces;
                let valueWithDecimals = `${valueWithoutLeadingZeros.substr(0, ValueAtdecimal)}.${valueWithoutLeadingZeros.substr(ValueAtdecimal, valueWithoutLeadingZeros.length)}`;
                valorNumeric = parseFloat(valueWithDecimals);

            }
        } catch (e) {

        }


        this.campos.push({ AI: ai, tipo, valor: valorNumeric, group });
    }

    mostrar() {
        return this.campos.map(campo => `${campo.tipo} (AI ${campo.AI}): ${campo.valor}`).join('\n');
    }

    obtenerPorAI(ai) {
        return this.campos.find(campo => campo.AI === ai);
    }
    obtenerPorGrupo(grupo) {
        return this.campos.find(campo => campo.group === grupo);
    }
}

const iaDefiniciones = {
    // Identificadores de producto
    '00': { campo: 'SSCC', longitud: 18, extraPlaces: 0, Group: ""},
    '01': { campo: 'GTIN', longitud: 14, extraPlaces:0 , Group: ""},
    '02': { campo: 'GTIN del contenedor', longitud: 14, extraPlaces:0 , Group: ""},
    '10': { campo: 'Número de lote', longitud: 'variable', extraPlaces:0 , Group: ""},
    '11': { campo: 'Fecha de producción', longitud: 6, extraPlaces:0 , Group: ""},
    '12': { campo: 'Fecha de vencimiento secundaria', longitud: 6, extraPlaces:0 , Group: ""},
    '13': { campo: 'Fecha de embalaje', longitud: 6, extraPlaces:0, Group: ""},
    '15': { campo: 'Fecha de consumo preferente', longitud: 6, extraPlaces:0, Group: ""},
    '16': { campo: 'Fecha de caducidad', longitud: 6, extraPlaces:0, Group: ""},
    '17': { campo: 'Fecha de caducidad', longitud: 6, extraPlaces:0, Group: ""},
    '20': { campo: 'Indicador de variante de producto', longitud: 2, extraPlaces:0 , Group: ""},

    // Información de cantidad y peso
    '30': { campo: 'Cantidad variable', longitud: 'variable', extraPlaces:0 , Group: ""},
    '310': { campo: 'Peso neto en kg', longitud: 6, extraPlaces: 1, Group:"weight"}, // 310x
    '311': { campo: 'Product Length/1st Dimension, in meters', longitud: 6, extraPlaces: 1 , Group: ""}, // 310x
    '312': { campo: 'Product Width/Diameter/2nd Dimension, in meters', longitud: 6, extraPlaces: 1 , Group: ""}, // 310x
    '313': { campo: 'Product Width/Diameter/2nd Dimension, in meters', longitud: 6, extraPlaces: 1 , Group: ""}, // 310x
    '314': { campo: 'Product Area, in square meters', longitud: 6, extraPlaces: 1 , Group: ""}, // 310x
    '315': { campo: 'Product Volume, in liters', longitud: 6, extraPlaces: 1 , Group: ""}, // 310x
    '316': { campo: 'product Volume, in cubic meters', longitud: 6, extraPlaces: 1 , Group: ""}, // 310x
    '320': { campo: 'Peso bruto en KG', longitud: 6, extraPlaces: 1, Group: "weight" }, // 320x
    '321': { campo: 'Product Length/1st Dimension, in inches', longitud: 6, extraPlaces: 1 , Group: ""}, // 320x
    '322': { campo: 'Product Length/1st Dimension, in feet', longitud: 6, extraPlaces: 1 , Group: ""}, // 320x
    '323': { campo: 'Product Length/1st Dimension, in yards', longitud: 6, extraPlaces: 1 , Group: ""}, // 320x
    '324': { campo: 'Product Width/Diameter/2nd Dimension, in inches', longitud: 6, extraPlaces: 1 , Group: ""}, // 320x
    '325': { campo: 'Product Width/Diameter/2nd Dimension, in feet', longitud: 6, extraPlaces: 1 , Group: ""}, // 320x
    '326': { campo: 'Product Width/Diameter/2nd Dimension, in yards', longitud: 6, extraPlaces: 1 , Group: ""}, // 320x
    '327': { campo: 'Product Depth/Thickness/3rd Dimension, in inches', longitud: 6, extraPlaces: 1 , Group: ""}, // 320x
    '328': { campo: 'Product Depth/Thickness/3rd Dimension, in feet', longitud: 6, extraPlaces: 1 , Group: ""}, // 320x
    '329': { campo: 'Product Depth/Thickness/3rd Dimension, in yards', longitud: 6, extraPlaces: 1 , Group: ""}, // 320x
    '330': { campo: 'Container Gross Weight (Kg)', longitud: 6, extraPlaces: 1, Group: "weight" ,}, // 330x

    '34': { campo: 'Peso bruto en lb', longitud: 6, extraPlaces: 2, Group: "weight" }, // 340x
    '35': { campo: 'Volumen en litros', longitud: 6, extraPlaces: 2 , Group: ""}, // 350x
    '36': { campo: 'Volumen en m3', longitud: 6, extraPlaces: 2 , Group: ""}, // 360x

    // Información de dimensiones
    '37': { campo: 'Cantidad por unidad logística', longitud: 'variable', extraPlaces:0 , Group: ""},
    '38': { campo: 'Cantidad de artículos', longitud: 'variable', extraPlaces:0 , Group: ""},
    '39': { campo: 'Cantidad de artículos por unidad', longitud: 'variable', extraPlaces:0 , Group: ""},

    // # Información de ubicación
    '410': { campo: 'GLN del remitente físico', longitud: 13, extraPlaces:0 , Group: ""},
    '411': { campo: 'GLN del remitente de factura', longitud: 13, extraPlaces:0, Group: ""},
    '412': { campo: 'GLN del destinatario de factura', longitud: 13, extraPlaces:0, Group: ""},
    '413': { campo: 'GLN del pagador', longitud: 13, extraPlaces:0, Group: ""},
    '414': { campo: 'GLN del destino físico', longitud: 13, extraPlaces:0, Group: ""},
    '415': { campo: 'GLN del comprador', longitud: 13, extraPlaces:0, Group: ""},
    '416': { campo: 'GLN del proveedor', longitud: 13, extraPlaces:0, Group: ""},
    '420': { campo: 'Código postal del destino', longitud: 'variable', extraPlaces:0 , Group: ""},
    '421': { campo: 'Código postal del país de destino', longitud: 'variable', extraPlaces:0, Group: ""},

    ///# Información de seguimiento
    '21': { campo: 'Número de serie', longitud: 'variable', extraPlaces:0, Group: ""},
    '22': { campo: 'Número de versión del producto', longitud: 'variable', extraPlaces:0, Group: ""},
    '240': { campo: 'Identificación adicional del producto', longitud: 'variable', extraPlaces:0, Group: ""},
    '241': { campo: 'Número de cliente', longitud: 'variable', extraPlaces:0, Group: ""},
    '250': { campo: 'Número de referencia secundaria', longitud: 'variable', extraPlaces:0, Group: ""},
    '251': { campo: 'Número de referencia de mercancía', longitud: 'variable', extraPlaces:0, Group: ""},

    //# Información de precios
    '392': { campo: 'Precio por unidad con moneda', longitud: 'variable', extraPlaces:0, Group: ""},
    '393': { campo: 'Precio total con moneda', longitud: 'variable', extraPlaces:0, Group: ""},

    //# Información de activos
    '8001': { campo: 'Número global de identificación de activos{ campo:GIAI)', longitud: 'variable', extraPlaces:0, Group: ""},
    '8002': { campo: 'Número global de identificación de retorno{ campo:GRAI)', longitud: 'variable', extraPlaces:0, Group: ""},
    '8003': { campo: 'Número global de identificación de objetos{ campo:GIAI)', longitud: 'variable', extraPlaces:0, Group: ""},
    '8004': { campo: 'Número de identificación de servicios', longitud: 'variable', extraPlaces:0, Group: ""},

    //# Información de transporte
    '8005': { campo: 'Peso neto en kg', longitud: 6, extraPlaces:0, Group: ""},
    '8006': { campo: 'Número de serie + GTIN', longitud: 18, extraPlaces:0, Group: ""},
    '8010': { campo: 'Número de identificación de contenedor', longitud: 'variable', extraPlaces:0, Group: ""},
    '8011': { campo: 'Número de identificación de contenedor extendido', longitud: 'variable', extraPlaces:0, Group: ""},

    //# Información de logística
    '8020': { campo: 'Número de licencia de transporte', longitud: 'variable', extraPlaces:0, Group: ""},
    '8026': { campo: 'Número de identificación de dirección de envío', longitud: 'variable', extraPlaces:0, Group: ""},

    //# Información de seguridad
    '91': { campo: 'Información interna de empresa', longitud: 'variable', extraPlaces:0 , Group: ""},
    '92': { campo: 'Información interna de empresa', longitud: 'variable', extraPlaces:0 , Group: ""},
    '93': { campo: 'Información interna de empresa', longitud: 'variable', extraPlaces:0 , Group: ""},
    '94': { campo: 'Información interna de empresa', longitud: 'variable', extraPlaces:0 , Group: ""},
    '95': { campo: 'Información interna de empresa', longitud: 'variable', extraPlaces:0 , Group: ""},
    '96': { campo: 'Información interna de empresa', longitud: 'variable', extraPlaces:0 , Group: ""},
    '97': { campo: 'Información interna de empresa', longitud: 'variable', extraPlaces:0 , Group: ""},
    '98': { campo: 'Información interna de empresa', longitud: 'variable', extraPlaces:0 , Group: ""},
    '99': { campo: 'Información interna de empresa', longitud: 'variable', extraPlaces:0 , Group: ""},
}


function interpretarGS1(codigo) {
    const interpretacion = new GS1Interpretacion();
    let GTINValid = codigo.slice(0, 2);

    if (GTINValid !== '01') 
        return interpretacion;
    

    
    let i = 0;

    while (i < codigo.length) {
        let ia = null;
        let definicion = null;

        // Buscar IA de 4, 3 o 2 dígitos
        for (let l of [4, 3, 2]) {
            const posibleIA = codigo.substring(i, i + l);
            if (iaDefiniciones[posibleIA]) {
                ia = posibleIA;
                definicion = iaDefiniciones[ia];
                i += l;
                break;
            } 
        }

        if (!ia) {
            interpretacion.agregarCampo(codigo.substring(i), "Desconocido", "No interpretado");
            //datos.otros.push(codigo.substring(i));
            break;
        }
        

        let valor;
        let decimalPlaces = 0;
        if (definicion.longitud === 'variable') {
            // Tomar hasta el final o hasta que se detecte otro IA
            let j = i;
            let ia2 = null;
            let definicion2 = null;
            // Buscar IA de 4, 3 o 2 dígitos
            for (let l of [4, 3, 2]) {
                const posibleIA = codigo.substring(i, j + l);
                if (iaDefiniciones[posibleIA]) {
                    ia2 = posibleIA;
                    definicion2 = iaDefiniciones[ia];
                    j += l;
                    break;
                } 
            }

            if (!ia2) {
                j = codigo.length;
            }
            valor = codigo.substring(i, j);
            i = j;
        } else {

            
            if (definicion.extraPlaces > 0) {
                decimalPlaces = codigo.substring(i, i + definicion.extraPlaces);
                i += definicion.extraPlaces;
            }

            valor = codigo.substring(i, i + definicion.longitud);
            i += definicion.longitud;
        }

        interpretacion.agregarCampo(ia, definicion.campo, valor, decimalPlaces, definicion.Group);

       
    }
    return interpretacion;
    //return datos;
}

function generateGS1Code(itemCode, date, weight, extraData = "00") {

    let code = '01';
    //item code
    if (itemCode.length < 14)
        code += String(itemCode).padStart(14, '0');
    else
        code += itemCode;

    //peso
    code += '3202';
    weight = parseFloat(weight) * 100;
    code += String(weight).padStart(6, '0')
    //fecha de envasado
    code += '11'


    date = date.substr(2, date.length);
    const formattedDate = date.replaceAll("-", "");
    code += formattedDate;
    code += '21';

    if (extraData.length < 8)
        code += String(extraData).padStart(8, '0');
    else
        code += extraData;

    return code;
}



