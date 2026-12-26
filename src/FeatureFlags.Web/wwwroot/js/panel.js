// Anahtar: sayfayı yenilemeden gönderilir, yeni durum sunucunun döndürdüğü sayfadan okunur
document.querySelectorAll(".flag .state").forEach(form => form.addEventListener("submit", async e => {
    e.preventDefault();
    const row = form.closest(".flag"), button = form.querySelector(".switch");
    if (button.getAttribute("aria-busy") === "true") return;
    button.setAttribute("aria-busy", "true");

    const res = await fetch(form.action, { method: "POST", body: new FormData(form) }).catch(() => null);
    const page = res?.ok && new DOMParser().parseFromString(await res.text(), "text/html");
    const fresh = page && page.getElementById(row.id);
    if (!fresh) return location.reload();   // flag silinmiş, oturum eskimiş ya da sunucu kapalı

    row.className = fresh.className;
    button.setAttribute("aria-checked", fresh.querySelector(".switch").getAttribute("aria-checked"));
    form.querySelector("span").textContent = fresh.querySelector(".state span").textContent;
    document.getElementById("summary").textContent = page.getElementById("summary").textContent;
    button.removeAttribute("aria-busy");
}));

document.querySelectorAll("form[data-confirm]").forEach(form => form.addEventListener("submit", e => {
    if (!confirm(form.dataset.confirm)) e.preventDefault();
}));

// Slider: yüzdeyi ve 100 kovalık alanı canlı günceller
const range = document.getElementById("RolloutPercent");
range?.addEventListener("input", () => {
    range.style.setProperty("--p", range.value);
    document.getElementById("percent").textContent = "%" + range.value;
    document.querySelectorAll(".sheet .cell").forEach((cell, i) => cell.classList.toggle("in", i < range.value));
});
