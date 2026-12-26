// Animasyonlar yalnızca kullanıcı hareketi azaltmayı seçmediyse çalışır
const motion = matchMedia("(prefers-reduced-motion: no-preference)").matches;
gsap.defaults({ duration: .4, ease: "power3.out" });
if (motion) gsap.from(".flag", { autoAlpha: 0, y: 8, stagger: .05, clearProps: "all" });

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
    const on = fresh.querySelector(".switch").getAttribute("aria-checked");
    button.setAttribute("aria-checked", on);
    form.querySelector("span").textContent = fresh.querySelector(".state span").textContent;
    document.getElementById("summary").textContent = page.getElementById("summary").textContent;
    button.removeAttribute("aria-busy");

    if (!motion) return;
    const isOn = on === "true", x = isOn ? ["0px", "20px"] : ["20px", "0px"];
    gsap.fromTo(button, { "--x": x[0] }, { "--x": x[1], duration: .25, clearProps: "--x" });
    // Açılınca kovalar soldan dolar
    const buckets = row.querySelector(".buckets"), percent = fresh.querySelector(".buckets").style.getPropertyValue("--p");
    if (isOn) gsap.fromTo(buckets, { "--p": 0 }, { "--p": +percent, duration: .6 });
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
