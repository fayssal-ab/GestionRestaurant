// Accueil client : lettres et ingrédients qui réagissent à la souris, suivi des commandes rafraîchi tout seul.
(function () {
    "use strict";

    /* ---------- Suivi en direct ---------- */
    // On relit la page et on remplace le bloc s'il a changé : aucune route à ajouter côté serveur.
    async function rafraichir() {
        const direct = document.getElementById("direct");
        if (document.hidden || !direct.dataset.suivre || direct.contains(document.activeElement)) return;
        try {
            const reponse = await fetch(location.pathname, { headers: { "X-Requested-With": "fetch" } });
            if (!reponse.ok) return;
            const nouveau = new DOMParser().parseFromString(await reponse.text(), "text/html").getElementById("direct");
            if (nouveau && nouveau.innerHTML !== direct.innerHTML) direct.replaceWith(nouveau);
        } catch { /* hors ligne : on réessaie au prochain tour */ }
    }
    if (document.getElementById("direct").dataset.suivre) {
        setInterval(rafraichir, 20000);
        document.addEventListener("visibilitychange", rafraichir);
    }

    /* ---------- Lettres et ingrédients ---------- */
    if (!document.documentElement.classList.contains("anime")) return;
    const { borne, decouper, situer, animer, suiviDefilement } = window.Lettres;
    const salon = document.querySelector(".salon"), plat = salon.querySelector(".salon-plat"), h1 = salon.querySelector("h1");
    const titre = [...h1.querySelectorAll(".ligne")].flatMap((l) => decouper(l, h1));
    const ingredients = [...salon.querySelectorAll(".salon-ingredients span")].map((s) => ({ s, x: 0, y: 0, r: 0, vx: 0, vy: 0, vr: 0, h: Math.random() }));
    const defile = suiviDefilement(), souris = { x: -1e4, y: -1e4 };
    let debut = 0, avant = 0, boucle = 0, visible = false, tour = 0, L = 0, H = 0;

    function placer() {
        const r = salon.getBoundingClientRect();
        if (Math.abs(r.width - L) < 1 && Math.abs(r.height - H) < 1) return;
        L = r.width; H = r.height;
        situer(titre, salon); situer(ingredients, salon);
    }
    function image(temps) {
        boucle = 0;
        if (!visible || document.hidden) { avant = 0; return; }
        if (!debut) debut = temps;
        const dt = avant ? borne(temps - avant, 1, 33) : 16, age = temps - debut, elan = defile();
        avant = temps;
        // Le titre tombe du haut, les ingrédients sont lancés d'en bas
        const attendre = (l, oui, y) => { if (oui) { l.x = l.vx = l.vy = l.vr = 0; l.y = y; l.r = (l.h - .5) * 200; } return oui; };
        animer(titre, dt, souris.x, souris.y, elan * 3, (l, i) => ({ x: 0, y: attendre(l, age < 150 + i * 55, -H) ? -H : 0, r: 0 }));
        animer(ingredients, dt, souris.x, souris.y, elan * 6, (l, i) => attendre(l, age < 500 + i * 90, H)
            ? { x: 0, y: H, r: l.r }
            : { x: Math.sin(temps / 1100 + i) * l.t * .06, y: Math.sin(temps / 800 + i * 1.7) * l.t * .1, r: Math.sin(temps / 1300 + i * 2.1) * 10 });
        // L'étoile tourne, la photo reste droite
        const but = (souris.x > -1e3 ? (souris.x / L - .5) * 30 : 0) + scrollY * .12 + Math.sin(temps / 2600) * 3;
        tour += (but - tour) * (1 - Math.exp(-dt / 220));
        plat.style.setProperty("--r", tour.toFixed(2) + "deg");
        boucle = requestAnimationFrame(image);
    }
    const relancer = () => { if (!boucle) boucle = requestAnimationFrame(image); };

    salon.addEventListener("pointermove", (e) => { const r = salon.getBoundingClientRect(); souris.x = e.clientX - r.left; souris.y = e.clientY - r.top; });
    salon.addEventListener("pointerleave", () => { souris.x = souris.y = -1e4; });
    salon.addEventListener("pointerdown", (e) => {
        // Un clic secoue tout ce qui traîne sur la table
        if (e.target.closest("a")) return;
        ingredients.forEach((l) => { l.vy -= 500 + l.h * 900; l.vx += (l.h - .5) * 900; l.vr += (l.h - .5) * 2400; });
    });
    document.addEventListener("visibilitychange", relancer);
    Promise.all(['700 40px "Black Burger"', "40px Counterscraps"].map((f) => document.fonts.load(f).catch(() => 0))).then(() => {
        new ResizeObserver(placer).observe(salon);
        placer();
        new IntersectionObserver(([e]) => { visible = e.isIntersecting; if (visible) relancer(); }).observe(salon);
    });
})();
