const API_BASE = '/api';

async function getMedicines() {
    const res = await fetch(`${API_BASE}/Medicine`);
    return res.json();
}

async function searchMedicines(name) {
    const res = await fetch(`${API_BASE}/Medicine/search?query=${name}`);
    return res.json();
}

async function addMedicineApi(medicine) {
    console.log("addMedicineApi0");
    return fetch(`${API_BASE}/medicine`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(medicine)
    });
}

async function sellMedicineApi(medicineId, quantity) {
    return fetch(
        `${API_BASE}/Sale?medicineId=${medicineId}&quantity=${quantity}`,
        { method: 'POST' }
    );
}

async function getSales() {
    const res = await fetch(`${API_BASE}/Sale`);
    return res.json();
}
