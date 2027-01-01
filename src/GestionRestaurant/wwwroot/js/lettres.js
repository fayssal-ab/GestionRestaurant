// Lettres animées, partagées par l'accueil visiteur (visiteur.js) et l'accueil client (client.js)
window.Lettres = (function () {
    "use strict";
    const borne = (v, a = 0, b = 1) => Math.min(b, Math.max(a, v));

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

    return { borne, decouper, situer, animer, suiviDefilement };
})();
