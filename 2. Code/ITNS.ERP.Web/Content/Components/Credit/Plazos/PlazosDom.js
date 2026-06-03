class PlazosDom {

    constructor() {
        //super();
        this.data = [];
        this.displayTarget = null;
        this.btnAdd = null;
    }

    set_displayTarget(id) {
        this.displayTarget = document.getElementById(id);
    }

    set_btnAdd(id) {
        this.btnAdd = id;
        const btnNewDeadline = document.getElementById("btnNewDeadline");
        if (btnNewDeadline != undefined) {
            btnNewDeadline.addEventListener("click", () => {
                this.add();
            });
        }
    }

    set_data(data) {
        this.data = data;
    }


    delete(idx) {
        let tr = document.querySelector(`#plazo_${idx}`);
        tr.parentElement.removeChild(tr);
    }

    render() {
        this.data.forEach(element => {
            let trCount = this.displayTarget.querySelectorAll("tr");
            this.displayTarget.innerHTML += this.create_row(element.semanas, element.enganche, element.interes, trCount.length);
        });
        this.set_delete_callback();
    }

    add() {
        let trCount = this.displayTarget.querySelectorAll("tr");
        this.displayTarget.innerHTML += this.create_row('', '', '', trCount.length);
        this.set_delete_callback();
    }

    create_row(semanas_value, enganche_value, interes_value, idx) {
        let i = crypto.randomUUID();
        let no = `<button class="btn btn-sm btn-outline-danger btn-delete mt-1" data-ref="${i}" >Eliminar</button>`;
        let semanas = `<input class="form-control semanas_value text-right text-end" type="text" value="${semanas_value}" name="Plazos[${idx}].Semanas" required min="0"/>`;
        let enganche = `<input class="form-control enganche_value text-right  text-end" type="text" value="${enganche_value}" name="Plazos[${idx}].Enganche" required min="0"/>`;
        let interes = `<input class="form-control interes_value text-right  text-end" type="text" value="${interes_value}" name="Plazos[${idx}].Interes" required min="0"/>`;
        //return `<tr id="plazo_${i}"><td>${semanas}</td><td>${enganche}</td><td>${interes}</td><td class="text-right text-end">${no}</td></tr>`;
        return `<tr id="plazo_${i}"><td>${semanas}</td><td>${interes}</td><td class="text-right text-end">${no}</td></tr>`;
    }

    set_delete_callback() {
        let btnDelete = document.querySelectorAll(".btn-delete");
        for (let i = 0; i < btnDelete.length; i++) {
            btnDelete[i].addEventListener("click", () => {
                this.delete(btnDelete[i].getAttribute("data-ref"));
            });
        }
    }

}
