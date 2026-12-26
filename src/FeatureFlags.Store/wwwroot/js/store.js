// Canlı güncelleme: sayfa 2 saniyede bir yeniden istenir, değiştiyse içerik yerinde yenilenir
const live = document.getElementById("live");
let last = live.innerHTML;

async function refresh() {
    try {
        const html = await (await fetch(location.href, { cache: "no-store" })).text();
        const page = new DOMParser().parseFromString(html, "text/html");
        const next = page.getElementById("live")?.innerHTML;
        if (next && next !== last) {
            last = live.innerHTML = next;
            document.documentElement.className = page.documentElement.className;
        }
    } catch { /* mağaza yeniden başlıyor olabilir, sonraki turda tekrar denenir */ }
    setTimeout(refresh, 2000);
}
setTimeout(refresh, 2000);
