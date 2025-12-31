let medicines = [];

document.addEventListener('DOMContentLoaded', async () => {
    await loadMedicines();
    await loadSales();
    wireEvents();
    toggleAddButton();
    toggleSellButton();
});


async function loadMedicines() {
    medicines = await getMedicines();
    renderTable(medicines);
}

async function loadSales() {
    const sales = await getSales();
    renderSalesTable(sales);
}


function wireEvents() {
    document.getElementById('searchInput').addEventListener('input', onSearch);
    document.getElementById('addBtn').addEventListener('click', onAddMedicine);
    document.getElementById('sellBtn').addEventListener('click', onSellMedicine);
    document.getElementById('refreshSalesBtn').addEventListener('click', loadSales);

    ['name', 'brand', 'price', 'quantity', 'expiry']
        .forEach(id => document.getElementById(id).addEventListener('input', toggleAddButton));

    ['sellId', 'sellQty']
        .forEach(id => document.getElementById(id).addEventListener('input', toggleSellButton));
}


async function onSearch(e) {
    const value = e.target.value.trim();
    if (!value) {
        renderTable(medicines);
        return;
    }
    renderTable(await searchMedicines(value));
}

/* ============= ADD MEDICINE =========== */
async function onAddMedicine() {
    console.log("Add button clicked");

    const medicine = getAddFormData();

    const res = await addMedicineApi(medicine);
    if (!res.ok) {
        showAddWarning("Medicine was not added.");
        return;
    }

    showAddSuccess("Medicine added successfully");
    clearAddForm();
    toggleAddButton();
    await loadMedicines();
}

/* ==============  SELL MEDICINE ============= */
async function onSellMedicine() {

    const id = parseInt(document.getElementById('sellId').value);
    const qty = parseInt(document.getElementById('sellQty').value);

    const res = await sellMedicineApi(id, qty);
    if (!res.ok) {
        showSellWarning("Sale failed.");
        return;
    }

    showSellSuccess("Sale recorded successfully");
    clearSellForm();
    toggleSellButton();
    await loadMedicines();
    await loadSales();
}


function renderTable(data) {
    const table = document.getElementById('medicineTable');

    table.innerHTML = `
        <thead>
            <tr>
                <th>Medicine ID</th>
                <th>Medicine Name</th>
                <th>Expiry Date</th>
                <th>In Stock</th>
                <th>Price</th>
                <th>Brand</th>
            </tr>
        </thead>
        <tbody></tbody>
    `;

    const tbody = table.querySelector('tbody');

    data.forEach(m => {
        const daysLeft = (new Date(m.expiryDate) - new Date()) / 86400000;

        let rowClass = '';
        if (m.quantity < 10) rowClass = 'table-warning'; //yellow
        else if (daysLeft < 30) rowClass = 'table-danger'; //red

        tbody.innerHTML += `
            <tr class="${rowClass}">
                <td>${m.id}</td>
                <td>${m.fullName}</td>
                <td>${m.expiryDate.split('T')[0]}</td>
                <td class="fw-semibold">${m.quantity}</td>
                <td>${m.price.toFixed(2)}</td>
                <td>${m.brand}</td>
            </tr>
        `;
    });
}

function renderSalesTable(sales) {
    const table = document.getElementById('salesTable');

    table.innerHTML = `
        <thead>
            <tr>
                <th>Medicine Name</th>
                <th>Quantity Sold</th>
                <th>Date & Time On</th>
            </tr>
        </thead>
        <tbody></tbody>
    `;

    const tbody = table.querySelector('tbody');

    sales.forEach(s => {
        const med = medicines.find(m => m.id === s.medicineId);
        tbody.innerHTML += `
            <tr>
                <td>${med ? med.fullName : 'Unknown'}</td>
                <td>${s.quantitySold}</td>
                <td>${new Date(s.soldOn).toLocaleString()}</td>
            </tr>
        `;
    });
}

function getAddFormData() {
    return {
        fullName: document.getElementById('name').value.trim(),
        brand: document.getElementById('brand').value.trim(),
        price: parseFloat(document.getElementById('price').value),
        quantity: parseInt(document.getElementById('quantity').value),
        expiryDate: document.getElementById('expiry').value,
        notes: ''
    };
}

function clearAddForm() {
    ['name', 'brand', 'price', 'quantity', 'expiry']
        .forEach(id => document.getElementById(id).value = '');
}

function clearSellForm() {
    ['sellId', 'sellQty']
        .forEach(id => document.getElementById(id).value = '');
}


function toggleAddButton() {
    const filled =
        document.getElementById('name').value &&
        document.getElementById('brand').value &&
        document.getElementById('price').value &&
        document.getElementById('quantity').value &&
        document.getElementById('expiry').value;

    document.getElementById('addBtn').disabled = !filled;
}

function toggleSellButton() {
    const filled =
        document.getElementById('sellId').value &&
        document.getElementById('sellQty').value;

    document.getElementById('sellBtn').disabled = !filled;
}

function showAddSuccess(msg) {
    const successEl = document.getElementById('addSuccess');
    const errorEl = document.getElementById('addError');

    successEl.innerText = msg;
    successEl.classList.remove('d-none');   // show success
    successEl.classList.add('alert-success');

    errorEl.classList.add('d-none');         // hide error

    //auto hide after 3 seconds
    autoHideElement('addSuccess', 3000);
}

function showSellSuccess(msg) {
    const successEl = document.getElementById('sellSuccess');
    const errorEl = document.getElementById('sellError');

    successEl.innerText = msg;
    successEl.className = 'alert alert-success';
    successEl.classList.remove('d-none');

    errorEl.classList.add('d-none');

    //auto hide after 3 seconds
    autoHideElement('sellSuccess', 3000);
}

function autoHideElement(elId, delay = 3000) {
    setTimeout(() => {
        const el = document.getElementById(elId);
        if (el) {
            el.classList.add('d-none');
        }
    }, delay);
}