const sheets = new Map();
export const reduced = () => matchMedia("(prefers-reduced-motion: reduce)").matches;

export function attach(key, root) {
    detach(key);
    const main = root.querySelector(".u221-mb");
    const row = root.querySelector(".u221-rw");
    const dialog = root.querySelector(".u221-op");
    const close = dialog.querySelector(".u221-x");
    const controller = new AbortController();
    const state = { root, main, row, dialog, controller, timer: 0, open: false };
    function sync() {
        const gone = main.getBoundingClientRect().bottom <= 0;
        root.toggleAttribute("data-gone", gone);
        row.inert = !gone || state.open;
        return gone;
    }
    state.sync = sync;
    state.observer = new IntersectionObserver(sync, { threshold: [0, 0.01] });
    state.observer.observe(main);
    sync();
    document.addEventListener("keydown", e => {
        if (!state.open) return;
        if (e.key === "Escape") {
            e.preventDefault();
            close.click();
        } else if (e.key === "Tab") {
            const targets = [...dialog.querySelectorAll("button:enabled,input:enabled")];
            const i = targets.indexOf(document.activeElement);
            e.preventDefault();
            targets[i < 0 ? 0 : (i + (e.shiftKey ? -1 : 1) + targets.length) % targets.length].focus();
        } else if (e.target.matches(".u221-sz") && ["ArrowDown","ArrowUp","ArrowLeft","ArrowRight"].includes(e.key)) {
            const sizes = [...dialog.querySelectorAll(".u221-sz:enabled")];
            const step = ["ArrowDown","ArrowRight"].includes(e.key) ? 1 : -1;
            const next = sizes[(sizes.indexOf(e.target) + step + sizes.length) % sizes.length];
            e.preventDefault();
            next.focus();
            next.click();
        }
    }, { signal: controller.signal });
    sheets.set(key, state);
}

export function expand(key) {
    const s = sheets.get(key);
    s.open = true;
    s.sync();
    s.dialog.focus({preventScroll:true});
    s.timer = setTimeout(() => {
        const choice = s.dialog.querySelector('[aria-checked="true"]') || s.dialog.querySelector(".u221-sz:enabled");
        choice?.focus({ preventScroll:true });
    }, reduced() ? 0 : 320);
}

export function collapse(key) {
    const s = sheets.get(key);
    if (!s) return;
    clearTimeout(s.timer);
    s.open = false;
    (s.sync() ? s.row.querySelector(".u221-by") : s.main).focus({preventScroll:true});
}

export function detach(key) {
    const s = sheets.get(key);
    if (!s) return;
    s.controller.abort();
    s.observer.disconnect();
    clearTimeout(s.timer);
    sheets.delete(key);
}
