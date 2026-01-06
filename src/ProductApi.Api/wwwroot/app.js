const api = '/api/products';

async function fetchProducts() {
  const onlyActive = document.getElementById('onlyActive').checked;
  const res = await fetch(`${api}?onlyActive=${onlyActive}`);
  const data = await res.json();
  renderRows(data);
}

function renderRows(items) {
  const tbody = document.getElementById('rows');
  tbody.innerHTML = '';
  for (const p of items) {
    const tr = document.createElement('tr');
    tr.innerHTML = `
      <td>${p.id}</td>
      <td><input value="${p.name}" data-id="${p.id}" data-field="name" /></td>
      <td><input value="${p.sku}" data-id="${p.id}" data-field="sku" /></td>
      <td><input type="number" step="0.01" min="0" value="${p.price}" data-id="${p.id}" data-field="price" /></td>
      <td>${p.isActive ? 'Active' : 'Inactive'}</td>
      <td class="row-actions">
        <button data-action="save" data-id="${p.id}">Save</button>
        <button data-action="deactivate" data-id="${p.id}">Deactivate</button>
      </td>
    `;
    tbody.appendChild(tr);
  }
}

document.getElementById('createForm').addEventListener('submit', async (e) => {
  e.preventDefault();
  const error = document.getElementById('formError');
  error.textContent = '';
  const name = document.getElementById('name').value.trim();
  const sku = document.getElementById('sku').value.trim();
  const price = parseFloat(document.getElementById('price').value);
  const res = await fetch(api, { method: 'POST', headers: { 'Content-Type':'application/json' }, body: JSON.stringify({ name, sku, price }) });
  if (!res.ok) {
    try { const body = await res.json(); error.textContent = body.title || 'Validation error'; } catch (_) { error.textContent = 'Error'; }
    return;
  }
  e.target.reset();
  fetchProducts();
});

document.getElementById('onlyActive').addEventListener('change', fetchProducts);

document.getElementById('rows').addEventListener('click', async (e) => {
  const btn = e.target.closest('button');
  if (!btn) return;
  const id = btn.getAttribute('data-id');
  const action = btn.getAttribute('data-action');
  if (action === 'save') {
    const row = btn.closest('tr');
    const inputs = row.querySelectorAll('input[data-id]');
    const payload = { };
    inputs.forEach(i => payload[i.getAttribute('data-field')] = i.type === 'number' ? parseFloat(i.value) : i.value);
    const res = await fetch(`${api}/${id}`, { method: 'PUT', headers: { 'Content-Type':'application/json' }, body: JSON.stringify(payload) });
    if (!res.ok) alert('Update failed');
  } else if (action === 'deactivate') {
    const res = await fetch(`${api}/${id}/deactivate`, { method: 'POST' });
    if (!res.ok) alert('Deactivate failed');
    else fetchProducts();
  }
});

fetchProducts();
