const listeners = new Map();

export function attach(root, id) {
    const avatar = root.querySelector(".u408-av");
    const menu = root.querySelector(".u408-m");
    const items = [...menu.querySelectorAll('[role="menuitem"]')];
    const controller = new AbortController();
    const { signal } = controller;
    listeners.set(id, controller);
    menu.id = id;
    avatar.setAttribute("aria-controls", id);
    let open = false;

    // Keep the notch under the avatar even when the header wraps on mobile.
    function position() {
        const x = root.getBoundingClientRect().left;
        const width = menu.offsetWidth;
        const left = Math.max(12, Math.min(x + 23 - width / 2, document.documentElement.clientWidth - width - 12));
        root.style.setProperty("--menu-left", left - x + "px");
        root.style.setProperty("--pivot", x + 23 - left + "px");
    }

    function show(value, focusIndex) {
        open = value;
        if (open) position();
        root.classList.toggle("is-open", open);
        avatar.setAttribute("aria-expanded", String(open));
        menu.setAttribute("aria-hidden", String(!open));
        menu.inert = !open;
        if (focusIndex !== undefined) items.at(focusIndex).focus({ preventScroll: true });
    }
    show(false);
    avatar.addEventListener("click", () => show(!open), { signal });
    root.addEventListener("keydown", e => {
        const index = items.indexOf(document.activeElement);
        if (e.key === "Escape" && open) {
            e.preventDefault();
            e.stopPropagation();
            show(false);
            avatar.focus({ preventScroll: true });
        } else if (e.key === "Tab") {
            show(false);
        } else if (e.key === "ArrowDown" || e.key === "ArrowUp") {
            e.preventDefault();
            const down = e.key === "ArrowDown";
            show(true, index < 0 ? (down ? 0 : -1) : (index + (down ? 1 : -1) + items.length) % items.length);
        } else if (open && (e.key === "Home" || e.key === "End")) {
            e.preventDefault();
            show(true, e.key === "Home" ? 0 : -1);
        }
    }, { signal });
    menu.addEventListener("click", e => {
        if (!e.target.closest('[role="menuitem"]')) return;
        show(false);
        avatar.focus({ preventScroll: true });
    }, { signal });
    document.addEventListener("pointerdown", e => {
        if (open && !root.contains(e.target)) show(false);
    }, { capture: true, signal });
    window.addEventListener("resize", () => { if (open) position(); }, { signal });
}

export function detach(id) {
    listeners.get(id)?.abort();
    listeners.delete(id);
}
