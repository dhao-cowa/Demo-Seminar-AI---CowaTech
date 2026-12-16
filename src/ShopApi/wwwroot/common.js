const $ = id => document.getElementById(id);
const fmt = n => new Intl.NumberFormat('vi-VN').format(n) + 'đ';

async function call(url, method = 'GET', body) {
  const r = await fetch(url, {
    method,
    headers: { 'Content-Type': 'application/json' },
    body: body && JSON.stringify(body)
  });
  const text = await r.text();
  if (!r.ok) {
    let msg = text;
    try { msg = JSON.parse(text).error || JSON.parse(text).title || text; } catch { }
    throw new Error(msg || r.status);
  }
  return text ? JSON.parse(text) : null;
}

function setMsg(id, text, ok) {
  $(id).textContent = text;
  $(id).className = ok ? 'ok' : 'err';
}

function renderNav(active) {
  const pages = [['/', 'Mua hàng'], ['/products.html', 'Thêm hàng'], ['/vouchers.html', 'Thêm voucher'], ['/care.html', 'Chăm sóc khách hàng']];
  document.getElementById('nav').innerHTML = pages
    .map(([href, text]) => `<a href="${href}" class="${href === active ? 'active' : ''}">${text}</a>`).join('');
}
