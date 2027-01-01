// Accueil visiteur : mur de zellige, repas au défilement, portes.
// La classe "anime" est posée dans Home/Index.cshtml ; sans elle, le mur est dessiné une seule fois.
(function () {
    "use strict";
    const anime = document.documentElement.classList.contains("anime");
    const borne = (v, a = 0, b = 1) => Math.min(b, Math.max(a, v));
    const doux = (v) => { v = borne(v); return v * v * (3 - 2 * v); };
    // Avancement d'une section haute dont la scène est collée : 0 à l'entrée, 1 à la sortie
    const avancement = (section, scene) => {
        const course = section.offsetHeight - scene.offsetHeight;
        return course > 0 ? borne((scene.getBoundingClientRect().top - section.getBoundingClientRect().top) / course) : 0;
    };

    /* ---------- 1. Le mur de zellige ---------- */
    const mur = document.querySelector(".mur");
    const scene = mur.querySelector(".mur-scene");
    const toile = mur.querySelector(".mur-zellige");
    const photo = mur.querySelector(".mur-photo");
    const texte = mur.querySelector(".mur-texte");
    const fin = mur.querySelector(".mur-fin");
    const ctx = toile.getContext("2d");

    // Pour un carreau de côté 100 : l'étoile à huit branches, et la croix qui remplit le vide entre quatre étoiles
    const forme = (points) => {
        const p = new Path2D();
        points.forEach(([x, y], i) => i ? p.lineTo(x, y) : p.moveTo(x, y));
        p.closePath();
        return p;
    };
    const a = 35.4, b = 14.6;
    const ETOILE = forme([[50, 0], [a, b], [a, a], [b, a], [0, 50], [-b, a], [-a, a], [-a, b], [-50, 0], [-a, -b], [-a, -a], [-b, -a], [0, -50], [b, -a], [a, -a], [a, -b]]);
    const CROIX = forme([[0, 50], [b, a], [b, b], [a, b], [50, 0], [a, -b], [b, -b], [b, -a], [0, -50], [-b, -a], [-b, -b], [-a, -b], [-50, 0], [-a, b], [-b, b], [-b, a]]);
    const VIFS = [["#f3e4d3", "#14463d", "#d9a441"], ["#1b5c50", "#f3e4d3", "#8b2e1f"], ["#c65f3f", "#5c1d13", "#f3e4d3"], ["#d9a441", "#7a2a1b", "#f3e4d3"], ["#5c1d13", "#d9a441", "#1b5c50"]];
    const CALME = ["#8b2e1f", "#84291b", "#8b2e1f"];

    let L = 0, H = 0, cote = 90, petit = false, carreaux = [], ondes = [];
    const oeil = { x: 0, y: 0, cx: 0, cy: 0, r: 0 };
    let dernierGeste = -1e9, debut = 0, dernier = 0, boucle = 0, murVisible = true;

    const hasard = (i, j) => { const s = Math.sin(i * 127.1 + j * 311.7) * 43758.5453; return s - Math.floor(s); };
    const repos = () => petit ? [L * .5, H * .2] : [L * .76, H * .47];

    function mesurer() {
        const r = scene.getBoundingClientRect();
        if (Math.abs(r.width - L) < 1 && Math.abs(r.height - H) < 1) return;
        L = r.width; H = r.height; petit = L < 768;
        const dpr = Math.min(window.devicePixelRatio || 1, 2);
        toile.width = Math.round(L * dpr); toile.height = Math.round(H * dpr);
        cote = petit ? L / 6 : borne(L / 15, 70, 116);

        // Zone calme : sous le titre, les carreaux restent brique et fermés pour garder le texte lisible
        const t = texte.getBoundingClientRect();
        const bord = (n) => { const g = document.createRange(); g.selectNodeContents(n); return g.getBoundingClientRect().right; };
        const droite = Math.max(...[...texte.querySelectorAll(".ligne > span, p, .btn:last-child")].map(bord)) - r.left;
        const haut = t.top - r.top;
        const calme = (x, y) => petit ? doux((y - haut + cote * .9) / (cote * .5)) : 1 - doux((x - droite - cote * .55) / (cote * .6));

        carreaux = [];
        const nc = Math.ceil(L / cote) + 1, nl = Math.ceil(H / cote) + 1;
        const ox = (L - (nc - 1) * cote) / 2, oy = (H - (nl - 1) * cote) / 2;
        for (let j = -1; j <= nl; j++) for (let i = -1; i <= nc; i++) {
            const x = ox + i * cote, y = oy + j * cote, ca = calme(x, y);
            // Couleurs en losanges concentriques, comme un vrai panneau
            const m = Math.abs(i - Math.round(nc * (petit ? .5 : .74))) + Math.abs(j - Math.round(nl * (petit ? .2 : .47)));
            carreaux.push({ x, y, ca, o: 0, sens: (i + j) % 2 ? 1 : -1, c: ca > .5 ? CALME : VIFS[m % VIFS.length], vif: ca <= .5, t: hasard(i, j) });
            const x2 = x + cote / 2, y2 = y + cote / 2, cb = calme(x2, y2);
            carreaux.push({ x: x2, y: y2, ca: cb, o: 0, croix: true, sens: 1, c: cb > .5 ? ["#7c2618"] : ["#9c3a27"], vif: cb <= .5, t: hasard(i + 40, j) });
        }
        if (!debut) [oeil.x, oeil.y] = repos();
    }

    function dessiner(temps, p, dt) {
        const dpr = toile.width / L, tout = Math.hypot(L, H) * 1.1;
        const ouvre = doux((p - .04) / .8);
        const base = (petit ? .36 * L : .2 * Math.min(L, H * 1.7)) * (anime ? doux((temps - debut - 350) / 1100) : 1);
        oeil.r = base + (tout - base) * ouvre;
        const libre = doux((p - .12) / .25); // la zone calme cède au défilement
        ctx.setTransform(1, 0, 0, 1, 0, 0);
        ctx.clearRect(0, 0, toile.width, toile.height);
        for (const k of carreaux) {
            const d = Math.hypot(k.x - oeil.x, k.y - oeil.y);
            let but = doux((oeil.r - d) / (cote * 1.5) + .35 + (k.t - .5) * .35);
            for (const o of ondes) but = Math.max(but, doux(1 - Math.abs(d2(k, o) - o.r) / (cote * 1.1)) * o.f);
            but *= 1 - k.ca * (1 - libre);
            k.o += (but - k.o) * (dt ? 1 - Math.exp(-dt / 110) : 1);
            if (k.o > .985) continue;
            const e = cote / 100 * .972 * (1 - k.o), r = k.o * 1.6 * k.sens, c = Math.cos(r) * e * dpr, s = Math.sin(r) * e * dpr;
            ctx.setTransform(c, s, -s, c, k.x * dpr, k.y * dpr);
            ctx.fillStyle = k.c[0];
            ctx.fill(k.croix ? CROIX : ETOILE);
            // Reflet d'émail autour de la lumière portée par le curseur
            const reflet = (k.vif && !k.croix ? .2 : .07) * borne(1 - Math.abs(d - oeil.r * 1.25) / (cote * 2.4)) * (.4 + k.t);
            if (reflet > .01) { ctx.fillStyle = `rgba(255,255,255,${reflet.toFixed(3)})`; ctx.fill(k.croix ? CROIX : ETOILE); }
            if (!k.croix) {
                ctx.transform(.62, 0, 0, .62, 0, 0); ctx.fillStyle = k.c[1]; ctx.fill(ETOILE);
                ctx.transform(.46, 0, 0, .46, 0, 0); ctx.fillStyle = k.c[2]; ctx.fill(ETOILE);
            }
        }
    }
    const d2 = (k, o) => Math.hypot(k.x - o.x, k.y - o.y);

    function image(temps) {
        boucle = 0;
        if (!murVisible || document.hidden) { dernier = 0; return; }
        if (!debut) debut = temps;
        const dt = dernier ? Math.min(temps - dernier, 60) : 16; dernier = temps;
        const p = avancement(mur, scene);

        // Sans geste, l'ouverture se promène quelques secondes puis se pose
        const calme = temps - dernierGeste;
        if (calme > 2500) {
            const [rx, ry] = repos(), ampl = calme > 1e8 ? 1 - doux((temps - debut - 3500) / 1500) : 0;
            oeil.cx = rx + Math.sin(temps / 900) * cote * .8 * ampl;
            oeil.cy = ry + Math.cos(temps / 1200) * cote * .5 * ampl;
        }
        const suit = 1 - Math.exp(-dt / 130);
        oeil.x += (oeil.cx - oeil.x) * suit; oeil.y += (oeil.cy - oeil.y) * suit;
        ondes = ondes.filter((o) => { o.r += dt * .95; o.f = 1 - o.r / o.max; return o.f > 0; });

        dessiner(temps, p, dt);

        const q = doux(p / .85), z = 1.4 - .36 * q;
        photo.style.transform = petit ? `translateY(${-19 * (1 - q)}%) scale(${z})` : `translateX(${18 * (1 - q)}%) scale(${z})`;
        const part = doux((p - .08) / .22);
        texte.style.transform = `translateY(${-part * 90}px)`;
        texte.style.opacity = 1 - part;
        texte.style.visibility = part > .98 ? "hidden" : "";
        fin.classList.toggle("visible", p > .62);
        boucle = requestAnimationFrame(image);
    }
    const relancer = () => { if (anime && !boucle) boucle = requestAnimationFrame(image); };

    if (anime) {
        const viser = (e) => {
            const r = scene.getBoundingClientRect();
            oeil.cx = e.clientX - r.left; oeil.cy = e.clientY - r.top; dernierGeste = performance.now();
        };
        scene.addEventListener("pointermove", viser);
        scene.addEventListener("pointerdown", (e) => {
            if (e.target.closest("a")) return;
            viser(e);
            ondes.push({ x: oeil.cx, y: oeil.cy, r: 0, f: 1, max: Math.hypot(L, H) * .8 });
            if (ondes.length > 4) ondes.shift();
        });
        new IntersectionObserver(([e]) => { murVisible = e.isIntersecting; relancer(); }).observe(mur);
        document.addEventListener("visibilitychange", relancer);
    }
    const refaire = () => {
        mesurer();
        if (!anime) { [oeil.x, oeil.y] = repos(); dessiner(0, 0, 0); } else relancer();
    };
    // Les polices changent la largeur du titre, donc la zone calme
    document.fonts.ready.then(() => { L = 0; refaire(); });
    new ResizeObserver(refaire).observe(scene);
    if (!anime) return;

    /* ---------- 2. Le repas ---------- */
    const repas = document.querySelector(".repas");
    const table = repas.querySelector(".repas-scene");
    const plats = [...repas.querySelectorAll(".plat")];
    const photos = plats.map((p) => p.querySelector(".plat-photo"));
    const boutons = [...repas.querySelectorAll("[data-aller]")];
    const trait = repas.querySelector(".repas-trait");
    const souris = { x: 0, y: 0, cx: 0, cy: 0 };
    let repasVisible = false, tour = 0;

    function servir() {
        tour = 0;
        if (!repasVisible) return;
        const q = avancement(repas, table) * (plats.length - 1 + .5);  // le dernier plat reste un peu à l'écran
        const actif = Math.min(plats.length - 1, Math.max(0, Math.round(q)));
        if (repas.dataset.plat !== String(actif)) {
            repas.dataset.plat = actif;
            plats.forEach((p, i) => p.classList.toggle("actif", i === actif));
            boutons.forEach((b, i) => b.setAttribute("aria-current", i === actif));
        }
        photos.forEach((f, i) => {
            const e = i ? doux((q - i + .72) / .5) : 1;         // l'étoile du plat grandit par-dessus la précédente
            f.style.setProperty("--s", e.toFixed(4));
            f.style.setProperty("--r", `${((1 - e) * -135 + q * 14).toFixed(2)}deg`);
            f.style.setProperty("--z", (1.32 - .2 * e).toFixed(3));
            f.style.visibility = e > 0 && q - i < .79 ? "visible" : "hidden"; // caché dès que la suivante le recouvre
        });
        souris.x += (souris.cx - souris.x) * .09; souris.y += (souris.cy - souris.y) * .09;
        table.style.setProperty("--px", `${souris.x.toFixed(1)}px`);
        table.style.setProperty("--py", `${souris.y.toFixed(1)}px`);
        trait.style.setProperty("--rt", `${(-q * 60).toFixed(2)}deg`);
        tour = requestAnimationFrame(servir);
    }
    table.addEventListener("pointermove", (e) => {
        if (e.pointerType !== "mouse") return;
        souris.cx = (e.clientX / innerWidth - .5) * -46; souris.cy = (e.clientY / innerHeight - .5) * -36;
    });
    boutons.forEach((b) => b.addEventListener("click", () => {
        const course = repas.offsetHeight - table.offsetHeight;
        const haut = repas.getBoundingClientRect().top + scrollY - parseFloat(getComputedStyle(table).top);
        scrollTo({ top: haut + course * (+b.dataset.aller / (plats.length - 1 + .5)) + 2, behavior: "smooth" });
    }));
    new IntersectionObserver(([e]) => { repasVisible = e.isIntersecting; if (repasVisible && !tour) servir(); }).observe(repas);

    /* ---------- 3. Les portes ---------- */
    const tactile = matchMedia("(hover: none)").matches;
    const vues = new IntersectionObserver((entrees) => entrees.forEach((e) => {
        e.target.classList.toggle("vue", e.isIntersecting);
        if (tactile) e.target.classList.toggle("ouverte", e.isIntersecting);
    }), { threshold: .45 });
    document.querySelectorAll(".porte").forEach((p) => vues.observe(p));
})();
