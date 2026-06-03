class Plazos extends HTMLElement {

    static observedAttributes = ["data-ref", "hide-object"];

    attributeChangedCallback(name, oldValue, newValue) {
        switch (name) {
            case "data-ref":
                this.render_data();
                break;
            case "hide-object":
                this.ObjectToHide = this.getAttribute("hide-object");
                break;
        }
    }
    constructor() {
        super();
        this.attachShadow({ mode: "open" });
        this.data = null;
        this.plazos = [];
        this.caption = "Plazos";
        this.ArticuloId_FK = 0;
        this.TemplateCreditoId_FK = 0;
        this.ObjectToHide = "";
    }

    connectedCallback() {
        this.render();
    }

    render() {
        const document = this.shadowRoot;
        document.innerHTML = `__GUI__`;
        this.plazos = document.getElementById("plazos");
        if (this.getAttribute("data-caption") != null) {
            let caption = this.shadowRoot.getElementById("caption");
            caption.innerText = this.getAttribute("data-caption");
        };
        const btnNewDeadline = document.getElementById("btnNewDeadline");
        if (btnNewDeadline != undefined) {
            btnNewDeadline.addEventListener("click", () => {
                this.add();
            });
        }
    }

    delete(idx) {
        const document = this.shadowRoot;
        let tr = document.querySelector(`#plazo_${idx}`);
        tr.parentElement.removeChild(tr);
    }

    render_data() {
        this.plazos.innerHTML = '';
        this.data = JSON.parse(this.getAttribute("data-ref"));
        let idx = -1;
        this.data.forEach(element => {
            idx++;
            this.plazos.innerHTML += this.create_row(element.Id, element.Semanas, element.Enganche, element.Interes, idx);
        });
        this.set_delete_callback();
        this.disable();
    }

    add() {
        this.update_data();
        let trCount = this.plazos.querySelectorAll("tr");
        this.plazos.innerHTML += this.create_row('', '', '', '', trCount.length);
        this.set_delete_callback();
        this.update_data();
    }

    create_row(id_value, semanas_value, enganche_value, interes_value, idx) {
        let i = crypto.randomUUID();
        let id = `<input class="id_value" type="hidden" value="${id_value}" name="Plazos[${idx}].Id"/>`;
        let no = `<button class="btn btn-sm btn-outline-danger btn-delete mt-1" data-ref="${i}" >Eliminar</button>`;
        let semanas = `<input class="form-control semanas_value text-right text-end" type="text" value="${semanas_value}" name="Plazos[${idx}].Semanas"/>`;
        let enganche = `<input class="form-control enganche_value text-right  text-end" type="text" value="${enganche_value}" name="Plazos[${idx}].Enganche"/>`;
        let interes = `<input class="form-control interes_value text-right  text-end" type="text" value="${interes_value}" name="Plazos[${idx}].Interes" />`;
        return `<tr id="plazo_${i}"><td>${id}${semanas}</td><td>${enganche}</td><td>${interes}</td><td class="text-right text-end">${no}</td></tr>`;
    }

    set_delete_callback() {
        let btnDelete = this.shadowRoot.querySelectorAll(".btn-delete");
        for (let i = 0; i < btnDelete.length; i++) {
            btnDelete[i].addEventListener("click", () => {
                this.delete(btnDelete[i].getAttribute("data-ref"));
            });
        }
    }

    get_data() {
        let data = [];
        let id = this.shadowRoot.querySelectorAll(`.id_value`);
        let semanas = this.shadowRoot.querySelectorAll(`.semanas_value`);
        let enganche = this.shadowRoot.querySelectorAll(`.enganche_value`);
        let interes = this.shadowRoot.querySelectorAll(`.interes_value`);
        for (var i = 0; i < semanas.length; i++) {
            data.push({
                Id: parseFloat(id[i].value),
                Semanas: parseFloat(semanas[i].value),
                Enganche: parseFloat(enganche[i].value),
                Interes: parseFloat(interes[i].value)
            })
        }
        return data;
    }

    enable() {
        if (this.ObjectToHide == "") return;
        let elements = this.shadowRoot.querySelectorAll(this.ObjectToHide);
        if (elements != undefined) {
            elements.forEach(element => {
                element.removeAttribute("readonly");
            });
        }
    }

    disable() {
        if (this.ObjectToHide == "") return;
        let elements = this.shadowRoot.querySelectorAll(this.ObjectToHide);
        if (elements != undefined) {
            elements.forEach(element => {
                element.setAttribute("readonly", "readonly");
            });
        }
    }

    update_data() {
        let data = [];
        let id = this.shadowRoot.querySelectorAll(`.id_value`);
        let semanas = this.shadowRoot.querySelectorAll(`.semanas_value`);
        let enganche = this.shadowRoot.querySelectorAll(`.enganche_value`);
        let interes = this.shadowRoot.querySelectorAll(`.interes_value`);
        for (var i = 0; i < semanas.length; i++) {
            data.push({
                Id: id[i].value,
                Semanas: semanas[i].value,
                Enganche: enganche[i].value,
                Interes: interes[i].value
            })
        }
        this.data = data;
        this.setAttribute("data-ref", JSON.stringify(data));
    }


}
customElements.define("plazos-component", Plazos);