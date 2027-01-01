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

    /* ---------- Lettres vivantes ----------
       Chaque lettre est un petit ressort : elle s'écarte du curseur, saute au défilement et revient à sa place. */
    function decouper(el, racine = el) {
        if (!racine.hasAttribute("aria-label")) racine.setAttribute("aria-label", racine.textContent.replace(/\s+/g, " ").trim());
        const texteBrut = el.textContent;
        el.textContent = "";
        return [...texteBrut].map((c) => {
            const s = document.createElement("span");
            s.className = "lettre"; s.setAttribute("aria-hidden", "true"); s.textContent = c === " " ? "\u00a0" : c;
            el.append(s);
            return { s, x: 0, y: 0, r: 0, vx: 0, vy: 0, vr: 0, hx: 0, hy: 0, h: Math.random() };
        });
    }
    function situer(lettres, cadre) {
        lettres.forEach((l) => { l.s.style.transform = "none"; });
        const o = cadre.getBoundingClientRect();
        lettres.forEach((l) => { const r = l.s.getBoundingClientRect(); l.hx = r.left - o.left + r.width / 2; l.hy = r.top - o.top + r.height / 2; l.t = r.height; });
    }
    // cible(l, i) donne la position voulue {x, y, r} ; elan est l'impulsion verticale due au défilement
    function animer(lettres, dt, mx, my, elan, cible) {
        const s = dt / 1000;
        lettres.forEach((l, i) => {
            const c = cible(l, i), R = l.t * .95;
            const dx = l.hx - mx, dy = l.hy - my, d = Math.hypot(dx, dy) || 1, f = d < R ? (1 - d / R) ** 1.4 : 0;
            const tx = c.x + dx / d * f * l.t * .42, ty = c.y + dy / d * f * l.t * .5, tr = c.r + f * 34 * (dx > 0 ? 1 : -1);
            l.vy -= elan * (.5 + l.h); l.vr += elan * (l.h - .5) * 1.6;
            l.vx += ((tx - l.x) * 190 - l.vx * 13) * s; l.vy += ((ty - l.y) * 190 - l.vy * 13) * s; l.vr += ((tr - l.r) * 170 - l.vr * 11) * s;
            l.x += l.vx * s; l.y += l.vy * s; l.r += l.vr * s;
            l.s.style.transform = `translate(${l.x.toFixed(1)}px,${l.y.toFixed(1)}px) rotate(${l.r.toFixed(1)}deg)`;
        });
    }
    // Défilement depuis l'image précédente, borné pour qu'un saut de page ne projette pas les lettres
    const suiviDefilement = () => { let y = scrollY; return () => { const d = borne(scrollY - y, -60, 60); y = scrollY; return d; }; };

    /* ---------- 1. Le mur de zellige ---------- */
    const mur = document.querySelector(".mur");
    const scene = mur.querySelector(".mur-scene");
    const toile = mur.querySelector(".mur-zellige");
    const photo = mur.querySelector(".mur-photo");
    const texte = mur.querySelector(".mur-texte");
    const fin = mur.querySelector(".mur-fin");
    const ctx = toile.getContext("2d");
    const titre = anime ? [...texte.querySelectorAll(".ligne")].flatMap((l) => decouper(l, texte.querySelector("h1"))) : [];
    const defileMur = suiviDefilement();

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
        situer(titre, scene);
        const t = texte.getBoundingClientRect();
        const bord = (n) => { const g = document.createRange(); g.selectNodeContents(n); return g.getBoundingClientRect().right; };
        const droite = Math.max(...[...texte.querySelectorAll(".ligne, p, .btn:last-child")].map(bord)) - r.left;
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
        const elan = defileMur();
        animer(titre, dt, oeil.cx, oeil.cy, elan * 3, (l, i) => {
            const pas_encore = temps - debut < 250 + i * 65;
            if (pas_encore) { l.x = l.vx = l.vy = l.vr = 0; l.y = -H * .9; l.r = (l.h - .5) * 90; }
            return { x: 0, y: pas_encore ? -H * .9 : 0, r: 0 };
        });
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
    const souris = { x: 0, y: 0, cx: 0, cy: 0, mx: -1e4, my: -1e4 };
    let repasVisible = false, tour = 0;

    const noms = plats.map((p) => p.querySelector("h3"));
    const [salade, tajine] = [0, 1].map((i) => decouper(noms[i]));
    const ingredients = plats.map((p) => decouper(p.querySelector(".ingredients")));
    const defileRepas = suiviDefilement();
    const mat = repas.querySelector(".repas-matiere"), g = mat.getContext("2d");
    let voile = 0, W = 0, V = 0, D = 1, grains = [], vapeurs = [], avant = 0, niveau = 0, reste = 0;

    // Atay : un second texte couleur thé, découpé par une surface qui ondule
    const verse = document.createElement("span");
    verse.className = "verse"; verse.setAttribute("aria-hidden", "true"); verse.textContent = noms[3].textContent;
    noms[3].append(verse);

    // Une bouffée de vapeur, dessinée une fois puis tamponnée
    const bouffee = document.createElement("canvas"); bouffee.width = bouffee.height = 64;
    { const c = bouffee.getContext("2d"), d = c.createRadialGradient(32, 32, 0, 32, 32, 32); d.addColorStop(0, "rgba(255,246,232,.5)"); d.addColorStop(1, "rgba(255,246,232,0)"); c.fillStyle = d; c.fillRect(0, 0, 64, 64); }

    const SEMOULE = ["#f7d881", "#ffebb5", "#ecbd55", "#fff5d6"];
    function preparer() {
        const r = table.getBoundingClientRect();
        W = r.width; V = r.height; D = Math.min(devicePixelRatio || 1, 2);
        mat.width = Math.round(W * D); mat.height = Math.round(V * D);
        situer(salade, table); situer(tajine, table); ingredients.forEach((l) => situer(l, table));

        // Couscous : on écrit le mot hors écran, puis on pose un grain sur chaque point d'encre
        const h = noms[2].getBoundingClientRect(), st = getComputedStyle(noms[2]), corps = parseFloat(st.fontSize);
        const c = document.createElement("canvas"); c.width = Math.ceil(h.width) + 20; c.height = Math.ceil(h.height);
        const e = c.getContext("2d", { willReadFrequently: true });
        e.font = `${st.fontWeight} ${corps}px ${st.fontFamily}`; e.letterSpacing = st.letterSpacing; const m = e.measureText(noms[2].textContent);
        e.fillText(noms[2].textContent, 0, (c.height + m.fontBoundingBoxAscent - m.fontBoundingBoxDescent) / 2);  // même ligne de base que le h3
        const px = e.getImageData(0, 0, c.width, c.height).data, pas = Math.max(3, corps / 40);
        const ox = h.left - r.left, oy = h.top - r.top;
        grains = [];
        for (let y = 0; y < c.height; y += pas) for (let x = 0; x < c.width; x += pas) {
            const jx = x + (Math.random() - .5) * pas * .9, jy = y + (Math.random() - .5) * pas * .9;
            if (jx < 0 || jx >= c.width - 1) continue;
            const k = (Math.round(jy) * c.width + Math.round(jx)) * 4 + 3;
            if (!(px[k] > 120)) continue;
            grains.push({ hx: ox + jx, hy: oy + jy, x: ox + jx + (Math.random() - .5) * W * .5, y: -Math.random() * V * .8 - 20, vx: 0, vy: 0, t: pas * (.46 + Math.random() * .3), c: grains.length % 4, d: (x / c.width) * .35 + Math.random() * .45 });
        }
        plats[2].classList.add("en-grains");
    }

    function matiere(temps, dt, actif, mx, my) {
        const s = dt / 1000, rayon = Math.max(60, V * .13);
        g.setTransform(D, 0, 0, D, 0, 0);
        g.clearRect(0, 0, W, V);

        // Vapeur : naît sur le haut des lettres du tajine
        if (actif === 1) for (reste += s * 34; reste > 1; reste--) {
            const l = tajine[Math.floor(Math.random() * tajine.length)];
            vapeurs.push({ x: l.hx + l.x + (Math.random() - .5) * l.t * .4, y: l.hy + l.y - l.t * .12, v: 45 + Math.random() * 60, a: 0, vie: 1.8 + Math.random() * 1.6, p: Math.random() * 6, k: l.t * (.22 + Math.random() * .2) });
        }
        voile += ((actif === 1 ? 1 : 0) - voile) * (1 - Math.exp(-dt / 160));
        vapeurs = vapeurs.filter((v) => (v.a += s) < v.vie);
        for (const v of vapeurs) {
            const u = v.a / v.vie, t = v.k * (1 + u * 2.4);
            g.globalAlpha = Math.sin(u * Math.PI) * .5 * voile;
            g.drawImage(bouffee, v.x + Math.sin(v.p + v.a * 2.2) * 16 * (1 + u) - t / 2, v.y - v.v * v.a - t / 2, t, t);
        }
        g.globalAlpha = 1;

        // Grains : ils pleuvent à leur place, fuient le curseur, puis retombent quand on passe au thé
        if (actif === 2) { if (!matiere.debut) matiere.debut = temps; } else matiere.debut = 0;
        const age = matiere.debut ? (temps - matiere.debut) / 1000 : -1;
        for (let c = 0; c < 4; c++) {
            g.fillStyle = SEMOULE[c]; g.beginPath();
            for (const n of grains) {
                if (n.c !== c) continue;
                if (age > n.d) {
                    const dx = n.x - mx, dy = n.y - my, d = Math.hypot(dx, dy) || 1;
                    if (d < rayon) { const f = (1 - d / rayon) * 5200 * s; n.vx += dx / d * f; n.vy += dy / d * f; }
                    n.vx += ((n.hx - n.x) * 95 - n.vx * 15) * s; n.vy += ((n.hy - n.y) * 95 - n.vy * 15) * s;
                } else if (age < 0 && n.y > -1 && n.y < V + 30) { n.vy += 2600 * s; n.vx *= .99; }   // tout retombe
                else if (age < 0) { n.x = n.hx + (Math.random() - .5) * W * .5; n.y = -20 - Math.random() * V * .8; n.vx = n.vy = 0; continue; }
                else continue;
                n.x += n.vx * s; n.y += n.vy * s;
                if (n.y < -10 || n.y > V + 10) continue;
                g.moveTo(n.x + n.t, n.y); g.arc(n.x, n.y, n.t, 0, 6.2832);
            }
            g.fill();
        }
    }
    document.fonts.ready.then(() => Promise.all(["700 40px \"Black Burger\"", "40px Counterscraps"].map((f) => document.fonts.load(f).catch(() => 0)))).then(() => {
        new ResizeObserver(() => { const r = table.getBoundingClientRect(); if (Math.abs(r.width - W) > 1 || Math.abs(r.height - V) > 1) preparer(); }).observe(table);
    });

    function servir(temps = performance.now()) {
        tour = 0;
        if (!repasVisible) { avant = 0; return; }
        const dt = avant ? borne(temps - avant, 1, 33) : 16; avant = temps;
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
        const bas = V * .9, elan = defileRepas();
        // Salade : on la remue en défilant. Hors scène, les lettres tombent ou attendent au-dessus.
        animer(salade, dt, souris.mx, souris.my, actif === 0 ? elan * 11 : 0, (l) => ({ x: 0, y: q > .5 ? bas : 0, r: q > .5 ? (l.h - .5) * 200 : (l.h - .5) * 9 }));
        // Tajine : l'air chaud fait trembler les lettres
        animer(tajine, dt, souris.mx, souris.my, actif === 1 ? elan * 2 : 0, (l, i) => actif === 1
            ? { x: Math.sin(temps / 420 + i) * 1.5, y: Math.sin(temps / 310 + i * 1.3) * 3.5, r: Math.sin(temps / 500 + i * .9) * 1.8 }
            : { x: 0, y: q < 1 ? -bas : bas, r: (l.h - .5) * 120 });
        // Ingrédients : lancés dans la scène avec leur plat, ils flottent et fuient le curseur
        ingredients.forEach((liste, n) => animer(liste, dt, souris.mx, souris.my, actif === n ? elan * 5 : 0, (l, i) => actif === n
            ? { x: 0, y: Math.sin(temps / 620 + i * 1.7) * l.t * .07, r: Math.sin(temps / 900 + i * 2.1) * 9 }
            : { x: 0, y: q < n ? -V : V, r: (l.h - .5) * 300 }));
        // Atay : le niveau monte avec le défilement
        niveau += (doux((q - 2.45) / .5) - niveau) * (1 - Math.exp(-dt / 260));
        const surface = [];
        for (let x = -2; x <= 102; x += 4) surface.push(`${x}% ${(92 - niveau * 78 + Math.sin(x * .16 + temps / 260) * 2.6 + Math.sin(x * .07 - temps / 410) * 2).toFixed(2)}%`);
        verse.style.clipPath = `polygon(${surface.join(",")},102% 110%,-2% 110%)`;
        if (W) matiere(temps, dt, actif, souris.mx, souris.my);

        souris.x += (souris.cx - souris.x) * .09; souris.y += (souris.cy - souris.y) * .09;
        table.style.setProperty("--px", `${souris.x.toFixed(1)}px`);
        table.style.setProperty("--py", `${souris.y.toFixed(1)}px`);
        trait.style.setProperty("--rt", `${(-q * 60).toFixed(2)}deg`);
        tour = requestAnimationFrame(servir);
    }
    table.addEventListener("pointermove", (e) => {
        const r = table.getBoundingClientRect();
        souris.mx = e.clientX - r.left; souris.my = e.clientY - r.top;
        if (e.pointerType !== "mouse") return;
        souris.cx = (e.clientX / innerWidth - .5) * -46; souris.cy = (e.clientY / innerHeight - .5) * -36;
    });
    const quitter = () => { souris.mx = souris.my = -1e4; };
    ["pointerleave", "pointercancel", "pointerup"].forEach((n) => table.addEventListener(n, (e) => { if (n === "pointerleave" || e.pointerType !== "mouse") quitter(); }));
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
