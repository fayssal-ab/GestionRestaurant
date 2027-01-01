// Comportements communs à toutes les pages.
(function () {
    "use strict";

    // Fermer un message de succès ou d'erreur
    document.addEventListener("click", function (e) {
        const bouton = e.target.closest("[data-fermer-message]");
        if (bouton) bouton.closest(".message").remove();
    });

    const modaleEl = document.getElementById("modale-confirmation");
    let formulaireEnAttente = null;

    // S'exécute après la validation jQuery : un formulaire invalide est déjà bloqué ici.
    document.addEventListener("submit", function (e) {
        if (e.defaultPrevented) return;
        const form = e.target;

        // Demande de confirmation : <form data-confirmer="...">
        if (form.dataset.confirmer && form.dataset.confirme !== "oui") {
            e.preventDefault();
            formulaireEnAttente = form;
            document.getElementById("modale-titre").textContent = form.dataset.confirmerTitre || "Confirmer";
            document.getElementById("modale-texte").textContent = form.dataset.confirmer;
            document.getElementById("modale-valider").textContent = form.dataset.confirmerAction || "Confirmer";
            bootstrap.Modal.getOrCreateInstance(modaleEl).show();
            return;
        }

        // Évite le double envoi
        if (form.method === "post") {
            form.querySelectorAll("button[type=submit]").forEach(function (b) {
                b.disabled = true;
                b.setAttribute("aria-busy", "true");
            });
        }
    });

    document.getElementById("modale-valider").addEventListener("click", function () {
        if (!formulaireEnAttente) return;
        const form = formulaireEnAttente;
        formulaireEnAttente = null;
        form.dataset.confirme = "oui";
        bootstrap.Modal.getInstance(modaleEl).hide();
        form.requestSubmit();
    });

    modaleEl.addEventListener("hidden.bs.modal", function () { formulaireEnAttente = null; });

    // Retour arrière du navigateur : réactive les boutons
    window.addEventListener("pageshow", function () {
        document.querySelectorAll("button[aria-busy]").forEach(function (b) {
            b.disabled = false;
            b.removeAttribute("aria-busy");
        });
        document.querySelectorAll("form[data-confirme]").forEach(function (f) { delete f.dataset.confirme; });
    });
})();
