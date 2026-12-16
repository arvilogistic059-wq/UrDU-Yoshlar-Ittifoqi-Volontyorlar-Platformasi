const API_BASE = "";

const state = {
  token: localStorage.getItem("urdu_user_token") || "",
  user: null,
  bootstrap: null,
  events: [],
  marketItems: [],
  rating: [],
  myApplications: [],
  myCertificates: [],
  myMessages: [],
  myOrders: [],
  filters: { q: "", category: "Barchasi", format: "Barchasi", status: "Barchasi" },
  marketFilter: { q: "", category: "Barchasi" },
  ratingFilter: { faculty: "Barcha fakultetlar", q: "" },
  profileTab: "applications",
  route: "home"
};

function uiIcon(name, size = 16, color = "currentColor") {
  const s = size;
  const map = {
    coin: `<svg width="${s}" height="${s}" viewBox="0 0 24 24" fill="none"><circle cx="12" cy="12" r="9.5" fill="#FEF3C7" stroke="#D97706" stroke-width="2"/><circle cx="12" cy="12" r="6" stroke="#F59E0B" stroke-width="1.5" stroke-dasharray="2 2"/><path d="M9.5 9.2v4.1a2.5 2.5 0 0 0 5 0V9.2" stroke="#B45309" stroke-width="2" stroke-linecap="round"/></svg>`,
    user: `<svg width="${s}" height="${s}" viewBox="0 0 24 24" fill="none" stroke="${color}" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M20 21v-2a4 4 0 0 0-4-4H8a4 4 0 0 0-4 4v2"/><circle cx="12" cy="7" r="4"/></svg>`,
    users: `<svg width="${s}" height="${s}" viewBox="0 0 24 24" fill="none" stroke="${color}" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M16 21v-2a4 4 0 0 0-4-4H6a4 4 0 0 0-4 4v2"/><circle cx="9" cy="7" r="4"/><path d="M22 21v-2a4 4 0 0 0-3-3.87"/><path d="M16 3.13a4 4 0 0 1 0 7.75"/></svg>`,
    calendar: `<svg width="${s}" height="${s}" viewBox="0 0 24 24" fill="none" stroke="${color}" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><rect x="3" y="4" width="18" height="18" rx="3"/><path d="M16 2v4M8 2v4M3 10h18"/></svg>`,
    clock: `<svg width="${s}" height="${s}" viewBox="0 0 24 24" fill="none" stroke="${color}" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><circle cx="12" cy="12" r="9"/><path d="M12 7v5l3 2"/></svg>`,
    award: `<svg width="${s}" height="${s}" viewBox="0 0 24 24" fill="none" stroke="${color}" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><circle cx="12" cy="8" r="6"/><path d="M15.477 12.89 17 22l-5-3-5 3 1.523-9.11"/></svg>`,
    pin: `<svg width="${s}" height="${s}" viewBox="0 0 24 24" fill="none" stroke="${color}" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M20 10c0 6-8 12-8 12s-8-6-8-12a8 8 0 0 1 16 0Z"/><circle cx="12" cy="10" r="3"/></svg>`,
    building: `<svg width="${s}" height="${s}" viewBox="0 0 24 24" fill="none" stroke="${color}" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M3 21h18M5 21V7l7-4 7 4v14M9 21v-4h6v4M9 10h.01M15 10h.01M9 14h.01M15 14h.01"/></svg>`,
    gradcap: `<svg width="${s}" height="${s}" viewBox="0 0 24 24" fill="none" stroke="${color}" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M22 10v6M2 10l10-5 10 5-10 5z"/><path d="M6 12v5c3 3 9 3 12 0v-5"/></svg>`,
    leaf: `<svg width="${s}" height="${s}" viewBox="0 0 24 24" fill="none" stroke="#00A859" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M11 20A7 7 0 0 1 9.8 6.1C15.5 5 17 4.48 19 2c1 2 2 4.18 2 8 0 5.5-4.78 10-10 10Z"/><path d="M2 21c0-3 1.85-5.36 5.08-6C9.5 14.52 12 13 13 12"/></svg>`,
    book: `<svg width="${s}" height="${s}" viewBox="0 0 24 24" fill="none" stroke="#0077E6" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M2 3h6a4 4 0 0 1 4 4v14a3 3 0 0 0-3-3H2z"/><path d="M22 3h-6a4 4 0 0 0-4 4v14a3 3 0 0 1 3-3h7z"/></svg>`,
    heart: `<svg width="${s}" height="${s}" viewBox="0 0 24 24" fill="none" stroke="#00A859" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M19 14c1.49-1.46 3-3.21 3-5.5A5.5 5.5 0 0 0 16.5 3c-1.76 0-3 .5-4.5 2-1.5-1.5-2.74-2-4.5-2A5.5 5.5 0 0 0 2 8.5c0 2.3 1.5 4.05 3 5.5l7 7Z"/></svg>`,
    laptop: `<svg width="${s}" height="${s}" viewBox="0 0 24 24" fill="none" stroke="#0077E6" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><rect x="3" y="4" width="18" height="12" rx="2"/><path d="M2 20h20"/></svg>`,
    sparkles: `<svg width="${s}" height="${s}" viewBox="0 0 24 24" fill="none" stroke="#0077E6" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M12 3l1.9 5.1L19 10l-5.1 1.9L12 17l-1.9-5.1L5 10l5.1-1.9L12 3z"/><path d="M5 3v4M3 5h4M19 17v4M17 19h4"/></svg>`,
    pen: `<svg width="${s}" height="${s}" viewBox="0 0 24 24" fill="none" stroke="${color}" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M12 20h9"/><path d="M16.5 3.5a2.12 2.12 0 1 1 3 3L7 19l-4 1 1-4Z"/></svg>`,
    printer: `<svg width="${s}" height="${s}" viewBox="0 0 24 24" fill="none" stroke="${color}" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M6 9V2h12v7"/><path d="M6 18H4a2 2 0 0 1-2-2v-5a2 2 0 0 1 2-2h16a2 2 0 0 1 2 2v5a2 2 0 0 1-2 2h-2"/><rect x="6" y="14" width="12" height="8"/></svg>`,
    gift: `<svg width="${s}" height="${s}" viewBox="0 0 24 24" fill="none" stroke="#0077E6" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><rect x="3" y="8" width="18" height="4" rx="1"/><path d="M12 8v13"/><path d="M19 12v7a2 2 0 0 1-2 2H7a2 2 0 0 1-2-2v-7"/><path d="M7.5 8a2.5 2.5 0 0 1 0-5A4.8 8 0 0 1 12 8a4.8 8 0 0 1 4.5-5 2.5 2.5 0 0 1 0 5"/></svg>`,
    shirt: `<svg width="${s}" height="${s}" viewBox="0 0 24 24" fill="none" stroke="#0077E6" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M20.38 3.46 16 2a4 4 0 0 1-8 0L3.62 3.46a2 2 0 0 0-1.34 2.23l.58 3.47a1 1 0 0 0 .99.84H6v10c0 1.1.9 2 2 2h8a2 2 0 0 0 2-2V10h2.15a1 1 0 0 0 .99-.84l.58-3.47a2 2 0 0 0-1.34-2.23z"/></svg>`,
    cup: `<svg width="${s}" height="${s}" viewBox="0 0 24 24" fill="none" stroke="#00A859" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M17 8h1a4 4 0 1 1 0 8h-1"/><path d="M3 8h14v9a4 4 0 0 1-4 4H7a4 4 0 0 1-4-4Z"/><line x1="6" y1="2" x2="6" y2="4"/><line x1="10" y1="2" x2="10" y2="4"/><line x1="14" y1="2" x2="14" y2="4"/></svg>`,
    battery: `<svg width="${s}" height="${s}" viewBox="0 0 24 24" fill="none" stroke="#00A859" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><rect x="2" y="7" width="16" height="10" rx="2"/><path d="M22 11v2"/><path d="M10 10l-2 2h4l-2 2"/></svg>`,
    ticket: `<svg width="${s}" height="${s}" viewBox="0 0 24 24" fill="none" stroke="#0077E6" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M2 9a3 3 0 0 1 0 6v2a2 2 0 0 0 2 2h16a2 2 0 0 0 2-2v-2a3 3 0 0 1 0-6V7a2 2 0 0 0-2-2H4a2 2 0 0 0-2 2Z"/><path d="M13 5v2M13 17v2M13 11v2"/></svg>`,
    phone: `<svg width="${s}" height="${s}" viewBox="0 0 24 24" fill="none" stroke="${color}" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M22 16.92v3a2 2 0 0 1-2.18 2 19.79 19.79 0 0 1-8.63-3.07 19.5 19.5 0 0 1-6-6 19.79 19.79 0 0 1-3.07-8.67A2 2 0 0 1 4.11 2h3a2 2 0 0 1 2 1.72c.127.96.361 1.903.7 2.81a2 2 0 0 1-.45 2.11L8.09 9.91a16 16 0 0 0 6 6l1.27-1.27a2 2 0 0 1 2.11-.45c.907.339 1.85.573 2.81.7A2 2 0 0 1 22 16.92z"/></svg>`,
    mail: `<svg width="${s}" height="${s}" viewBox="0 0 24 24" fill="none" stroke="${color}" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><rect x="2" y="4" width="20" height="16" rx="2"/><path d="m22 7-8.97 5.7a1.94 1.94 0 0 1-2.06 0L2 7"/></svg>`,
    message: `<svg width="${s}" height="${s}" viewBox="0 0 24 24" fill="none" stroke="${color}" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M21 15a2 2 0 0 1-2 2H7l-4 4V5a2 2 0 0 1 2-2h14a2 2 0 0 1 2 2z"/></svg>`,
    shop: `<svg width="${s}" height="${s}" viewBox="0 0 24 24" fill="none" stroke="${color}" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M6 2 3 6v14a2 2 0 0 0 2 2h14a2 2 0 0 0 2-2V6l-3-4Z"/><path d="M3 6h18"/><path d="M16 10a4 4 0 0 1-8 0"/></svg>`,
    check: `<svg width="${s}" height="${s}" viewBox="0 0 24 24" fill="none" stroke="${color}" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round"><path d="M20 6 9 17l-5-5"/></svg>`,
    x: `<svg width="${s}" height="${s}" viewBox="0 0 24 24" fill="none" stroke="${color}" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round"><path d="M18 6 6 18M6 6l12 12"/></svg>`,
    loader: `<svg width="${s}" height="${s}" viewBox="0 0 24 24" fill="none" stroke="${color}" stroke-width="2.2" stroke-linecap="round"><path d="M12 2v4M12 18v4M4.93 4.93l2.83 2.83M16.24 16.24l2.83 2.83M2 12h4M18 12h4M4.93 19.07l2.83-2.83M16.24 7.76l2.83-2.83"/></svg>`,
    medal1: `<svg width="${s}" height="${s}" viewBox="0 0 24 24" fill="none"><circle cx="12" cy="14" r="7" fill="#FEF3C7" stroke="#D97706" stroke-width="2"/><path d="M8 2h8l-2 5h-4L8 2z" fill="#F59E0B"/><path d="M12 11v6M10.5 12.5 12 11" stroke="#B45309" stroke-width="2" stroke-linecap="round"/></svg>`,
    medal2: `<svg width="${s}" height="${s}" viewBox="0 0 24 24" fill="none"><circle cx="12" cy="14" r="7" fill="#F1F5F9" stroke="#64748B" stroke-width="2"/><path d="M8 2h8l-2 5h-4L8 2z" fill="#94A3B8"/><text x="12" y="17" text-anchor="middle" font-size="8" font-weight="800" fill="#334155">2</text></svg>`,
    medal3: `<svg width="${s}" height="${s}" viewBox="0 0 24 24" fill="none"><circle cx="12" cy="14" r="7" fill="#FFEDD5" stroke="#C2410C" stroke-width="2"/><path d="M8 2h8l-2 5h-4L8 2z" fill="#EA580C"/><text x="12" y="17" text-anchor="middle" font-size="8" font-weight="800" fill="#9A3412">3</text></svg>`,
    arrowRight: `<svg width="${s}" height="${s}" viewBox="0 0 24 24" fill="none" stroke="${color}" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><path d="M5 12h14M13 5l7 7-7 7"/></svg>`,
    login: `<svg width="${s}" height="${s}" viewBox="0 0 24 24" fill="none" stroke="${color}" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><path d="M15 3h4a2 2 0 0 1 2 2v14a2 2 0 0 1-2 2h-4"/><polyline points="10 17 15 12 10 7"/><line x1="15" y1="12" x2="3" y2="12"/></svg>`,
    logout: `<svg width="${s}" height="${s}" viewBox="0 0 24 24" fill="none" stroke="${color}" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><path d="M9 21H5a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2h4"/><polyline points="16 17 21 12 16 7"/><line x1="21" y1="12" x2="9" y2="12"/></svg>`,
    download: `<svg width="${s}" height="${s}" viewBox="0 0 24 24" fill="none" stroke="${color}" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><path d="M21 15v4a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2v-4"/><polyline points="7 10 12 15 17 10"/><line x1="12" y1="15" x2="12" y2="3"/></svg>`,
    userPlus: `<svg width="${s}" height="${s}" viewBox="0 0 24 24" fill="none" stroke="${color}" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><path d="M16 21v-2a4 4 0 0 0-4-4H5a4 4 0 0 0-4 4v2"/><circle cx="8.5" cy="7" r="4"/><line x1="20" y1="8" x2="20" y2="14"/><line x1="23" y1="11" x2="17" y2="11"/></svg>`
  };
  return `<span class="ui-ico">${map[name] || map.gift}</span>`;
}

function marketIconName(m) {
  const c = (m && m.category) || "";
  if (c === "Kiyim-kechak") return "shirt";
  if (c === "Aksessuarlar") return "cup";
  if (c === "Kanselyariya") return "book";
  if (c === "Texnika") return "battery";
  if (c === "Imtiyozlar") return "ticket";
  return "gift";
}

function esc(str) {
  return String(str ?? "")
    .replace(/&/g, "&amp;")
    .replace(/</g, "&lt;")
    .replace(/>/g, "&gt;")
    .replace(/"/g, "&quot;");
}

function toast(msg, isError = false) {
  const el = document.createElement("div");
  el.className = "toast" + (isError ? " error" : "");
  el.textContent = msg;
  document.getElementById("toastContainer").appendChild(el);
  setTimeout(() => el.remove(), 3600);
}

async function api(path, opts = {}) {
  const headers = { "Content-Type": "application/json", ...(opts.headers || {}) };
  if (state.token) headers["Authorization"] = "Bearer " + state.token;
  const res = await fetch(API_BASE + path, { ...opts, headers });
  const data = await res.json().catch(() => ({}));
  if (!res.ok) throw new Error(data.error || "Xatolik yuz berdi");
  return data;
}

function openModal(html, wide = false) {
  const card = document.getElementById("modalCard");
  if (card) card.classList.toggle("modal-wide", !!wide);
  document.getElementById("modalBody").innerHTML = html;
  document.getElementById("modalBackdrop").classList.remove("hidden");
  document.body.classList.add("has-modal");
}
function closeModal() {
  document.getElementById("modalBackdrop").classList.add("hidden");
  document.body.classList.remove("has-modal");
}

function initials(name) {
  return String(name || "U")
    .split(" ")
    .filter(Boolean)
    .slice(0, 2)
    .map(p => p[0].toUpperCase())
    .join("");
}

function statusBadge(status) {
  const map = {
    open: ["Qabul ochiq", "badge-green"],
    completed: ["Yakunlangan", "badge-blue"],
    closed: ["Yopilgan", "badge-gray"],
    pending: ["Kutilmoqda", "badge-gold"],
    approved: ["Tasdiqlangan", "badge-green"],
    delivered: ["Topshirildi", "badge-blue"],
    rejected: ["Rad etilgan", "badge-red"],
    replied: ["Javob berildi", "badge-green"],
    new: ["Yuborildi", "badge-blue"]
  };
  const [label, cls] = map[status] || [status, "badge-gray"];
  return `<span class="badge ${cls}">${esc(label)}</span>`;
}

function makeQrSvg(seedText) {
  // Deterministic crisp SVG QR-style matrix for digital verification badge
  let hash = 2166136261;
  for (let i = 0; i < seedText.length; i++) {
    hash ^= seedText.charCodeAt(i);
    hash = Math.imul(hash, 16777619);
  }
  const size = 21;
  let cells = "";
  const isFinder = (r, c) =>
    (r < 7 && c < 7) || (r < 7 && c >= size - 7) || (r >= size - 7 && c < 7);
  for (let r = 0; r < size; r++) {
    for (let c = 0; c < size; c++) {
      let on = false;
      if (isFinder(r, c)) {
        const lr = r >= size - 7 ? r - (size - 7) : r;
        const lc = c >= size - 7 ? c - (size - 7) : c;
        on = lr === 0 || lr === 6 || lc === 0 || lc === 6 || (lr >= 2 && lr <= 4 && lc >= 2 && lc <= 4);
      } else {
        hash = Math.imul(hash ^ (r * 31 + c), 16777619);
        on = (hash >>> 0) % 2 === 0;
      }
      if (on) cells += `<rect x="${c * 4}" y="${r * 4}" width="4" height="4" fill="#071324"/>`;
    }
  }
  return `<svg width="84" height="84" viewBox="0 0 ${size * 4} ${size * 4}" style="background:#fff;padding:4px;border:1px solid #cbd5e1;border-radius:8px;">${cells}</svg>`;
}

async function loadBootstrap() {
  state.bootstrap = await api("/api/public/bootstrap");
  state.events = state.bootstrap.events || [];
  state.marketItems = state.bootstrap.marketItems || [];
  if (state.bootstrap.settings) {
    const s = state.bootstrap.settings;
    document.getElementById("footerContacts").innerHTML = `
      <li>${esc(s.address || "")}</li>
      <li>${esc(s.contactPhone || "")}</li>
      <li>${esc(s.contactEmail || "")}</li>
      <li><a href="${esc(s.telegramUrl || "#")}" target="_blank" style="color:#7dd3fc;">Telegram kanalimiz ↗</a></li>
    `;
  }
}

async function restoreUser() {
  if (!state.token) { state.user = null; return; }
  try {
    state.user = await api("/api/me");
  } catch {
    state.token = "";
    localStorage.removeItem("urdu_user_token");
    state.user = null;
  }
}

function renderNavbar() {
  const navActions = document.getElementById("navActions");
  if (state.user) {
    navActions.innerHTML = `
      <span class="coin-pill" style="cursor:pointer;" onclick="navigate('market')" title="UrDU Coin Marketiga o'tish">${uiIcon("coin", 16)} ${state.user.coins || 0} Coin</span>
      <button class="btn btn-outline-light btn-sm" onclick="navigate('profile')">
        ${uiIcon("user", 15)} ${esc(state.user.fullName.split(" ")[0])}
      </button>
      <button class="btn btn-danger btn-sm" onclick="logout()">${uiIcon("logout", 15)} Chiqish</button>
    `;
  } else {
    navActions.innerHTML = `
      <button class="btn btn-outline-light btn-sm" onclick="showAuthModal('login')">${uiIcon("login", 15)} Kirish</button>
      <button class="btn btn-primary btn-sm" onclick="showAuthModal('register')">${uiIcon("userPlus", 15)} Ro'yxatdan o'tish</button>
    `;
  }

  document.querySelectorAll(".nav-link").forEach(el => {
    el.classList.toggle("active", el.dataset.route === state.route);
  });
}

function renderEventCard(ev) {
  const pct = ev.capacity ? Math.min(100, Math.round(((ev.registeredCount || 0) / ev.capacity) * 100)) : 0;
  const benefits = (ev.benefits || []).map(b => `<span class="benefit-chip">${uiIcon("check", 12, "#00A859")} ${esc(b)}</span>`).join("");
  return `
    <article class="event-card">
      <div>
        <div class="card-top-tags">
          <span class="badge badge-blue">${esc(ev.category)}</span>
          <div style="display:flex;gap:6px;">
            <span class="badge badge-gray">${esc(ev.format)}</span>
            ${statusBadge(ev.status)}
          </div>
        </div>
        <h3 class="event-title">${esc(ev.title)}</h3>
        <div class="event-meta">
          <div class="meta-row">${uiIcon("calendar", 15, "#0077E6")} <span><strong>${esc(ev.date)}</strong> • ${esc(ev.time)}</span></div>
          <div class="meta-row">${uiIcon("pin", 15, "#00A859")} <span>${esc(ev.location)}</span></div>
          <div class="meta-row">${uiIcon("building", 15, "#5b6b80")} <span>${esc(ev.faculty)}</span></div>
        </div>
        <div class="progress-wrap">
          <div class="progress-label">
            <span>Qatnashchilar</span>
            <span>${ev.registeredCount || 0} / ${ev.capacity} o'rin</span>
          </div>
          <div class="progress-bar"><div class="progress-fill" style="width:${pct}%"></div></div>
        </div>
        <div class="benefits-row">${benefits}</div>
      </div>
      <div class="card-footer">
        <div class="reward-info" style="display:flex;align-items:center;gap:8px;">
          <span style="display:inline-flex;align-items:center;gap:4px;">${uiIcon("clock", 15, "#008647")} +${ev.hours} soat</span>
          <span style="display:inline-flex;align-items:center;gap:4px;">${uiIcon("coin", 15)} +${ev.coins} Coin</span>
        </div>
        <button class="btn btn-blue btn-sm" onclick="openEventDetail('${esc(ev.id)}')">Batafsil ${uiIcon("arrowRight", 14)}</button>
      </div>
    </article>
  `;
}

function renderHome() {
  const b = state.bootstrap;
  const s = b.settings || {};
  const stats = b.stats || {};
  const openEvents = (b.events || []).slice(0, 6);
  const topVols = b.topVolunteers || [];
  const news = (b.news || []).slice(0, 3);

  const categories = [
    { name: "Ekologiya", icon: "leaf", sub: "Yashil UrDU loyihalari" },
    { name: "Ta'lim", icon: "book", sub: "Mentorlik va klublar" },
    { name: "Xayriya", icon: "heart", sub: "Ijtimoiy ko'mak" },
    { name: "IT va Media", icon: "laptop", sub: "Raqamli volontyorlik" },
    { name: "Madaniyat", icon: "sparkles", sub: "Zakovat va festivallar" }
  ];

  return `
    <section class="hero">
      <div class="container hero-grid">
        <div>
          <div class="hero-badge">${uiIcon("gradcap", 16, "#6ee7b7")} Urganch davlat universiteti • Yoshlar Ittifoqi</div>
          <h1>${esc(s.heroTitle)}</h1>
          <p>${esc(s.heroSubtitle)}</p>
          <div class="hero-cta">
            <button class="btn btn-primary" onclick="navigate('events')">${uiIcon("calendar", 16)} Tadbirlarni ko'rish</button>
            ${state.user
              ? `<button class="btn btn-outline-light" onclick="navigate('profile')">${uiIcon("user", 16)} Mening kabinetim</button>`
              : `<button class="btn btn-outline-light" onclick="showAuthModal('register')">${uiIcon("userPlus", 16)} Volontyor bo'lish</button>`}
          </div>
        </div>
        <div class="hero-card">
          <div class="hero-card-logo">
            <img src="assets/urdu-logo.jpg" alt="UrDU Yoshlar Ittifoqi" />
          </div>
          <div class="hero-mini-list">
            <div class="hero-mini-item">
              <span>Ochiq tadbirlar</span>
              <strong>${stats.openEventsCount || 0} ta loyiha</strong>
            </div>
            <div class="hero-mini-item">
              <span>UrDU fakultetlari</span>
              <strong>${stats.facultiesCount || 10} ta fakultet</strong>
            </div>
            <div class="hero-mini-item">
              <span>Raqamli sertifikat</span>
              <strong>QR-kod bilan</strong>
            </div>
          </div>
        </div>
      </div>
    </section>

    <section class="stats-strip">
      <div class="container stats-grid">
        <div class="stat-box">
          <div class="stat-icon green">${uiIcon("users", 24, "#008647")}</div>
          <div><div class="stat-val">${stats.volunteersCount || 0}</div><div class="stat-lbl">Faol volontyor talabalar</div></div>
        </div>
        <div class="stat-box">
          <div class="stat-icon blue">${uiIcon("calendar", 24, "#005bb5")}</div>
          <div><div class="stat-val">${stats.eventsCount || 0}</div><div class="stat-lbl">Jami tadbir va loyihalar</div></div>
        </div>
        <div class="stat-box">
          <div class="stat-icon gold">${uiIcon("clock", 24, "#b45309")}</div>
          <div><div class="stat-val">${stats.totalHours || 0}</div><div class="stat-lbl">To'plangan ezgu soatlar</div></div>
        </div>
        <div class="stat-box">
          <div class="stat-icon navy">${uiIcon("award", 24, "#071324")}</div>
          <div><div class="stat-val">${stats.certificatesCount || 0}</div><div class="stat-lbl">Berilgan sertifikatlar</div></div>
        </div>
      </div>
    </section>

    <section class="section">
      <div class="container">
        <div class="section-head">
          <div>
            <h2>Volontyorlik yo'nalishlari</h2>
            <p>O'zingizga yaqin yo'nalishni tanlang va UrDU jamoasiga qo'shiling</p>
          </div>
        </div>
        <div class="cat-grid">
          ${categories.map(c => `
            <div class="cat-card" onclick="filterByCategory('${esc(c.name)}')">
              <div class="cat-emoji">${uiIcon(c.icon, 22)}</div>
              <div>
                <div class="cat-name">${esc(c.name)}</div>
                <div class="cat-sub">${esc(c.sub)}</div>
              </div>
            </div>
          `).join("")}
        </div>
      </div>
    </section>

    <section class="section section-alt">
      <div class="container">
        <div class="section-head">
          <div>
            <h2>Dolzarb tadbirlar va loyihalar</h2>
            <p>Arizangizni topshiring, qatnashing, ezgu soat va UrDU Coinlarga ega bo'ling</p>
          </div>
          <button class="btn btn-outline" onclick="navigate('events')">Barcha tadbirlar ${uiIcon("arrowRight", 15)}</button>
        </div>
        <div class="cards-grid">
          ${openEvents.map(renderEventCard).join("")}
        </div>
      </div>
    </section>

    <section class="section">
      <div class="container">
        <div class="section-head">
          <div>
            <h2>UrDU Top Volontyorlar reytingi</h2>
            <p>Eng faol va tashabbuskor universitet talabalari</p>
          </div>
          <button class="btn btn-outline" onclick="navigate('rating')">To'liq reyting ${uiIcon("arrowRight", 15)}</button>
        </div>
        ${topVols.length ? `
          <div class="podium-grid">
            ${topVols.slice(0, 3).map((v, i) => `
              <div class="podium-card ${i === 0 ? "top-1" : ""}">
                <div class="badge ${i === 0 ? "badge-gold" : "badge-blue"}" style="margin-bottom:10px;">
                  ${i === 0 ? `${uiIcon("medal1", 16)} 1-o'rin` : i === 1 ? `${uiIcon("medal2", 16)} 2-o'rin` : `${uiIcon("medal3", 16)} 3-o'rin`}
                </div>
                <br/>
                <div class="avatar-circle">${v.avatarUrl ? `<img src="${esc(v.avatarUrl)}"/>` : initials(v.fullName)}</div>
                <h3>${esc(v.fullName)}</h3>
                <p style="font-size:0.84rem;color:var(--muted);margin:4px 0 12px;">${esc(v.faculty)} • ${esc(v.course)}</p>
                <div style="display:flex;justify-content:center;gap:14px;font-weight:700;font-size:0.9rem;">
                  <span style="display:inline-flex;align-items:center;gap:5px;">${uiIcon("clock", 15, "#008647")} ${v.hours} soat</span>
                  <span style="display:inline-flex;align-items:center;gap:5px;">${uiIcon("coin", 15)} ${v.coins} Coin</span>
                </div>
              </div>
            `).join("")}
          </div>
        ` : `
          <div class="panel" style="text-align:center;padding:28px;">
            <p style="color:var(--muted);">Hozircha volontyorlar ro'yxatdan o'tmagan — birinchi bo'lib qo'shiling!</p>
          </div>
        `}
      </div>
    </section>

    <section class="section section-alt">
      <div class="container">
        <div class="section-head">
          <div>
            <h2>UrDU Coin Market</h2>
            <p>To'plagan Coinlaringizni brendli sovg'alar va universitet imtiyozlariga almashtiring</p>
          </div>
          <button class="btn btn-outline" onclick="navigate('market')">Barcha mahsulotlar ${uiIcon("arrowRight", 15)}</button>
        </div>
        <div class="cards-grid">
          ${(state.marketItems || []).slice(0, 3).map(renderMarketCard).join("")}
        </div>
      </div>
    </section>

    <section class="section">
      <div class="container">
        <div class="section-head">
          <div>
            <h2>So'nggi yangiliklar</h2>
            <p>UrDU Yoshlar Ittifoqi faoliyati va volontyorlar yutuqlari</p>
          </div>
          <button class="btn btn-outline" onclick="navigate('news')">Barcha yangiliklar ${uiIcon("arrowRight", 15)}</button>
        </div>
        <div class="cards-grid">
          ${news.map(n => renderNewsCard(n, "O'qish")).join("")}
        </div>
      </div>
    </section>
  `;
}

function renderEventsPage() {
  const f = state.filters;
  const filtered = (state.events || []).filter(ev => {
    const q = f.q.trim().toLowerCase();
    if (q && !ev.title.toLowerCase().includes(q) && !(ev.description || "").toLowerCase().includes(q)) return false;
    if (f.category !== "Barchasi" && ev.category !== f.category) return false;
    if (f.format !== "Barchasi" && ev.format !== f.format) return false;
    if (f.status !== "Barchasi" && ev.status !== f.status) return false;
    return true;
  });

  return `
    <section class="page-banner">
      <div class="container">
        <h1>Tadbirlar va loyihalar katalogi</h1>
        <p>UrDU Yoshlar Ittifoqi tomonidan tashkil etilayotgan barcha volontyorlik tashabbuslari</p>
      </div>
    </section>
    <section class="section">
      <div class="container">
        <div class="filters-bar">
          <input class="input" id="fSearch" placeholder="Tadbir nomi yoki kalit so'z bo'yicha qidirish..." value="${esc(f.q)}" oninput="updateEventFilter('q', this.value)" />
          <select class="select" onchange="updateEventFilter('category', this.value)">
            ${["Barchasi", "Ekologiya", "Ta'lim", "Xayriya", "IT va Media", "Madaniyat"].map(c => `<option ${f.category === c ? "selected" : ""}>${c}</option>`).join("")}
          </select>
          <select class="select" onchange="updateEventFilter('format', this.value)">
            ${["Barchasi", "Oflayn", "Onlayn"].map(c => `<option ${f.format === c ? "selected" : ""}>${c}</option>`).join("")}
          </select>
          <select class="select" onchange="updateEventFilter('status', this.value)">
            <option value="Barchasi" ${f.status === "Barchasi" ? "selected" : ""}>Barcha holatlar</option>
            <option value="open" ${f.status === "open" ? "selected" : ""}>Qabul ochiq</option>
            <option value="completed" ${f.status === "completed" ? "selected" : ""}>Yakunlangan</option>
          </select>
          <button class="btn btn-outline" onclick="resetEventFilters()">Tozalash</button>
        </div>

        ${filtered.length
          ? `<div class="cards-grid" id="eventsGrid">${filtered.map(renderEventCard).join("")}</div>`
          : `<div class="panel" id="eventsGrid" style="text-align:center;padding:40px;"><h3>Mos tadbir topilmadi</h3><p style="color:var(--muted);">Filtrlarni o'zgartirib ko'ring.</p></div>`
        }
      </div>
    </section>
  `;
}

function renderRatingPage() {
  const faculties = ["Barcha fakultetlar", ...(state.bootstrap.settings.faculties || [])];
  const rf = state.ratingFilter;
  const rows = (state.rating || []).filter(u => {
    if (rf.faculty !== "Barcha fakultetlar" && u.faculty !== rf.faculty) return false;
    if (rf.q && !u.fullName.toLowerCase().includes(rf.q.toLowerCase())) return false;
    return true;
  });

  return `
    <section class="page-banner">
      <div class="container">
        <h1>UrDU Volontyorlar Reytingi</h1>
        <p>Fakultetlar kesimida to'plangan ezgu soatlar va UrDU Coinlar bo'yicha yetakchilar</p>
      </div>
    </section>
    <section class="section">
      <div class="container">
        <div class="filters-bar" style="grid-template-columns: 1.5fr 1.5fr auto;">
          <input class="input" id="rSearch" placeholder="Talaba F.I.Sh. bo'yicha qidirish..." value="${esc(rf.q)}" oninput="updateRatingSearch(this.value)" />
          <select class="select" onchange="state.ratingFilter.faculty=this.value;renderRoute();">
            ${faculties.map(f => `<option ${rf.faculty === f ? "selected" : ""}>${esc(f)}</option>`).join("")}
          </select>
          <button class="btn btn-outline" onclick="state.ratingFilter={faculty:'Barcha fakultetlar',q:''};renderRoute();">Barchasi</button>
        </div>
        <div class="table-card">
          <table>
            <thead>
              <tr>
                <th>O'rin</th>
                <th>Talaba</th>
                <th>Fakultet & Kurs</th>
                <th>Daraja</th>
                <th>Tadbirlar</th>
                <th>Ezgu soat</th>
                <th>Coin</th>
              </tr>
            </thead>
            <tbody id="ratingTbody">
              ${rows.map((u, i) => `
                <tr>
                  <td><strong>#${i + 1}</strong></td>
                  <td>
                    <div style="display:flex;align-items:center;gap:10px;">
                      <div class="avatar-sm">${u.avatarUrl ? `<img src="${esc(u.avatarUrl)}" alt=""/>` : initials(u.fullName)}</div>
                      <div><strong>${esc(u.fullName)}</strong><br/><span style="font-size:0.78rem;color:var(--muted);">${esc(u.studentId)}</span></div>
                    </div>
                  </td>
                  <td>${esc(u.faculty)}<br/><span style="font-size:0.78rem;color:var(--muted);">${esc(u.course)}</span></td>
                  <td><span class="badge badge-blue">${esc(u.rank || "Volontyor")}</span></td>
                  <td>${u.eventsCount || 0} ta</td>
                  <td><strong>${u.hours || 0} soat</strong></td>
                  <td><span class="badge badge-gold">${uiIcon("coin", 14)} ${u.coins || 0}</span></td>
                </tr>
              `).join("")}
            </tbody>
          </table>
        </div>
      </div>
    </section>
  `;
}

function renderNewsCard(n, btnText = "Batafsil o'qish") {
  const imgs = Array.isArray(n.images) ? n.images : [];
  return `
    <article class="event-card">
      <div>
        ${imgs.length ? `
          <div class="news-cover" onclick="openNewsModal('${esc(n.id)}')" style="cursor:pointer;">
            <img src="${esc(imgs[0])}" alt="${esc(n.title)}"/>
            ${imgs.length > 1 ? `<span class="news-cover-count">${imgs.length} ta rasm</span>` : ""}
          </div>
        ` : ""}
        <div class="card-top-tags">
          <span class="badge badge-green">${esc(n.category)}</span>
          <span style="font-size:0.8rem;color:var(--muted);">${esc((n.createdAt || "").slice(0, 10))}</span>
        </div>
        <h3 class="event-title">${esc(n.title)}</h3>
        <p style="font-size:0.9rem;color:var(--muted);margin-bottom:14px;">${esc(n.summary)}</p>
      </div>
      <div class="card-footer">
        <span style="font-size:0.82rem;color:var(--muted);display:inline-flex;align-items:center;gap:5px;">${uiIcon("pen", 14)} ${esc(n.author)}</span>
        <button class="btn btn-blue btn-sm" onclick="openNewsModal('${esc(n.id)}')">${esc(btnText)} ${uiIcon("arrowRight", 14)}</button>
      </div>
    </article>
  `;
}

function renderNewsPage() {
  const list = state.bootstrap.news || [];
  return `
    <section class="page-banner">
      <div class="container">
        <h1>Yangiliklar va E'lonlar</h1>
        <p>UrDU Yoshlar Ittifoqi volontyorlik harakatining muhim voqealari</p>
      </div>
    </section>
    <section class="section">
      <div class="container">
        <div class="cards-grid">
          ${list.map(n => renderNewsCard(n, "Batafsil o'qish")).join("")}
        </div>
      </div>
    </section>
  `;
}

function renderResourcesPage() {
  const res = state.bootstrap.resources || [];
  return `
    <section class="page-banner">
      <div class="container">
        <h1>Foydali qo'llanmalar va Nizomlar</h1>
        <p>Volontyorlik faoliyatini boshlash va sertifikat olish bo'yicha yo'riqnomalar</p>
      </div>
    </section>
    <section class="section">
      <div class="container">
        <div class="cards-grid">
          ${res.map(r => `
            <article class="panel">
              <div class="card-top-tags">
                <span class="badge badge-blue">${esc(r.category)}</span>
                <span style="font-size:0.8rem;color:var(--muted);display:inline-flex;align-items:center;gap:5px;">${uiIcon("clock", 14, "#0077E6")} ${esc(r.readTime)}</span>
              </div>
              <h3 class="event-title">${esc(r.title)}</h3>
              <p style="white-space:pre-line;font-size:0.92rem;color:var(--muted);">${esc(r.content)}</p>
            </article>
          `).join("")}
        </div>
      </div>
    </section>
  `;
}

function renderVerifyPage() {
  return `
    <section class="page-banner">
      <div class="container">
        <h1>Sertifikatni tekshirish</h1>
        <p>UrDU Yoshlar Ittifoqi tomonidan berilgan raqamli sertifikat haqiqiyligini kod orqali tekshiring</p>
      </div>
    </section>
    <section class="section">
      <div class="container" style="max-width:720px;">
        <div class="panel">
          <form onsubmit="verifyCert(event)" style="display:flex;gap:10px;flex-wrap:wrap;">
            <input class="input" id="verifyCodeInput" placeholder="Masalan: URDU-2026-0001" style="flex:1;min-width:220px;" required />
            <button class="btn btn-primary" type="submit">Tekshirish</button>
          </form>
          <div id="verifyResult" style="margin-top:20px;"></div>
        </div>
      </div>
    </section>
  `;
}

function toNewUzbek(str) {
  return String(str ?? "")
    .replace(/O['‘’ʻ`]/g, "Ö")
    .replace(/o['‘’ʻ`]/g, "ö")
    .replace(/G['‘’ʻ`]/g, "Ğ")
    .replace(/g['‘’ʻ`]/g, "ğ")
    .replace(/SH/g, "Ş")
    .replace(/Sh/g, "Ş")
    .replace(/sh/g, "ş")
    .replace(/CH/g, "Ç")
    .replace(/Ch/g, "Ç")
    .replace(/ch/g, "ç");
}

function renderCertificateDocument(c, showVerifiedBadge = false) {
  const facetsSvg = `
    <svg class="cert-bg-waves" viewBox="0 0 900 600" preserveAspectRatio="none" xmlns="http://www.w3.org/2000/svg">
      <defs>
        <linearGradient id="fgLeft" x1="0%" y1="0%" x2="100%" y2="100%">
          <stop offset="0%" stop-color="#0b3b2b"/>
          <stop offset="100%" stop-color="#042419"/>
        </linearGradient>
        <linearGradient id="fgRight" x1="0%" y1="0%" x2="100%" y2="100%">
          <stop offset="0%" stop-color="#0b3b2b"/>
          <stop offset="60%" stop-color="#063022"/>
          <stop offset="100%" stop-color="#004d80"/>
        </linearGradient>
        <linearGradient id="goldRib" x1="0%" y1="0%" x2="100%" y2="100%">
          <stop offset="0%" stop-color="#b4852c"/>
          <stop offset="45%" stop-color="#f5e2a8"/>
          <stop offset="100%" stop-color="#9e6f1e"/>
        </linearGradient>
      </defs>
      <!-- Subtle diagonal background sheen bands -->
      <polygon points="180,0 320,0 0,320 0,180" fill="#0b3b2b" opacity="0.025"/>
      <polygon points="480,0 600,0 120,600 0,600" fill="#0077e6" opacity="0.02"/>
      <polygon points="900,190 900,320 620,600 490,600" fill="#0b3b2b" opacity="0.025"/>
      <!-- Sleek Left corner-tapered facets (clear distance from QR code) -->
      <polygon points="0,120 48,265 18,600 0,600" fill="url(#fgLeft)"/>
      <polygon points="0,185 34,280 12,600 0,600 0,515 20,285 0,222" fill="url(#goldRib)"/>
      <polygon points="0,0 92,0 0,92" fill="url(#fgRight)"/>
      <polygon points="0,92 92,0 112,0 0,112" fill="url(#goldRib)"/>
      <!-- Sleek Right architectural facets -->
      <polygon points="808,0 900,0 900,165 808,62" fill="url(#fgRight)"/>
      <polygon points="846,0 900,0 900,56" fill="url(#goldRib)"/>
      <polygon points="852,135 900,195 900,465 852,395" fill="url(#fgLeft)"/>
      <polygon points="852,175 900,235 900,264 852,202" fill="url(#goldRib)"/>
    </svg>
  `;
  const rosetteSvg = `
    <svg width="82" height="82" viewBox="0 0 100 100" xmlns="http://www.w3.org/2000/svg">
      <defs>
        <linearGradient id="goldSeal" x1="0%" y1="0%" x2="100%" y2="100%">
          <stop offset="0%" stop-color="#fff0a8"/>
          <stop offset="42%" stop-color="#e3b648"/>
          <stop offset="100%" stop-color="#9e6d11"/>
        </linearGradient>
        <linearGradient id="goldInner" x1="0%" y1="0%" x2="100%" y2="100%">
          <stop offset="0%" stop-color="#d49b28"/>
          <stop offset="55%" stop-color="#b47e18"/>
          <stop offset="100%" stop-color="#7c5309"/>
        </linearGradient>
      </defs>
      <path d="M36 66 L26 96 L38 88 L46 97 L50 70 Z" fill="#c5942d"/>
      <path d="M64 66 L74 96 L62 88 L54 97 L50 70 Z" fill="#9e6d11"/>
      <circle cx="50" cy="44" r="31" fill="url(#goldSeal)" stroke="#fff7d6" stroke-width="2"/>
      <circle cx="50" cy="44" r="25" fill="none" stroke="#fff9e2" stroke-width="1.2" stroke-dasharray="2.5 2.5"/>
      <circle cx="50" cy="44" r="20" fill="url(#goldInner)" stroke="#fff0a8" stroke-width="1"/>
      <text x="50" y="42" text-anchor="middle" font-size="9" font-weight="800" fill="#fffbeb" letter-spacing="1">UrDU</text>
      <text x="50" y="53" text-anchor="middle" font-size="6.8" font-weight="700" fill="#fef3c7">2026</text>
    </svg>
  `;
  const year = esc((c.issuedAt || "2026").slice(0, 4) || "2026");
  const evTitle = esc(toNewUzbek(c.eventTitle).toUpperCase());
  const stName = esc(toNewUzbek(c.studentName));
  const stFaculty = esc(toNewUzbek(c.faculty));
  return `
    <div class="cert-card">
      ${facetsSvg}
      <div class="cert-inner-frame">
        <div class="cert-logos-bar">
          <img class="cert-logo-free" src="assets/urdu-uni-logo.png" alt="Urganç davlat universiteti" />
          <img class="cert-logo-free youth" src="assets/urdu-youth-logo.png" alt="UrDU Yoşlar Ittifoqi" />
        </div>
        <div class="cert-body">
          <div class="cert-citation">
            ABU RAYHON BERUNIY NOMIDAGI URGANÇ DAVLAT UNIVERSITETI
            YOŞLAR ITTIFOQI BOŞLANĞIÇ TAŞKILOTI TAŞABBUSI BILAN ÖTKAZILGAN
            <span class="cert-citation-event">"${evTitle}"</span>
            LOYIHASIDA FAOL IŞTIROK ETGANLIGI UÇUN
          </div>
          <div class="cert-recipient-name">${stName}</div>
          <div class="cert-recipient-faculty">${stFaculty}</div>
          <div class="cert-title-main">SERTIFIKAT</div>
          <div class="cert-awarded-word">bilan taqdirlanadi</div>
          ${showVerifiedBadge ? `<div style="margin-top:10px;"><span class="badge badge-green">${uiIcon("check", 14, "#15803d")} Rasmiy tasdiqlangan</span></div>` : ""}
        </div>
        <div class="cert-footer-row">
          <div class="cert-verify-group">
            <div>${makeQrSvg(c.code + c.studentName)}</div>
            <div>
              <div style="font-size:0.74rem;color:var(--muted);margin-bottom:4px;">Tasdiqlaş kodi</div>
              <div class="cert-code">${esc(c.code)}</div>
              <div class="cert-date-line">Berilgan sana: <strong>${esc(c.issuedAt)}</strong></div>
            </div>
          </div>
          <div class="cert-city-year">Urganç – ${year}</div>
          <div class="cert-rosette" title="UrDU Yoşlar Ittifoqi rasmiy nişoni">
            ${rosetteSvg}
          </div>
        </div>
      </div>
    </div>
  `;
}

async function verifyCert(e) {
  e.preventDefault();
  const code = document.getElementById("verifyCodeInput").value.trim();
  const out = document.getElementById("verifyResult");
  try {
    const c = await api("/api/certificates/verify?code=" + encodeURIComponent(code));
    window._lastVerifiedCert = c;
    out.innerHTML = `
      ${renderCertificateDocument(c, true)}
      <div style="margin-top:12px;display:flex;justify-content:flex-end;gap:10px;flex-wrap:wrap;">
        <button class="btn btn-primary btn-sm" onclick="downloadCertPng('${esc(c.code)}')">${uiIcon("download", 15)} Yuklab olish (PNG, 300 DPI)</button>
        <button class="btn btn-blue btn-sm" onclick="openCertModalData(window._lastVerifiedCert)">${uiIcon("printer", 15)} Chop etish / PDF (A4)</button>
      </div>
    `;
  } catch (err) {
    out.innerHTML = `<div class="badge badge-red" style="padding:12px 16px;font-size:0.92rem;">${uiIcon("x", 15, "#b91c1c")} ${esc(err.message)}</div>`;
  }
}

function renderContactPage() {
  const s = state.bootstrap.settings || {};
  return `
    <section class="page-banner">
      <div class="container">
        <h1>Murojaat va Aloqa</h1>
        <p>UrDU Yoshlar Ittifoqi koordinatorlariga savol yoki taklif yuboring</p>
      </div>
    </section>
    <section class="section">
      <div class="container" style="display:grid;grid-template-columns:1fr 1.2fr;gap:24px;">
        <div class="panel">
          <h3>UrDU Yoshlar Ittifoqi Markazi</h3>
          <p style="color:var(--muted);margin:10px 0 18px;">Universitet talabalarining barcha tashabbus va murojaatlari 24 soat ichida ko'rib chiqiladi.</p>
          <div style="display:grid;gap:12px;font-size:0.94rem;">
            <div class="meta-row">${uiIcon("pin", 16, "#00A859")} <span><strong>Manzil:</strong> ${esc(s.address)}</span></div>
            <div class="meta-row">${uiIcon("phone", 16, "#0077E6")} <span><strong>Telefon:</strong> ${esc(s.contactPhone)}</span></div>
            <div class="meta-row">${uiIcon("mail", 16, "#0077E6")} <span><strong>Email:</strong> ${esc(s.contactEmail)}</span></div>
            <div class="meta-row">${uiIcon("message", 16, "#00A859")} <span><strong>Telegram:</strong> <a href="${esc(s.telegramUrl)}" target="_blank" style="color:var(--blue);font-weight:700;">@urdu_yoshlar_ittifoqi</a></span></div>
          </div>
        </div>
        <div class="panel">
          <h3 style="margin-bottom:14px;">Xabar yuborish</h3>
          <form onsubmit="sendContactMsg(event)">
            ${!state.user ? `
              <div class="form-grid-2">
                <div class="form-group"><label>Ism-familiyangiz</label><input class="input" id="msgName" required /></div>
                <div class="form-group"><label>Emailingiz</label><input class="input" type="email" id="msgEmail" required /></div>
              </div>
            ` : ""}
            <div class="form-group"><label>Mavzu</label><input class="input" id="msgSubject" placeholder="Masalan: Yangi loyiha taklifi" required /></div>
            <div class="form-group"><label>Xabar matni</label><textarea class="textarea" id="msgBody" placeholder="Savol yoki taklifingizni yozing..." required></textarea></div>
            <button class="btn btn-primary" type="submit">Yuborish</button>
          </form>
        </div>
      </div>
    </section>
  `;
}

async function sendContactMsg(e) {
  e.preventDefault();
  try {
    const payload = {
      subject: document.getElementById("msgSubject").value,
      body: document.getElementById("msgBody").value
    };
    if (!state.user) {
      payload.senderName = document.getElementById("msgName").value;
      payload.senderEmail = document.getElementById("msgEmail").value;
    }
    await api("/api/messages", { method: "POST", body: JSON.stringify(payload) });
    toast("Xabaringiz yuborildi! Tez orada javob olasiz.");
    e.target.reset();
    if (state.user) state.myMessages = await api("/api/me/messages");
  } catch (err) {
    toast(err.message, true);
  }
}

function renderProfilePage() {
  if (!state.user) {
    return `
      <section class="section">
        <div class="container" style="max-width:540px;text-align:center;">
          <div class="panel">
            <h2>Shaxsiy kabinet</h2>
            <p style="color:var(--muted);margin:10px 0 20px;">Kabinetga kirish uchun tizimga kiring yoki ro'yxatdan o'ting.</p>
            <button class="btn btn-primary" onclick="showAuthModal('login')">Tizimga kirish</button>
          </div>
        </div>
      </section>
    `;
  }
  const u = state.user;
  const faculties = state.bootstrap.settings.faculties || [];
  const nextGoal = u.hours < 20 ? 20 : u.hours < 50 ? 50 : 100;
  const rankPct = Math.min(100, Math.round((u.hours / nextGoal) * 100));

  let tabContent = "";
  if (state.profileTab === "applications") {
    tabContent = state.myApplications.length ? `
      <div style="display:grid;gap:12px;">
        ${state.myApplications.map(a => `
          <div style="border:1px solid var(--border);border-radius:12px;padding:16px;display:flex;justify-content:space-between;align-items:center;gap:12px;flex-wrap:wrap;">
            <div>
              <div style="display:flex;gap:8px;align-items:center;margin-bottom:6px;">
                ${statusBadge(a.status)}
                <span style="font-size:0.8rem;color:var(--muted);">${esc((a.createdAt || "").slice(0, 10))}</span>
              </div>
              <h4>${esc(a.event ? a.event.title : "Tadbir")}</h4>
              ${a.adminComment ? `<p style="font-size:0.86rem;color:var(--blue-dark);margin-top:4px;display:flex;align-items:center;gap:6px;">${uiIcon("message", 14, "#005bb5")} Admin: ${esc(a.adminComment)}</p>` : ""}
              ${a.hoursAwarded > 0 ? `<p style="font-size:0.84rem;color:var(--green-dark);font-weight:700;margin-top:4px;display:flex;align-items:center;gap:6px;">${uiIcon("check", 14, "#008647")} Berildi: +${a.hoursAwarded} soat, +${a.coinsAwarded} Coin</p>` : ""}
            </div>
            <div>
              ${a.status === "pending" || a.status === "approved"
                ? `<button class="btn btn-danger btn-sm" onclick="cancelApplication('${esc(a.id)}')">Bekor qilish</button>`
                : ""}
            </div>
          </div>
        `).join("")}
      </div>
    ` : `<p style="color:var(--muted);">Hali birorta tadbirga ariza topshirmagansiz. <a href="#events" onclick="navigate('events')" style="color:var(--blue);font-weight:700;">Tadbirlarni ko'rish →</a></p>`;
  } else if (state.profileTab === "certificates") {
    tabContent = state.myCertificates.length ? `
      <div style="display:grid;gap:18px;">
        ${state.myCertificates.map(c => `
          <div>
            ${renderCertificateDocument(c, true)}
            <div style="margin-top:10px;display:flex;justify-content:flex-end;gap:10px;flex-wrap:wrap;">
              <button class="btn btn-primary btn-sm" onclick="downloadCertPng('${esc(c.code)}')">${uiIcon("download", 15)} Yuklab olish (PNG, 300 DPI)</button>
              <button class="btn btn-blue btn-sm" onclick="printCert('${esc(c.id)}')">${uiIcon("printer", 15)} To'liq ko'rish / Chop etish</button>
            </div>
          </div>
        `).join("")}
      </div>
    ` : `<p style="color:var(--muted);">Yakunlangan tadbirlar bo'yicha sertifikatlar shu yerda paydo bo'ladi.</p>`;
  } else if (state.profileTab === "messages") {
    tabContent = `
      <form onsubmit="sendProfileMsg(event)" style="margin-bottom:20px;padding-bottom:16px;border-bottom:1px solid var(--border);">
        <div class="form-group"><label>Koordinatorga yangi murojaat</label><input class="input" id="pmSubj" placeholder="Mavzu" required /></div>
        <div class="form-group"><textarea class="textarea" id="pmBody" placeholder="Xabar matni..." required></textarea></div>
        <button class="btn btn-primary btn-sm" type="submit">Yuborish</button>
      </form>
      <div style="display:grid;gap:12px;">
        ${state.myMessages.map(m => `
          <div style="border:1px solid var(--border);border-radius:12px;padding:14px;">
            <div style="display:flex;justify-content:space-between;margin-bottom:6px;">
              <strong>${esc(m.subject)}</strong>
              ${statusBadge(m.status)}
            </div>
            <p style="font-size:0.9rem;color:var(--muted);">${esc(m.body)}</p>
            ${m.reply ? `<div style="margin-top:10px;padding:10px;background:#f0fdf4;border-radius:8px;font-size:0.88rem;"><strong>Yoshlar Ittifoqi javobi:</strong> ${esc(m.reply)}</div>` : ""}
          </div>
        `).join("") || `<p style="color:var(--muted);">Xabarlar yo'q.</p>`}
      </div>
    `;
  } else if (state.profileTab === "orders") {
    tabContent = state.myOrders.length ? `
      <div style="display:grid;gap:12px;">
        ${state.myOrders.map(o => `
          <div style="border:1px solid var(--border);border-radius:12px;padding:16px;display:flex;justify-content:space-between;align-items:center;gap:12px;flex-wrap:wrap;">
            <div>
              <div style="display:flex;gap:8px;align-items:center;margin-bottom:6px;flex-wrap:wrap;">
                <span class="cert-code">${esc(o.code)}</span>
                ${statusBadge(o.status)}
                <span style="font-size:0.8rem;color:var(--muted);">${esc((o.createdAt || "").slice(0, 10))}</span>
              </div>
              <h4>${esc(o.itemTitle)}</h4>
              <p style="font-size:0.86rem;color:#b45309;font-weight:700;margin-top:4px;display:flex;align-items:center;gap:5px;">${uiIcon("coin", 15)} ${o.price} Coin</p>
              ${o.note ? `<p style="font-size:0.84rem;color:var(--muted);margin-top:4px;">Izoh: ${esc(o.note)}</p>` : ""}
              ${o.adminComment ? `<p style="font-size:0.86rem;color:var(--blue-dark);margin-top:4px;display:flex;align-items:center;gap:6px;">${uiIcon("message", 14, "#005bb5")} Admin: ${esc(o.adminComment)}</p>` : ""}
            </div>
            <div>
              ${o.status === "pending" ? `<button class="btn btn-danger btn-sm" onclick="cancelOrder('${esc(o.id)}')">Bekor qilish</button>` : ""}
            </div>
          </div>
        `).join("")}
      </div>
    ` : `<p style="color:var(--muted);">Hali Marketdan xarid qilmagansiz. <a href="#market" onclick="navigate('market')" style="color:var(--blue);font-weight:700;">Marketga o'tish →</a></p>`;
  } else if (state.profileTab === "settings") {
    tabContent = `
      <form onsubmit="saveProfile(event)">
        <div class="avatar-upload-box">
          <div class="avatar-upload-preview" id="profAvatarPreview">
            ${u.avatarUrl ? `<img src="${esc(u.avatarUrl)}" alt=""/>` : initials(u.fullName)}
          </div>
          <div style="flex:1;">
            <label style="display:block;font-size:0.84rem;font-weight:700;margin-bottom:6px;">Profil rasmini yangilash (faqat inson fotosi)</label>
            <input type="file" id="profAvatarFile" accept="image/jpeg,image/png,image/webp" onchange="onProfileAvatarPick(this)" style="font-size:0.84rem;" />
            <div id="profFaceStatus" style="margin-top:6px;font-size:0.8rem;color:var(--muted);">Yuzingiz aniq ko'ringan shaxsiy rasm tanlang.</div>
          </div>
        </div>
        <div class="form-grid-2">
          <div class="form-group"><label>F.I.Sh. <span class="req-star">*</span></label><input class="input" id="pName" value="${esc(u.fullName)}" required /></div>
          <div class="form-group"><label>Fakultet <span class="req-star">*</span></label>
            <select class="select" id="pFaculty" required>${faculties.map(f => `<option ${u.faculty === f ? "selected" : ""}>${esc(f)}</option>`).join("")}</select>
          </div>
          <div class="form-group"><label>Kurs <span class="req-star">*</span></label>
            <select class="select" id="pCourse" required>${["1-kurs","2-kurs","3-kurs","4-kurs","Magistratura"].map(c => `<option ${u.course === c ? "selected" : ""}>${c}</option>`).join("")}</select>
          </div>
          <div class="form-group"><label>Telefon <span class="req-star">*</span></label><input class="input" id="pPhone" value="${esc(u.phone)}" required /></div>
          <div class="form-group"><label>Telegram</label><input class="input" id="pTelegram" value="${esc(u.telegram)}" /></div>
          <div class="form-group"><label>Ko'nikmalar (vergul bilan)</label><input class="input" id="pSkills" value="${esc((u.skills || []).join(", "))}" /></div>
        </div>
        <div class="form-group"><label>Qisqacha ma'lumot (Bio)</label><textarea class="textarea" id="pBio">${esc(u.bio)}</textarea></div>
        <button class="btn btn-primary" type="submit">Saqlash</button>
      </form>
    `;
  }

  return `
    <section class="page-banner">
      <div class="container">
        <h1>Talaba-Volontyor Kabineti</h1>
        <p>${esc(u.faculty)} • ${esc(u.studentId)}</p>
      </div>
    </section>
    <section class="container profile-layout">
      <aside class="panel" style="height:fit-content;">
        <div style="text-align:center;">
          <div class="avatar-circle" style="width:82px;height:82px;font-size:1.5rem;">${u.avatarUrl ? `<img src="${esc(u.avatarUrl)}" alt=""/>` : initials(u.fullName)}</div>
          <h3>${esc(u.fullName)}</h3>
          <p style="font-size:0.86rem;color:var(--muted);margin:4px 0 10px;">${esc(u.email)}</p>
          <span class="badge badge-blue">${esc(u.rank || "Volontyor")}</span>
        </div>
        <div class="progress-wrap" style="margin:18px 0;">
          <div class="progress-label"><span>Keyingi daraja (${nextGoal} soat)</span><span>${u.hours} / ${nextGoal}</span></div>
          <div class="progress-bar"><div class="progress-fill" style="width:${rankPct}%"></div></div>
        </div>
        <div style="display:grid;grid-template-columns:1fr 1fr;gap:10px;text-align:center;margin-top:16px;">
          <div style="background:#f8fafc;padding:12px;border-radius:12px;">
            <div style="font-size:1.3rem;font-weight:800;color:var(--green-dark);">${u.hours}</div>
            <div style="font-size:0.78rem;color:var(--muted);">Ezgu soat</div>
          </div>
          <div style="background:#f8fafc;padding:12px;border-radius:12px;">
            <div style="font-size:1.3rem;font-weight:800;color:#b45309;">${u.coins}</div>
            <div style="font-size:0.78rem;color:var(--muted);">UrDU Coin</div>
          </div>
        </div>
      </aside>
      <div class="panel">
        <div class="tabs">
          <button class="tab-btn ${state.profileTab === "applications" ? "active" : ""}" onclick="state.profileTab='applications';renderRoute();">Mening arizalarim (${state.myApplications.length})</button>
          <button class="tab-btn ${state.profileTab === "orders" ? "active" : ""}" onclick="state.profileTab='orders';renderRoute();">Buyurtmalarim (${state.myOrders.length})</button>
          <button class="tab-btn ${state.profileTab === "certificates" ? "active" : ""}" onclick="state.profileTab='certificates';renderRoute();">Sertifikatlarim (${state.myCertificates.length})</button>
          <button class="tab-btn ${state.profileTab === "messages" ? "active" : ""}" onclick="state.profileTab='messages';renderRoute();">Xabarlar (${state.myMessages.length})</button>
          <button class="tab-btn ${state.profileTab === "settings" ? "active" : ""}" onclick="state.profileTab='settings';renderRoute();">Profilni tahrirlash</button>
        </div>
        ${tabContent}
      </div>
    </section>
  `;
}

function downloadCertPng(code) {
  const url = "/api/certificates/render?code=" + encodeURIComponent(code) + "&download=1";
  const a = document.createElement("a");
  a.href = url;
  a.download = "Sertifikat-" + code + ".png";
  document.body.appendChild(a);
  a.click();
  a.remove();
  toast("Yuqori sifatli (300 DPI A4) sertifikat yuklab olinmoqda...");
}

function openCertModalData(c) {
  const renderUrl = "/api/certificates/render?code=" + encodeURIComponent(c.code);
  openModal(`
    <div class="cert-screen-only">
      <img src="${esc(renderUrl)}" alt="Sertifikat ${esc(c.code)}" style="width:100%;height:auto;display:block;border-radius:12px;border:1px solid var(--border);box-shadow:var(--shadow);" />
    </div>
    <img id="certPrintImg" class="cert-print-only-img" src="${esc(renderUrl)}" alt="Sertifikat ${esc(c.code)}" />
    <div class="no-print" style="margin-top:16px;display:flex;justify-content:flex-end;gap:10px;flex-wrap:wrap;">
      <button class="btn btn-outline" onclick="downloadCertPng('${esc(c.code)}')">${uiIcon("download", 16)} Yuklab olish (300 DPI PNG)</button>
      <button class="btn btn-primary" onclick="printCertNow()">${uiIcon("printer", 16)} Chop etish / PDF saqlash (A4)</button>
    </div>
  `, true);
}

function printCertNow() {
  const img = document.getElementById("certPrintImg");
  if (!img) { window.print(); return; }
  if (img.complete && img.naturalWidth > 0) {
    window.print();
  } else {
    toast("Sertifikat tasviri tayyorlanmoqda...");
    img.onload = () => window.print();
  }
}

function printCert(id) {
  const c = state.myCertificates.find(x => x.id === id);
  if (!c) return;
  openCertModalData(c);
}

function openEventDetail(id) {
  const ev = state.events.find(e => e.id === id);
  if (!ev) return;
  const myApp = state.myApplications.find(a => a.eventId === id && a.status !== "cancelled");
  openModal(`
    <div class="card-top-tags">
      <span class="badge badge-blue">${esc(ev.category)}</span>
      <span class="badge badge-gray">${esc(ev.format)}</span>
      ${statusBadge(ev.status)}
    </div>
    <h2 style="margin-bottom:12px;">${esc(ev.title)}</h2>
    <p style="color:var(--muted);margin-bottom:16px;">${esc(ev.description)}</p>
    <div style="background:#f8fafc;border-radius:12px;padding:14px;display:grid;gap:8px;font-size:0.9rem;margin-bottom:16px;">
      <div class="meta-row">${uiIcon("calendar", 15, "#0077E6")} <span><strong>Sana va vaqt:</strong> ${esc(ev.date)}, ${esc(ev.time)}</span></div>
      <div class="meta-row">${uiIcon("pin", 15, "#00A859")} <span><strong>Joylashuv:</strong> ${esc(ev.location)}</span></div>
      <div class="meta-row">${uiIcon("building", 15, "#5b6b80")} <span><strong>Fakultet:</strong> ${esc(ev.faculty)}</span></div>
      <div class="meta-row">${uiIcon("users", 15, "#0077E6")} <span><strong>O'rinlar:</strong> ${ev.registeredCount || 0} / ${ev.capacity}</span></div>
      <div class="meta-row">${uiIcon("gift", 15)} <span><strong>Rag'bat:</strong> +${ev.hours} ezgu soat, +${ev.coins} Coin, ${(ev.benefits || []).join(", ")}</span></div>
      <div class="meta-row">${uiIcon("gradcap", 15, "#071324")} <span><strong>Tashkilotchi:</strong> ${esc(ev.organizer)}</span></div>
    </div>
    ${myApp
      ? `<div class="badge badge-green" style="padding:10px 14px;font-size:0.9rem;">${uiIcon("check", 15, "#15803d")} Siz ushbu tadbirga ariza topshirgansiz (${esc(myApp.status)})</div>`
      : ev.status === "open"
        ? `
          <form onsubmit="submitApplication(event, '${esc(ev.id)}')">
            <div class="form-group">
              <label>Qisqacha izoh (ixtiyoriy)</label>
              <textarea class="textarea" id="appNote" placeholder="Qaysi vazifada yordam bera olasiz?"></textarea>
            </div>
            <button class="btn btn-primary" type="submit" style="width:100%;">Ariza topshirish</button>
          </form>
        `
        : `<div class="badge badge-gray">Bu tadbir yakunlangan</div>`
    }
  `);
}

async function submitApplication(e, eventId) {
  e.preventDefault();
  if (!state.user) {
    closeModal();
    toast("Ariza topshirish uchun avval tizimga kiring!", true);
    showAuthModal("login");
    return;
  }
  try {
    const note = document.getElementById("appNote").value;
    await api(`/api/events/${eventId}/apply`, { method: "POST", body: JSON.stringify({ note }) });
    toast("Arizangiz muvaffaqiyatli yuborildi!");
    closeModal();
    await loadBootstrap();
    state.myApplications = await api("/api/me/applications");
    renderRoute();
  } catch (err) {
    toast(err.message, true);
  }
}

async function cancelApplication(id) {
  try {
    await api("/api/applications/" + id, { method: "DELETE" });
    toast("Ariza bekor qilindi.");
    await loadBootstrap();
    state.myApplications = await api("/api/me/applications");
    renderRoute();
  } catch (err) {
    toast(err.message, true);
  }
}

let newsGalleryState = { images: [], idx: 0 };

function setNewsGalleryIndex(newIdx) {
  const len = newsGalleryState.images.length;
  if (!len) return;
  newsGalleryState.idx = ((newIdx % len) + len) % len;
  const imgEl = document.getElementById("newsGalleryMainImg");
  const cntEl = document.getElementById("newsGalleryCounter");
  if (imgEl) imgEl.src = newsGalleryState.images[newsGalleryState.idx];
  if (cntEl) cntEl.textContent = `${newsGalleryState.idx + 1} / ${len}`;
  document.querySelectorAll(".news-thumb-btn").forEach((b, i) => {
    b.classList.toggle("active", i === newsGalleryState.idx);
  });
}

function openNewsModal(id) {
  const n = (state.bootstrap.news || []).find(x => x.id === id);
  if (!n) return;
  const imgs = Array.isArray(n.images) ? n.images : [];
  newsGalleryState = { images: imgs, idx: 0 };
  const galleryHtml = imgs.length ? `
    <div class="news-gallery">
      <div class="news-gallery-main">
        <img id="newsGalleryMainImg" src="${esc(imgs[0])}" alt="${esc(n.title)}" />
        ${imgs.length > 1 ? `
          <button type="button" class="news-gallery-nav prev" onclick="setNewsGalleryIndex(newsGalleryState.idx - 1)">&#8249;</button>
          <button type="button" class="news-gallery-nav next" onclick="setNewsGalleryIndex(newsGalleryState.idx + 1)">&#8250;</button>
          <span id="newsGalleryCounter" class="news-cover-count">1 / ${imgs.length}</span>
        ` : ""}
      </div>
      ${imgs.length > 1 ? `
        <div class="news-thumbs">
          ${imgs.map((url, i) => `
            <button type="button" class="news-thumb-btn ${i === 0 ? "active" : ""}" onclick="setNewsGalleryIndex(${i})">
              <img src="${esc(url)}" alt=""/>
            </button>
          `).join("")}
        </div>
      ` : ""}
    </div>
  ` : "";

  openModal(`
    <div class="card-top-tags">
      <span class="badge badge-green">${esc(n.category)}</span>
      <span style="font-size:0.84rem;color:var(--muted);">${esc((n.createdAt || "").slice(0, 10))}</span>
    </div>
    <h2 style="margin-bottom:12px;">${esc(n.title)}</h2>
    ${galleryHtml}
    <p style="font-weight:600;margin-bottom:12px;">${esc(n.summary)}</p>
    <p style="white-space:pre-line;color:var(--muted);line-height:1.7;">${esc(n.body)}</p>
    <p style="margin-top:18px;font-size:0.85rem;color:var(--muted);display:flex;align-items:center;gap:6px;">${uiIcon("pen", 14)} ${esc(n.author)}</p>
  `);
}

let regAvatarState = { base64: "", valid: false, checking: false };
let profAvatarNewUrl = "";

function resizeImageToJpegBase64(file) {
  return new Promise((resolve, reject) => {
    const reader = new FileReader();
    reader.onerror = () => reject(new Error("Faylni o'qib bo'lmadi"));
    reader.onload = () => {
      const img = new Image();
      img.onerror = () => reject(new Error("Noto'g'ri rasm formati"));
      img.onload = () => {
        const maxSide = 900;
        let w = img.width, h = img.height;
        if (w > maxSide || h > maxSide) {
          const s = Math.min(maxSide / w, maxSide / h);
          w = Math.round(w * s);
          h = Math.round(h * s);
        }
        const canvas = document.createElement("canvas");
        canvas.width = w;
        canvas.height = h;
        const ctx = canvas.getContext("2d");
        ctx.drawImage(img, 0, 0, w, h);
        resolve(canvas.toDataURL("image/jpeg", 0.88));
      };
      img.src = reader.result;
    };
    reader.readAsDataURL(file);
  });
}

async function onRegAvatarPick(input) {
  const file = input.files && input.files[0];
  const prev = document.getElementById("regAvatarPreview");
  const statusEl = document.getElementById("regFaceStatus");
  const submitBtn = document.getElementById("regSubmitBtn");
  regAvatarState = { base64: "", valid: false, checking: false };
  if (!file) {
    prev.innerHTML = uiIcon("user", 28, "#64748b");
    statusEl.innerHTML = `<span style="color:var(--muted);">Shaxsiy rasmingizni yuklang (yuzingiz aniq ko'rinishi shart)</span>`;
    return;
  }
  regAvatarState.checking = true;
  if (submitBtn) submitBtn.disabled = true;
  statusEl.innerHTML = `<span class="badge badge-gold">${uiIcon("loader", 13, "#b45309")} Rasm tekshirilmoqda...</span>`;
  try {
    const b64 = await resizeImageToJpegBase64(file);
    prev.innerHTML = `<img src="${b64}" alt="Preview"/>`;
    const check = await api("/api/face-check", { method: "POST", body: JSON.stringify({ base64Data: b64 }) });
    if (check.isHuman) {
      regAvatarState = { base64: b64, valid: true, checking: false };
      statusEl.innerHTML = `<span class="badge badge-green">${uiIcon("check", 13, "#15803d")} Inson yuzi aniqlandi</span>`;
    } else {
      regAvatarState = { base64: "", valid: false, checking: false };
      statusEl.innerHTML = `<span class="badge badge-red">${uiIcon("x", 13, "#b91c1c")} Inson yuzi topilmadi! Buyum yoki boshqa rasm qabul qilinmaydi.</span>`;
      toast("Faqat inson rasmini yuklash mumkin!", true);
    }
  } catch (err) {
    regAvatarState = { base64: "", valid: false, checking: false };
    statusEl.innerHTML = `<span class="badge badge-red">${uiIcon("x", 13, "#b91c1c")} ${esc(err.message)}</span>`;
    toast(err.message, true);
  } finally {
    if (submitBtn) submitBtn.disabled = false;
  }
}

async function onProfileAvatarPick(input) {
  const file = input.files && input.files[0];
  const prev = document.getElementById("profAvatarPreview");
  const statusEl = document.getElementById("profFaceStatus");
  if (!file) return;
  statusEl.innerHTML = `<span class="badge badge-gold">${uiIcon("loader", 13, "#b45309")} Rasm tekshirilmoqda...</span>`;
  try {
    const b64 = await resizeImageToJpegBase64(file);
    const up = await api("/api/upload", {
      method: "POST",
      body: JSON.stringify({ base64Data: b64, fileName: file.name, requireFace: true })
    });
    profAvatarNewUrl = up.url;
    prev.innerHTML = `<img src="${esc(up.url)}" alt=""/>`;
    statusEl.innerHTML = `<span class="badge badge-green">${uiIcon("check", 13, "#15803d")} Inson yuzi aniqlandi (Saqlash tugmasini bosing)</span>`;
  } catch (err) {
    profAvatarNewUrl = "";
    statusEl.innerHTML = `<span class="badge badge-red">${uiIcon("x", 13, "#b91c1c")} ${esc(err.message)}</span>`;
    toast(err.message, true);
  }
}

function showAuthModal(mode = "login") {
  const faculties = (state.bootstrap && state.bootstrap.settings && state.bootstrap.settings.faculties) || ["Fizika-matematika fakulteti"];
  if (mode === "login") {
    openModal(`
      <h2 style="margin-bottom:6px;">Tizimga kirish</h2>
      <p style="color:var(--muted);margin-bottom:18px;">UrDU Yoshlar Ittifoqi talaba kabineti</p>
      <form onsubmit="handleLogin(event)">
        <div class="form-group"><label>Email</label><input class="input" type="email" id="loginEmail" required placeholder="talaba@urdu.uz" /></div>
        <div class="form-group"><label>Parol</label><input class="input" type="password" id="loginPass" required placeholder="••••••" /></div>
        <button class="btn btn-primary" type="submit" style="width:100%;">Kirish</button>
      </form>
      <p style="margin-top:14px;text-align:center;font-size:0.88rem;color:var(--muted);">
        Hisobingiz yo'qmi? <a href="#" onclick="showAuthModal('register');return false;" style="color:var(--blue);font-weight:700;">Ro'yxatdan o'tish</a>
      </p>
    `);
  } else {
    regAvatarState = { base64: "", valid: false, checking: false };
    openModal(`
      <h2 style="margin-bottom:6px;">Volontyor sifatida ro'yxatdan o'tish</h2>
      <p style="color:var(--muted);margin-bottom:14px;">Barcha <span class="req-star">*</span> belgili maydonlarni to'ldirish majburiy (+20 UrDU Coin bonus).</p>
      <form onsubmit="handleRegister(event)">
        <div class="avatar-upload-box">
          <div class="avatar-upload-preview" id="regAvatarPreview">${uiIcon("user", 28, "#64748b")}</div>
          <div style="flex:1;">
            <label style="display:block;font-size:0.84rem;font-weight:700;margin-bottom:6px;">
              Shaxsiy rasm (faqat inson fotosi) <span class="req-star">*</span>
            </label>
            <input type="file" id="regAvatarFile" accept="image/jpeg,image/png,image/webp" onchange="onRegAvatarPick(this)" required style="font-size:0.84rem;" />
            <div id="regFaceStatus" style="margin-top:6px;font-size:0.8rem;color:var(--muted);">Shaxsiy rasmingizni yuklang (yuzingiz aniq ko'rinishi shart)</div>
          </div>
        </div>
        <div class="form-grid-2">
          <div class="form-group"><label>F.I.Sh. <span class="req-star">*</span></label><input class="input" id="regName" required placeholder="Ism Familiya" /></div>
          <div class="form-group"><label>Email <span class="req-star">*</span></label><input class="input" type="email" id="regEmail" required placeholder="ism@urdu.uz" /></div>
          <div class="form-group"><label>Fakultet <span class="req-star">*</span></label>
            <select class="select" id="regFaculty" required>
              <option value="">-- Fakultetni tanlang --</option>
              ${faculties.map(f => `<option value="${esc(f)}">${esc(f)}</option>`).join("")}
            </select>
          </div>
          <div class="form-group"><label>Kurs <span class="req-star">*</span></label>
            <select class="select" id="regCourse" required>
              <option value="">-- Kursni tanlang --</option>
              <option value="1-kurs">1-kurs</option>
              <option value="2-kurs">2-kurs</option>
              <option value="3-kurs">3-kurs</option>
              <option value="4-kurs">4-kurs</option>
              <option value="Magistratura">Magistratura</option>
            </select>
          </div>
          <div class="form-group"><label>Telefon raqami <span class="req-star">*</span></label><input class="input" type="tel" id="regPhone" required placeholder="+998 90 123-45-67" /></div>
          <div class="form-group"><label>Talaba ID / HEMIS</label><input class="input" id="regSid" placeholder="Ixtiyoriy (masalan: URDU-2026-...)" /></div>
        </div>
        <div class="form-group"><label>Parol (kamida 6 belgi) <span class="req-star">*</span></label><input class="input" type="password" id="regPass" minlength="6" required /></div>
        <button class="btn btn-primary" id="regSubmitBtn" type="submit" style="width:100%;">Ro'yxatdan o'tish</button>
      </form>
      <p style="margin-top:14px;text-align:center;font-size:0.88rem;color:var(--muted);">
        Allaqachon hisobingiz bormi? <a href="#" onclick="showAuthModal('login');return false;" style="color:var(--blue);font-weight:700;">Kirish</a>
      </p>
    `);
  }
}

function fillDemoStudent() {
  document.getElementById("loginEmail").value = "talaba@urdu.uz";
  document.getElementById("loginPass").value = "Talaba2026!";
}

async function handleLogin(e) {
  e.preventDefault();
  try {
    const res = await api("/api/auth/login", {
      method: "POST",
      body: JSON.stringify({
        email: document.getElementById("loginEmail").value,
        password: document.getElementById("loginPass").value
      })
    });
    state.token = res.token;
    state.user = res.user;
    localStorage.setItem("urdu_user_token", res.token);
    closeModal();
    toast("Xush kelibsiz, " + res.user.fullName + "!");
    await loadUserExtras();
    navigate("profile");
  } catch (err) {
    toast(err.message, true);
  }
}

async function handleRegister(e) {
  e.preventDefault();
  if (regAvatarState.checking) {
    toast("Rasm tekshirilishi tugashini kuting...", true);
    return;
  }
  if (!regAvatarState.valid || !regAvatarState.base64) {
    toast("Iltimos, inson yuzi aniq ko'ringan shaxsiy rasmingizni yuklang!", true);
    return;
  }
  const phone = document.getElementById("regPhone").value.trim();
  if (phone.replace(/\D/g, "").length < 9) {
    toast("Telefon raqamini to'liq kiriting (kamida 9 ta raqam)!", true);
    return;
  }
  try {
    const res = await api("/api/auth/register", {
      method: "POST",
      body: JSON.stringify({
        fullName: document.getElementById("regName").value,
        email: document.getElementById("regEmail").value,
        faculty: document.getElementById("regFaculty").value,
        course: document.getElementById("regCourse").value,
        studentId: document.getElementById("regSid").value,
        phone: phone,
        password: document.getElementById("regPass").value,
        avatarData: regAvatarState.base64
      })
    });
    state.token = res.token;
    state.user = res.user;
    localStorage.setItem("urdu_user_token", res.token);
    closeModal();
    toast("Tabriklaymiz! Ro'yxatdan o'tdingiz (+20 Coin).");
    await loadBootstrap();
    await loadUserExtras();
    navigate("profile");
  } catch (err) {
    toast(err.message, true);
  }
}

function renderMarketCard(m) {
  const outOfStock = (m.stock || 0) <= 0;
  return `
    <article class="event-card">
      <div>
        <div class="market-thumb">
          ${m.imageUrl ? `<img src="${esc(m.imageUrl)}" alt="${esc(m.title)}"/>` : uiIcon(marketIconName(m), 52)}
        </div>
        <div class="card-top-tags">
          <span class="badge badge-blue">${esc(m.category)}</span>
          <span class="badge ${outOfStock ? "badge-red" : "badge-green"}">${outOfStock ? "Tugagan" : `${m.stock} ta bor`}</span>
        </div>
        <h3 class="event-title">${esc(m.title)}</h3>
        <p style="font-size:0.88rem;color:var(--muted);margin-bottom:14px;">${esc(m.description)}</p>
      </div>
      <div class="card-footer">
        <div class="reward-info" style="color:#b45309;font-size:1rem;display:flex;align-items:center;gap:6px;">${uiIcon("coin", 17)} ${m.price} Coin</div>
        <button class="btn btn-primary btn-sm" ${outOfStock ? "disabled" : ""} onclick="openMarketBuyModal('${esc(m.id)}')">
          ${uiIcon("shop", 15)} ${outOfStock ? "Tugagan" : "Sotib olish"}
        </button>
      </div>
    </article>
  `;
}

function renderMarketPage() {
  const mf = state.marketFilter;
  const cats = ["Barchasi", "Kiyim-kechak", "Aksessuarlar", "Kanselyariya", "Texnika", "Imtiyozlar"];
  const items = (state.marketItems || []).filter(m => {
    const q = mf.q.trim().toLowerCase();
    if (q && !m.title.toLowerCase().includes(q) && !(m.description || "").toLowerCase().includes(q)) return false;
    if (mf.category !== "Barchasi" && m.category !== mf.category) return false;
    return true;
  });

  return `
    <section class="page-banner">
      <div class="container" style="display:flex;justify-content:space-between;align-items:center;gap:14px;flex-wrap:wrap;">
        <div>
          <h1>UrDU Volontyorlar Marketi</h1>
          <p>Tadbirlarda to'plagan Coinlaringiz evaziga sovg'alar va imtiyozlarga ega bo'ling</p>
        </div>
        ${state.user ? `<div class="coin-pill" style="font-size:1rem;padding:10px 18px;">${uiIcon("coin", 18)} Balansingiz: ${state.user.coins || 0} Coin</div>` : ""}
      </div>
    </section>
    <section class="section">
      <div class="container">
        <div style="display:flex;justify-content:space-between;align-items:center;gap:14px;flex-wrap:wrap;margin-bottom:20px;">
          <div class="cat-pills">
            ${cats.map(c => `<button class="cat-pill ${mf.category === c ? "active" : ""}" onclick="state.marketFilter.category='${esc(c)}';renderRoute();">${esc(c)}</button>`).join("")}
          </div>
          <input class="input" id="mSearch" style="max-width:280px;" placeholder="Mahsulot qidirish..." value="${esc(mf.q)}" oninput="updateMarketSearch(this.value)" />
        </div>
        ${items.length
          ? `<div class="cards-grid">${items.map(renderMarketCard).join("")}</div>`
          : `<div class="panel" style="text-align:center;padding:40px;"><h3>Mos mahsulot topilmadi</h3></div>`}
      </div>
    </section>
  `;
}

function updateMarketSearch(val) {
  state.marketFilter.q = val;
  const pos = document.getElementById("mSearch")?.selectionStart ?? val.length;
  renderRoute();
  const el = document.getElementById("mSearch");
  if (el) { el.focus(); el.setSelectionRange(pos, pos); }
}

function openMarketBuyModal(id) {
  if (!state.user) {
    toast("Xarid qilish uchun avval tizimga kiring!", true);
    showAuthModal("login");
    return;
  }
  const m = state.marketItems.find(x => x.id === id);
  if (!m) return;
  const balance = state.user.coins || 0;
  const enough = balance >= m.price;
  openModal(`
    <div style="display:flex;gap:14px;align-items:center;margin-bottom:14px;">
      <div class="market-thumb" style="width:90px;height:90px;margin:0;flex-shrink:0;">
        ${m.imageUrl ? `<img src="${esc(m.imageUrl)}" alt=""/>` : uiIcon(marketIconName(m), 38)}
      </div>
      <div>
        <span class="badge badge-blue">${esc(m.category)}</span>
        <h3 style="margin-top:6px;">${esc(m.title)}</h3>
        <div style="font-weight:800;color:#b45309;margin-top:4px;display:flex;align-items:center;gap:6px;">${uiIcon("coin", 16)} Narxi: ${m.price} Coin</div>
      </div>
    </div>
    <p style="color:var(--muted);margin-bottom:14px;">${esc(m.description)}</p>
    <div style="background:#f8fafc;border:1px solid var(--border);border-radius:12px;padding:12px;margin-bottom:14px;font-size:0.9rem;">
      <div>Joriy balansingiz: <strong>${balance} Coin</strong></div>
      <div>Xariddan keyin qoladi: <strong style="color:${enough ? "var(--green-dark)" : "var(--danger)"};">${enough ? (balance - m.price) + " Coin" : "Yetarli emas"}</strong></div>
    </div>
    ${enough ? `
      <form onsubmit="confirmMarketBuy(event, '${esc(m.id)}')">
        <div class="form-group">
          <label>Qo'shimcha izoh (o'lcham, rang yoki qulay vaqt)</label>
          <input class="input" id="mktBuyNote" placeholder="Masalan: M o'lcham, Bosh bino 105-xona" />
        </div>
        <button class="btn btn-primary" type="submit" style="width:100%;">Tasdiqlash va sotib olish (-${m.price} Coin)</button>
      </form>
    ` : `<div class="badge badge-red" style="padding:10px 14px;font-size:0.88rem;">Tadbirlarda qatnashib yana ${m.price - balance} Coin yig'ing!</div>`}
  `);
}

async function confirmMarketBuy(e, itemId) {
  e.preventDefault();
  try {
    const res = await api(`/api/market/${itemId}/buy`, {
      method: "POST",
      body: JSON.stringify({ note: document.getElementById("mktBuyNote")?.value || "" })
    });
    state.user = res.user;
    closeModal();
    toast(`Buyurtma rasmiylashtirildi! Kod: ${res.order.code}`);
    await loadBootstrap();
    await loadUserExtras();
    state.profileTab = "orders";
    navigate("profile");
  } catch (err) {
    toast(err.message, true);
  }
}

async function cancelOrder(id) {
  try {
    await api("/api/orders/" + id, { method: "DELETE" });
    toast("Buyurtma bekor qilindi va Coinlaringiz qaytarildi.");
    await restoreUser();
    await loadBootstrap();
    await loadUserExtras();
    renderNavbar();
    renderRoute();
  } catch (err) {
    toast(err.message, true);
  }
}

async function loadUserExtras() {
  if (!state.user) return;
  const [apps, certs, msgs, orders] = await Promise.all([
    api("/api/me/applications"),
    api("/api/me/certificates"),
    api("/api/me/messages"),
    api("/api/me/orders")
  ]);
  state.myApplications = apps;
  state.myCertificates = certs;
  state.myMessages = msgs;
  state.myOrders = orders;
}

async function saveProfile(e) {
  e.preventDefault();
  const phone = document.getElementById("pPhone").value.trim();
  if (phone.replace(/\D/g, "").length < 9) {
    toast("Telefon raqamini to'liq kiriting (kamida 9 ta raqam)!", true);
    return;
  }
  try {
    const payload = {
      fullName: document.getElementById("pName").value,
      faculty: document.getElementById("pFaculty").value,
      course: document.getElementById("pCourse").value,
      phone: phone,
      telegram: document.getElementById("pTelegram").value,
      skills: document.getElementById("pSkills").value,
      bio: document.getElementById("pBio").value
    };
    if (profAvatarNewUrl) payload.avatarUrl = profAvatarNewUrl;
    state.user = await api("/api/me", {
      method: "PUT",
      body: JSON.stringify(payload)
    });
    profAvatarNewUrl = "";
    toast("Profil ma'lumotlari saqlandi!");
    renderNavbar();
    renderRoute();
  } catch (err) {
    toast(err.message, true);
  }
}

async function sendProfileMsg(e) {
  e.preventDefault();
  try {
    await api("/api/messages", {
      method: "POST",
      body: JSON.stringify({
        subject: document.getElementById("pmSubj").value,
        body: document.getElementById("pmBody").value
      })
    });
    toast("Murojaat yuborildi!");
    state.myMessages = await api("/api/me/messages");
    renderRoute();
  } catch (err) {
    toast(err.message, true);
  }
}

function logout() {
  state.token = "";
  state.user = null;
  state.myApplications = [];
  state.myCertificates = [];
  state.myMessages = [];
  state.myOrders = [];
  localStorage.removeItem("urdu_user_token");
  toast("Tizimdan chiqdingiz.");
  navigate("home");
}

function filterByCategory(cat) {
  state.filters.category = cat;
  navigate("events");
}
function updateEventFilter(key, val) {
  state.filters[key] = val;
  if (key === "q") {
    const pos = document.getElementById("fSearch")?.selectionStart ?? val.length;
    renderRoute();
    const el = document.getElementById("fSearch");
    if (el) { el.focus(); el.setSelectionRange(pos, pos); }
  } else {
    renderRoute();
  }
}
function updateRatingSearch(val) {
  state.ratingFilter.q = val;
  const pos = document.getElementById("rSearch")?.selectionStart ?? val.length;
  renderRoute();
  const el = document.getElementById("rSearch");
  if (el) { el.focus(); el.setSelectionRange(pos, pos); }
}
function resetEventFilters() {
  state.filters = { q: "", category: "Barchasi", format: "Barchasi", status: "Barchasi" };
  renderRoute();
}

async function navigate(route) {
  state.route = route;
  window.location.hash = "#" + route;
  document.getElementById("navLinks").classList.remove("open");
  if (route === "rating") state.rating = await api("/api/rating");
  if (route === "events" || route === "home" || route === "market") await loadBootstrap();
  if (route === "profile" && state.user) await loadUserExtras();
  renderNavbar();
  renderRoute();
  window.scrollTo({ top: 0, behavior: "smooth" });
}

function renderRoute() {
  const root = document.getElementById("appRoot");
  switch (state.route) {
    case "events": root.innerHTML = renderEventsPage(); break;
    case "market": root.innerHTML = renderMarketPage(); break;
    case "rating": root.innerHTML = renderRatingPage(); break;
    case "news": root.innerHTML = renderNewsPage(); break;
    case "resources": root.innerHTML = renderResourcesPage(); break;
    case "verify": root.innerHTML = renderVerifyPage(); break;
    case "contact": root.innerHTML = renderContactPage(); break;
    case "profile": root.innerHTML = renderProfilePage(); break;
    default: root.innerHTML = renderHome();
  }
}

document.getElementById("modalClose").onclick = closeModal;
document.getElementById("modalBackdrop").onclick = (e) => {
  if (e.target.id === "modalBackdrop") closeModal();
};
document.getElementById("mobileMenuBtn").onclick = () => {
  document.getElementById("navLinks").classList.toggle("open");
};
document.addEventListener("click", (e) => {
  const a = e.target.closest("[data-route]");
  if (a) {
    e.preventDefault();
    navigate(a.dataset.route);
  }
});

(async function init() {
  await loadBootstrap();
  await restoreUser();
  if (state.user) await loadUserExtras();
  const h = (window.location.hash || "#home").replace("#", "");
  state.route = h || "home";
  if (state.route === "rating") state.rating = await api("/api/rating");
  renderNavbar();
  renderRoute();
})();
