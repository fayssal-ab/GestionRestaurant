// Formulaire de commande (Create et Edit).
// Les lignes du récapitulatif (#lignes) sont la seule source de vérité : tout le reste est recalculé par actualiser().
// Les totaux affichés sont des estimations, le serveur refait le calcul.
(function () {
    "use strict";

    const form = document.getElementById("form-commande");
    if (!form) return;

    const QTE_MAX = 100;
    const el = id => document.getElementById(id);
    const liste = el("lignes");
    const modele = el("modele-ligne");
    const recap = el("recap");
    const barre = el("barre-commande");
    const selectTable = el("TableRestaurantId");
    const selectClient = el("ClientId"); // absent pour un client
    let recapVisible = false;

    const dh = montant => montant.toFixed(2) + " DH";
    const toutesLesLignes = () => Array.from(liste.querySelectorAll(".recap-ligne"));
    const champPlat = ligne => ligne.querySelector(".champ-plat");
    const champQuantite = ligne => ligne.querySelector(".champ-quantite");
    const champNote = ligne => ligne.querySelector(".champ-note");
    const quantite = ligne => parseInt(champQuantite(ligne).value, 10) || 0;
    const lignesDuPlat = id => toutesLesLignes().filter(l => champPlat(l).value === id);

    // ---------- Affichage ----------
    function actualiser() {
        const lignes = toutesLesLignes();
        let total = 0, articles = 0;

        lignes.forEach(function (ligne, i) {
            const q = quantite(ligne);
            const sousTotal = Math.round(parseFloat(ligne.dataset.prix) * q * 100) / 100;
            const nom = ligne.dataset.nom;
            total += sousTotal;
            articles += q;

            // Index continus depuis 0, attendus par le serveur
            champPlat(ligne).name = `Lignes[${i}].PlatId`;
            champQuantite(ligne).name = `Lignes[${i}].Quantite`;
            champNote(ligne).name = `Lignes[${i}].Personnalisation`;

            ligne.querySelector(".ligne-nom").textContent = nom;
            ligne.querySelector(".sous-total").textContent = dh(sousTotal);
            ligne.querySelector(".btn-moins").disabled = q <= 1;
            ligne.querySelector(".btn-plus").disabled = q >= QTE_MAX;
            ligne.querySelector(".btn-moins").setAttribute("aria-label", "Diminuer : " + nom);
            ligne.querySelector(".btn-plus").setAttribute("aria-label", "Augmenter : " + nom);
            ligne.querySelector(".btn-retirer").setAttribute("aria-label", "Retirer : " + nom);
            champQuantite(ligne).setAttribute("aria-label", "Quantité : " + nom);
        });

        document.querySelectorAll(".plat").forEach(function (plat) {
            const siennes = lignesDuPlat(plat.dataset.id);
            plat.querySelector(".btn-ajouter").hidden = siennes.length > 0;
            plat.querySelector(".quantite").hidden = siennes.length === 0;
            plat.querySelector(".plat-quantite").textContent = siennes.reduce((somme, l) => somme + quantite(l), 0);
            plat.querySelector(".btn-plus").disabled = siennes.length > 0 && quantite(siennes[siennes.length - 1]) >= QTE_MAX;
        });

        el("total").textContent = dh(total);
        el("barre-total").textContent = dh(total);
        el("barre-articles").textContent = articles + (articles > 1 ? " articles" : " article");
        el("recap-vide").hidden = lignes.length > 0;
        if (lignes.length > 0) el("erreur-plats").textContent = "";
        actualiserBarre();
    }

    function actualiserBarre() {
        barre.hidden = recapVisible || toutesLesLignes().length === 0;
    }

    function annoncer(texte) {
        el("annonce").textContent = `${texte}. Total ${el("total").textContent}.`;
    }

    // ---------- Actions sur les lignes ----------
    function ajouterLigne(id, nom, prix, apres) {
        const ligne = modele.content.querySelector(".recap-ligne").cloneNode(true);
        champPlat(ligne).value = id;
        ligne.dataset.nom = nom;
        ligne.dataset.prix = prix;
        if (apres) apres.after(ligne); else liste.append(ligne);
        actualiser();
        return ligne;
    }

    function changerQuantite(ligne, valeur) {
        champQuantite(ligne).value = Math.min(QTE_MAX, Math.max(1, valeur));
        ligne.querySelectorAll(".erreur-ligne").forEach(e => e.remove());
        actualiser();
        annoncer(`${ligne.dataset.nom} : ${quantite(ligne)}`);
    }

    function retirer(ligne) {
        ligne.remove();
        actualiser();
        annoncer(ligne.dataset.nom + " retiré de la commande");
    }

    function ouvrirNote(ligne) {
        ligne.querySelector(".recap-note").hidden = false;
        ligne.querySelector(".btn-noter").hidden = true;
        champNote(ligne).focus();
    }

    // Liste des plats : + et - agissent sur la dernière ligne de ce plat
    form.addEventListener("click", function (e) {
        const bouton = e.target.closest("button");
        const plat = bouton && bouton.closest(".plat");
        if (!plat) return;
        const { id, nom, prix } = plat.dataset;
        const derniere = lignesDuPlat(id).pop();

        if (!derniere) {
            ajouterLigne(id, nom, prix);
            annoncer(nom + " ajouté à la commande");
            plat.querySelector(".btn-plus").focus(); // le bouton Ajouter vient de disparaître
        } else if (bouton.classList.contains("btn-plus")) {
            changerQuantite(derniere, quantite(derniere) + 1);
        } else if (quantite(derniere) > 1) {
            changerQuantite(derniere, quantite(derniere) - 1);
        } else {
            retirer(derniere);
            if (lignesDuPlat(id).length === 0) plat.querySelector(".btn-ajouter").focus();
        }
    });

    // Récapitulatif
    liste.addEventListener("click", function (e) {
        const bouton = e.target.closest("button");
        if (!bouton) return;
        const ligne = bouton.closest(".recap-ligne");

        if (bouton.classList.contains("btn-plus")) {
            changerQuantite(ligne, quantite(ligne) + 1);
        } else if (bouton.classList.contains("btn-moins")) {
            changerQuantite(ligne, quantite(ligne) - 1);
            if (bouton.disabled) ligne.querySelector(".btn-plus").focus();
        } else if (bouton.classList.contains("btn-noter")) {
            ouvrirNote(ligne);
        } else if (bouton.classList.contains("btn-dupliquer")) {
            ouvrirNote(ajouterLigne(champPlat(ligne).value, ligne.dataset.nom, ligne.dataset.prix, ligne));
            annoncer(ligne.dataset.nom + " ajouté sur une autre ligne");
        } else if (bouton.classList.contains("btn-retirer")) {
            const voisine = ligne.nextElementSibling || ligne.previousElementSibling;
            retirer(ligne);
            (voisine ? voisine.querySelector(".btn-retirer") : recap).focus();
        }
    });

    liste.addEventListener("input", function (e) {
        if (e.target.matches(".champ-quantite")) actualiser();
    });
    liste.addEventListener("change", function (e) {
        // Saisie vide ou hors limites : ramenée entre 1 et 100
        if (e.target.matches(".champ-quantite")) changerQuantite(e.target.closest(".recap-ligne"), parseInt(e.target.value, 10) || 1);
    });
    liste.addEventListener("keydown", function (e) {
        // Entrée dans une quantité valide la saisie, sans envoyer la commande
        if (e.key === "Enter" && e.target.matches(".champ-quantite")) {
            e.preventDefault();
            changerQuantite(e.target.closest(".recap-ligne"), parseInt(e.target.value, 10) || 1);
        }
    });

    // ---------- Mode, table, client ----------
    function actualiserMode() {
        const surPlace = el("mode-sur-place").checked;
        el("groupe-table").hidden = !surPlace;
        selectTable.disabled = !surPlace; // pas de table envoyée pour « à emporter »
    }
    form.querySelectorAll("input[name=ModeCommande]").forEach(r => r.addEventListener("change", actualiserMode));

    function afficherErreur(select, texte) {
        const message = el(select.getAttribute("aria-describedby"));
        message.textContent = texte;
        message.className = texte ? "field-validation-error" : "field-validation-valid";
        select.classList.toggle("input-validation-error", texte !== "");
        select.setAttribute("aria-invalid", texte !== "");
    }
    [selectTable, selectClient].forEach(function (select) {
        if (select) select.addEventListener("change", () => afficherErreur(select, ""));
    });

    // ---------- Envoi ----------
    form.addEventListener("submit", function (e) {
        const aCorriger = [];
        if (!selectTable.disabled && !selectTable.value) {
            afficherErreur(selectTable, "Choisissez une table pour une commande sur place.");
            aCorriger.push(selectTable);
        }
        if (selectClient && !selectClient.value) {
            afficherErreur(selectClient, "Choisissez un client.");
            aCorriger.push(selectClient);
        }
        if (toutesLesLignes().length === 0) {
            el("erreur-plats").textContent = "Ajoutez au moins un plat à la commande.";
            aCorriger.push(recap);
        }
        if (aCorriger.length > 0) {
            e.preventDefault();
            aCorriger[0].focus();
        }
    });

    // ---------- Barre du bas (téléphone, tablette) ----------
    new IntersectionObserver(function (entrees) {
        recapVisible = entrees[entrees.length - 1].isIntersecting;
        actualiserBarre();
    }, { rootMargin: "0px 0px -140px 0px" }).observe(recap);

    actualiserMode();
    actualiser();
})();
