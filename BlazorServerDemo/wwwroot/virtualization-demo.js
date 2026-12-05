export function scrollToStart(element) {
    element.scrollTop = 0;
}

export function resizeRowAbove(element) {
    const top = element.getBoundingClientRect().top + element.clientTop;
    const rows = [...element.querySelectorAll(".virtualize-item")];
    const row = rows.findLast(item => item.getBoundingClientRect().bottom <= top);
    if (!row) {
        return false;
    }

    const details = row.querySelector("details");
    details.open = !details.open;
    return true;
}
