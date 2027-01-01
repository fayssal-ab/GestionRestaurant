// Formulaires de comptes : mot de passe visible et accès direct aux erreurs.
(function () {
    "use strict";

    const boutons = document.querySelectorAll("[data-voir-mdp]");

    function afficher(bouton, visible) {
        document.getElementById(bouton.dataset.voirMdp).type = visible ? "text" : "password";
        bouton.setAttribute("aria-pressed", visible);
        bouton.querySelector(".bi").className = visible ? "bi bi-eye-slash" : "bi bi-eye";
    }

    // Le bouton est caché dans la page tant que JavaScript n'est pas chargé
    boutons.forEach(function (bouton) {
        bouton.hidden = false;
        bouton.addEventListener("click", function () {
            afficher(bouton, bouton.getAttribute("aria-pressed") !== "true");
        });
    });

    // On masque avant l'envoi, pour que le navigateur reconnaisse un mot de passe
    document.addEventListener("submit", function (e) {
        if (!e.defaultPrevented) boutons.forEach(function (b) { afficher(b, false); });
    });

    // Un champ en erreur est revérifié dès sa correction (collage et remplissage automatique compris).
    // Sinon l'erreur disparaît au moment du clic sur « Envoyer », le bouton bouge et le clic est perdu.
    document.addEventListener("input", function (e) {
        if (e.target.matches("form .input-validation-error")) $(e.target).valid();
    });

    // Erreurs renvoyées par le serveur : les relier à leur champ
    document.querySelectorAll("span.field-validation-error[data-valmsg-for]").forEach(function (erreur) {
        const champ = document.getElementById(erreur.dataset.valmsgFor);
        if (!champ) return;
        erreur.id = champ.id + "-erreur";
        champ.setAttribute("aria-invalid", "true");
        champ.setAttribute("aria-describedby", ((champ.getAttribute("aria-describedby") || "") + " " + erreur.id).trim());
    });

    // ... puis aller à la première
    const premiere = document.querySelector(".validation-summary-errors, .input-validation-error");
    if (premiere) {
        if (premiere.matches("div")) premiere.tabIndex = -1;
        premiere.focus();
    }
})();
