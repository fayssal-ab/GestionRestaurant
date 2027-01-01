// Formulaires de réservation et de table.
(function () {
    "use strict";

    // Efface l'erreur dès que le champ est corrigé. Sinon elle disparaît au clic suivant,
    // la page se décale et le bouton ou la table visés ne reçoivent pas le clic.
    document.addEventListener("input", function (e) {
        if (e.target.classList.contains("input-validation-error")) $(e.target).valid();
    });

    // La suite concerne seulement la réservation : date envoyée au serveur et heure de fin proposée
    if (!document.getElementById("form-reservation")) return;

    const dateHeure = document.getElementById("DateHeure"); // champ caché envoyé au serveur
    const jour = document.getElementById("Jour");
    const debut = document.getElementById("HeureDebut");
    const fin = document.getElementById("HeureFin");

    // DateHeure = date + heure de début. L'action Annuler compare DateHeure à l'heure actuelle.
    function synchroniserDate() {
        dateHeure.value = jour.value ? jour.value + "T" + (debut.value.slice(0, 5) || "00:00") : "";
    }

    // Propose une fin 1 h 30 après le début, tant que l'utilisateur n'a pas choisi la sienne.
    let finProposee = fin.value === "";
    function proposerFin() {
        if (!finProposee || !debut.value) return;
        const [h, m] = debut.value.split(":").map(Number);
        const minutes = Math.min(h * 60 + m + 90, 23 * 60 + 59);
        fin.value = String(Math.floor(minutes / 60)).padStart(2, "0") + ":" + String(minutes % 60).padStart(2, "0");
    }

    jour.addEventListener("input", function () {
        synchroniserDate();
        // L'erreur renvoyée par le serveur ne concerne plus la nouvelle date
        document.getElementById("erreur-date").textContent = "";
    });
    debut.addEventListener("input", function () {
        proposerFin();
        synchroniserDate();
    });
    fin.addEventListener("input", function () { finProposee = fin.value === ""; });

    // pageshow : aussi après un retour arrière, quand le navigateur remet les anciennes valeurs
    window.addEventListener("pageshow", synchroniserDate);
    synchroniserDate();
})();
