document.addEventListener("DOMContentLoaded", () => {
    const dropZone = document.getElementById("dropZone");
    if (!dropZone)
        return;

    // Create hidden file input
    const fileInput = document.createElement("input",);
    fileInput.type = "file";
    fileInput.multiple = false;
    fileInput.accept = datavalues.AcceptExtensionDrangAndDrop;
    fileInput.setAttribute('name', 'fileUpload');
    fileInput.style.display = "none";
    fileInput.addEventListener("change", () => handleFiles(fileInput.files));

    // Append file input to main container
    dropZone.appendChild(fileInput);

    dropZone.addEventListener("dragover", (e) => {
        e.preventDefault();
        dropZone.classList.add("dragged-over");
    });

    dropZone.addEventListener("dragleave", () => {
        dropZone.classList.remove("dragged-over");
    });

    dropZone.addEventListener("drop", (e) => {
        e.preventDefault();
        dropZone.classList.remove("dragged-over");
        const files = e.dataTransfer.files;
        
        handleFiles(files);
    });

    // Trigger file input on click
    dropZone.addEventListener("click", () => {
        fileInput.click();
    });
});

function handleFiles(files) {

    const DropZoneIcon = document.getElementById('dropzoneIcon');
    const dropZoneText = document.getElementById('drop-zone-text');

    
    DropZoneIcon.classList.remove('fa-upload');
    DropZoneIcon.classList.add('fa-file-excel');
    dropZoneText.innerText = files[0].name;

}
