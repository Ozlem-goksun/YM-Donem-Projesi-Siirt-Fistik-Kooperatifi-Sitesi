// Sipariş formundaki ön hesap (KK-040, KK-041). Yalnızca bilgi içindir; tutar sunucuda çekirdek kuralıyla kesinleşir.
(function () {
    const form = document.getElementById('siparisFormu');
    if (!form) return;
    const kargo = parseFloat(form.dataset.kargo);
    const tl = new Intl.NumberFormat('tr-TR', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
    const kgB = new Intl.NumberFormat('tr-TR', { maximumFractionDigits: 3 });
    const adet = s => {
        const v = parseInt((s || '').trim(), 10);
        return isFinite(v) && v > 0 ? v : 0;
    };

    function hesapla() {
        let kg = 0, ara = 0;
        form.querySelectorAll('input.adet').forEach(i => {
            const n = adet(i.value);
            kg += n * parseFloat(i.dataset.kg);
            ara += n * parseFloat(i.dataset.fiyat);
            i.closest('.siparis-paket').classList.toggle('dolu', n > 0);
        });
        const k = form.querySelector('#teslim-kargo').checked && kg > 0 ? kargo : 0;
        document.getElementById('ozetKg').textContent = kgB.format(kg) + ' kg';
        document.getElementById('ozetAra').textContent = tl.format(ara) + ' ₺';
        document.getElementById('ozetKargo').textContent = tl.format(k) + ' ₺';
        document.getElementById('ozetToplam').textContent = tl.format(ara + k) + ' ₺';
    }

    form.addEventListener('input', hesapla);
    form.addEventListener('change', hesapla);
    hesapla();
})();
