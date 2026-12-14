// Drag and drop for Solitaire cards and runs. The page decides legality through the Manager; this only reports the drop.
window.solitaireDrag = (() => {
    let page = null;
    let dragged = null;

    document.addEventListener('dragstart', event => {
        const card = event.target.closest?.('.solitaire button.sol-card[data-pile]');
        if (!card || !event.dataTransfer) {
            return;
        }

        dragged = { pile: card.dataset.pile, run: Number(card.dataset.run) };
        event.dataTransfer.setData('text/plain', 'solitaire-card');
        event.dataTransfer.effectAllowed = 'move';
        card.closest('.solitaire').classList.add('dragging');
    });

    document.addEventListener('dragover', event => {
        if (dragged && event.target.closest?.('.solitaire .sol-pile')) {
            event.preventDefault();
        }
    });

    document.addEventListener('drop', event => {
        const pile = event.target.closest?.('.solitaire .sol-pile[data-pile]');
        if (dragged && pile && page) {
            event.preventDefault();
            page.invokeMethodAsync('DropAsync', dragged.pile, dragged.run, pile.dataset.pile);
        }
    });

    document.addEventListener('dragend', () => {
        dragged = null;
        document.querySelector('.solitaire')?.classList.remove('dragging');
    });

    return { register: reference => { page = reference; } };
})();