const roleSelect = document.getElementById('roleSelect');
const doctorFields = document.getElementById('doctorFields');

function toggleFields() {
    doctorFields.style.display =
        roleSelect.value === "Doctor" ? "block" : "none"; 
}

roleSelect.addEventListener('change', toggleFields);
toggleFields(); // Call the function on page load to set the initial state