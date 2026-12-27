(function () {
    const corps = document.getElementById("corps-lignes");
    const template = document.getElementById("template-ligne");
    const btnAjouter = document.getElementById("btn-ajouter-ligne");
    const groupeTable = document.getElementById("groupe-table");
    const selectTable = document.getElementById("TableRestaurantId");
    const totalEl = document.getElementById("total-commande");

    function mettreAJourMode() {
        const radioSurPlace = document.getElementById("mode-sur-place");
        if (!radioSurPlace || !groupeTable) return;

        if (radioSurPlace.checked) {
            groupeTable.style.display = "";
        } else {
            groupeTable.style.display = "none";
            if (selectTable) selectTable.value = "";
        }
    }

    function reindexerLignes() {
        if (!corps) return;
        const lignes = corps.querySelectorAll("tr.ligne-commande");
        lignes.forEach((tr, idx) => {
            const sel = tr.querySelector(".select-plat");
            const qty = tr.querySelector(".input-quantite");
            const perso = tr.querySelector(".input-perso");
            if (sel) sel.name = `Lignes[${idx}].PlatId`;
            if (qty) qty.name = `Lignes[${idx}].Quantite`;
            if (perso) perso.name = `Lignes[${idx}].Personnalisation`;
        });
    }

    function recalculerTotaux() {
        if (!corps) return;
        let total = 0;
        const lignes = corps.querySelectorAll("tr.ligne-commande");
        lignes.forEach((tr) => {
            const sel = tr.querySelector(".select-plat");
            const qtyInput = tr.querySelector(".input-quantite");
            const puEl = tr.querySelector(".prix-unitaire");
            const stEl = tr.querySelector(".sous-total");

            const option = sel && sel.selectedOptions[0];
            const prix = option ? parseFloat(option.dataset.prix || "0") : 0;
            const qte = Math.max(0, parseInt(qtyInput?.value || "0", 10) || 0);
            const sousTotal = prix * qte;

            if (puEl) puEl.textContent = prix.toFixed(2);
            if (stEl) stEl.textContent = sousTotal.toFixed(2);
            total += sousTotal;
        });

        if (totalEl) totalEl.textContent = total.toFixed(2);
    }

    document.querySelectorAll(".mode-radio").forEach(r => r.addEventListener("change", mettreAJourMode));

    if (btnAjouter && corps && template) {
        btnAjouter.addEventListener("click", function () {
            const clone = template.content.cloneNode(true);
            corps.appendChild(clone);
            reindexerLignes();
            recalculerTotaux();
        });

        corps.addEventListener("change", function (e) {
            if (e.target.classList.contains("select-plat") || e.target.classList.contains("input-quantite")) {
                recalculerTotaux();
            }
        });

        corps.addEventListener("input", function (e) {
            if (e.target.classList.contains("input-quantite")) {
                recalculerTotaux();
            }
        });

        corps.addEventListener("click", function (e) {
            const btn = e.target.closest(".btn-supprimer-ligne");
            if (!btn) return;
            const lignes = corps.querySelectorAll("tr.ligne-commande");
            if (lignes.length <= 1) {
                const row = lignes[0];
                row.querySelector(".select-plat").value = "";
                row.querySelector(".input-quantite").value = 1;
                row.querySelector(".input-perso").value = "";
            } else {
                btn.closest("tr.ligne-commande").remove();
                reindexerLignes();
            }
            recalculerTotaux();
        });
    }

    mettreAJourMode();
    reindexerLignes();
    recalculerTotaux();
})();
