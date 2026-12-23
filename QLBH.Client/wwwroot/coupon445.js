const reduced = matchMedia("(prefers-reduced-motion: reduce)");
const frames = new WeakMap();

export function pause() {
    return new Promise(resolve => setTimeout(resolve, reduced.matches ? 150 : 600));
}

export function roll(node, total, payable) {
    cancelAnimationFrame(frames.get(node));
    const start = performance.now() + 150;
    const money = new Intl.NumberFormat("vi-VN", { maximumFractionDigits: 2 });
    function step(now) {
        if (!node.isConnected || node.getAttribute("aria-hidden") === "true") return;
        const k = reduced.matches ? 1 : Math.max(0, Math.min(1, (now - start) / 700));
        node.textContent = money.format(payable + (total - payable) * (1 - k) ** 3) + " ₫";
        if (k < 1) frames.set(node, requestAnimationFrame(step));
    }
    step(performance.now());
}
