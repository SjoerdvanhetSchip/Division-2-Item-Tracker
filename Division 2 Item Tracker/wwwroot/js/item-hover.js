let isRegistered = false;
let frameId = 0;

const openPanelSelector = [
    ".item-row:hover > .item-stats",
    ".item-row:focus-within > .item-stats",
    ".item-talent:hover > .item-talent-detail",
    ".item-talent:focus-within > .item-talent-detail",
].join(", ");

const panelGapPixels = 4;

function placePanel(panel) {
    if (getComputedStyle(panel).display === "none") {
        panel.classList.remove("opens-up");
        return;
    }

    const anchor = panel.parentElement;
    if (!anchor) {
        return;
    }

    const anchorRect = anchor.getBoundingClientRect();
    const spaceBelow = window.innerHeight - anchorRect.bottom - panelGapPixels;
    const spaceAbove = anchorRect.top - panelGapPixels;
    const opensUp = panel.offsetHeight > spaceBelow && spaceAbove > spaceBelow;

    panel.classList.toggle("opens-up", opensUp);
}

function placeOpenPanels() {
    for (const panel of document.querySelectorAll(openPanelSelector)) {
        placePanel(panel);
    }
}

function schedulePlacement() {
    placeOpenPanels();
    if (frameId !== 0) {
        return;
    }

    frameId = requestAnimationFrame(() => {
        frameId = 0;
        placeOpenPanels();
    });
}

export function register() {
    if (isRegistered) {
        return;
    }

    isRegistered = true;
    document.addEventListener("pointerover", schedulePlacement);
    document.addEventListener("focusin", schedulePlacement);
    document.addEventListener("scroll", schedulePlacement, { capture: true, passive: true });
    window.addEventListener("resize", schedulePlacement);
}
