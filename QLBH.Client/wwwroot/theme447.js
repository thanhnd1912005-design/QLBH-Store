const key = "qlbh.theme";
const system = matchMedia("(prefers-color-scheme: dark)");
let listener;

function display(dark) {
    document.documentElement.dataset.theme = dark ? "dark" : "light";
    return dark;
}

export function initialize(component) {
    detach();
    let saved;
    try { saved = localStorage.getItem(key); } catch { /* Storage can be disabled. */ }
    if (saved === "dark" || saved === "light") return display(saved === "dark");
    listener = event => component.invokeMethodAsync("SystemThemeChanged", display(event.matches));
    system.addEventListener("change", listener);
    return display(system.matches);
}

export function selectTheme(dark) {
    detach();
    display(dark);
    try { localStorage.setItem(key, document.documentElement.dataset.theme); } catch { /* Session only. */ }
}

export function detach() {
    if (listener) system.removeEventListener("change", listener);
    listener = undefined;
}
