// Canlı güncelleme: sayfa 2 saniyede bir yeniden istenir, değiştiyse içerik yerinde yenilenir
const live = document.getElementById("live");
let last = live.innerHTML;

const motion = matchMedia("(prefers-reduced-motion: no-preference)").matches;
gsap.defaults({ duration: .45, ease: "power3.out" });
if (motion) gsap.from(".product", { autoAlpha: 0, y: 12, stagger: .06, clearProps: "all" });

document.querySelector(".theme").addEventListener("click", () => {
    localStorage.theme = document.documentElement.classList.contains("dark") ? "light" : "dark";
    applyTheme();
});

const states = () => [...live.querySelectorAll("[data-live]")].map(el => el.dataset.live);

async function refresh() {
    try {
        const html = await (await fetch(location.href, { cache: "no-store" })).text();
        const page = new DOMParser().parseFromString(html, "text/html");
        const next = page.getElementById("live")?.innerHTML;
        if (next && next !== last) {
            const before = states();
            live.innerHTML = last = next;
            document.documentElement.className = page.documentElement.className;
            applyTheme();
            // Yalnızca yeni beliren ya da durumu değişen parçalar canlandırılır
            const changed = [...live.querySelectorAll("[data-live]")].filter(el => !before.includes(el.dataset.live));
            if (motion && changed.length) gsap.from(changed, { autoAlpha: 0, y: -8, stagger: .04, clearProps: "all" });
        }
    } catch { /* mağaza yeniden başlıyor olabilir, sonraki turda tekrar denenir */ }
    setTimeout(refresh, 2000);
}
setTimeout(refresh, 2000);
