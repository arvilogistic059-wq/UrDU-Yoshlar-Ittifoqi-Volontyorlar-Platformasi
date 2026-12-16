const state = {
  token: localStorage.getItem("urdu_admin_token") || "",
  admin: null,
  tab: "dashboard",
  dashboard: null,
  events: [],
  applications: [],
  users: [],
  news: [],
  resources: [],
  messages: [],
  certificates: [],
  marketItems: [],
  orders: [],
  marketSubTab: "items",
  settings: {},
  logs: [],
  appFilter: "all",
  userSearch: "",
  clientUrl: ""
};

function clientSiteUrl() {
  if (state.clientUrl) return state.clientUrl;
  const url = new URL(window.location.href);
  if (url.port === "8081") url.port = "8080";
  url.pathname = "/";
  url.search = "";
  url.hash = "";
  return url.href;
}

function uiIcon(name, size = 16, color = "currentColor") {
  const s = size;
  const map = {
    coin: `<svg width="${s}" height="${s}" viewBox="0 0 24 24" fill="none"><circle cx="12" cy="12" r="9.5" fill="#FEF3C7" stroke="#D97706" stroke-width="2"/><circle cx="12" cy="12" r="6" stroke="#F59E0B" stroke-width="1.5" stroke-dasharray="2 2"/><path d="M9.5 9.2v4.1a2.5 2.5 0 0 0 5 0V9.2" stroke="#B45309" stroke-width="2" stroke-linecap="round"/></svg>`,
    dashboard: `<svg width="${s}" height="${s}" viewBox="0 0 24 24" fill="none" stroke="${color}" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><rect x="3" y="3" width="7" height="9" rx="1.5"/><rect x="14" y="3" width="7" height="5" rx="1.5"/><rect x="14" y="12" width="7" height="9" rx="1.5"/><rect x="3" y="16" width="7" height="5" rx="1.5"/></svg>`,
    calendar: `<svg width="${s}" height="${s}" viewBox="0 0 24 24" fill="none" stroke="${color}" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><rect x="3" y="4" width="18" height="18" rx="3"/><path d="M16 2v4M8 2v4M3 10h18"/></svg>`,
    clipboard: `<svg width="${s}" height="${s}" viewBox="0 0 24 24" fill="none" stroke="${color}" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><rect x="8" y="2" width="8" height="4" rx="1"/><path d="M16 4h2a2 2 0 0 1 2 2v14a2 2 0 0 1-2 2H6a2 2 0 0 1-2-2V6a2 2 0 0 1 2-2h2"/><path d="M9 12h6M9 16h4"/></svg>`,
    shop: `<svg width="${s}" height="${s}" viewBox="0 0 24 24" fill="none" stroke="${color}" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M6 2 3 6v14a2 2 0 0 0 2 2h14a2 2 0 0 0 2-2V6l-3-4Z"/><path d="M3 6h18"/><path d="M16 10a4 4 0 0 1-8 0"/></svg>`,
    users: `<svg width="${s}" height="${s}" viewBox="0 0 24 24" fill="none" stroke="${color}" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M16 21v-2a4 4 0 0 0-4-4H6a4 4 0 0 0-4 4v2"/><circle cx="9" cy="7" r="4"/><path d="M22 21v-2a4 4 0 0 0-3-3.87"/><path d="M16 3.13a4 4 0 0 1 0 7.75"/></svg>`,
    news: `<svg width="${s}" height="${s}" viewBox="0 0 24 24" fill="none" stroke="${color}" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M4 22h16a2 2 0 0 0 2-2V4a2 2 0 0 0-2-2H8a2 2 0 0 0-2 2v16a2 2 0 0 1-2 2Zm0 0a2 2 0 0 1-2-2v-9c0-1.1.9-2 2-2h2"/><path d="M10 6h8M10 10h8M10 14h4"/></svg>`,
    book: `<svg width="${s}" height="${s}" viewBox="0 0 24 24" fill="none" stroke="${color}" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M2 3h6a4 4 0 0 1 4 4v14a3 3 0 0 0-3-3H2z"/><path d="M22 3h-6a4 4 0 0 0-4 4v14a3 3 0 0 1 3-3h7z"/></svg>`,
    message: `<svg width="${s}" height="${s}" viewBox="0 0 24 24" fill="none" stroke="${color}" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M21 15a2 2 0 0 1-2 2H7l-4 4V5a2 2 0 0 1 2-2h14a2 2 0 0 1 2 2z"/></svg>`,
    award: `<svg width="${s}" height="${s}" viewBox="0 0 24 24" fill="none" stroke="${color}" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><circle cx="12" cy="8" r="6"/><path d="M15.477 12.89 17 22l-5-3-5 3 1.523-9.11"/></svg>`,
    settings: `<svg width="${s}" height="${s}" viewBox="0 0 24 24" fill="none" stroke="${color}" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><circle cx="12" cy="12" r="3"/><path d="M19.4 15a1.65 1.65 0 0 0 .33 1.82l.06.06a2 2 0 0 1-2.83 2.83l-.06-.06a1.65 1.65 0 0 0-1.82-.33 1.65 1.65 0 0 0-1 1.51V21a2 2 0 0 1-4 0v-.09A1.65 1.65 0 0 0 9 19.4a1.65 1.65 0 0 0-1.82.33l-.06.06a2 2 0 0 1-2.83-2.83l.06-.06a1.65 1.65 0 0 0 .33-1.82 1.65 1.65 0 0 0-1.51-1H3a2 2 0 0 1 0-4h.09A1.65 1.65 0 0 0 4.6 9a1.65 1.65 0 0 0-.33-1.82l-.06-.06a2 2 0 0 1 2.83-2.83l.06.06a1.65 1.65 0 0 0 1.82.33H9a1.65 1.65 0 0 0 1-1.51V3a2 2 0 0 1 4 0v.09a1.65 1.65 0 0 0 1 1.51 1.65 1.65 0 0 0 1.82-.33l.06-.06a2 2 0 0 1 2.83 2.83l-.06.06a1.65 1.65 0 0 0-.33 1.82V9a1.65 1.65 0 0 0 1.51 1H21a2 2 0 0 1 0 4h-.09a1.65 1.65 0 0 0-1.51 1Z"/></svg>`,
    globe: `<svg width="${s}" height="${s}" viewBox="0 0 24 24" fill="none" stroke="${color}" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><circle cx="12" cy="12" r="10"/><path d="M12 2a14.5 14.5 0 0 0 0 20 14.5 14.5 0 0 0 0-20"/><path d="M2 12h20"/></svg>`,
    user: `<svg width="${s}" height="${s}" viewBox="0 0 24 24" fill="none" stroke="${color}" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M20 21v-2a4 4 0 0 0-4-4H8a4 4 0 0 0-4 4v2"/><circle cx="12" cy="7" r="4"/></svg>`,
    clock: `<svg width="${s}" height="${s}" viewBox="0 0 24 24" fill="none" stroke="${color}" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><circle cx="12" cy="12" r="9"/><path d="M12 7v5l3 2"/></svg>`,
    gift: `<svg width="${s}" height="${s}" viewBox="0 0 24 24" fill="none" stroke="#0077E6" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><rect x="3" y="8" width="18" height="4" rx="1"/><path d="M12 8v13"/><path d="M19 12v7a2 2 0 0 1-2 2H7a2 2 0 0 1-2-2v-7"/><path d="M7.5 8a2.5 2.5 0 0 1 0-5A4.8 8 0 0 1 12 8a4.8 8 0 0 1 4.5-5 2.5 2.5 0 0 1 0 5"/></svg>`,
    shirt: `<svg width="${s}" height="${s}" viewBox="0 0 24 24" fill="none" stroke="#0077E6" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M20.38 3.46 16 2a4 4 0 0 1-8 0L3.62 3.46a2 2 0 0 0-1.34 2.23l.58 3.47a1 1 0 0 0 .99.84H6v10c0 1.1.9 2 2 2h8a2 2 0 0 0 2-2V10h2.15a1 1 0 0 0 .99-.84l.58-3.47a2 2 0 0 0-1.34-2.23z"/></svg>`,
    cup: `<svg width="${s}" height="${s}" viewBox="0 0 24 24" fill="none" stroke="#00A859" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M17 8h1a4 4 0 1 1 0 8h-1"/><path d="M3 8h14v9a4 4 0 0 1-4 4H7a4 4 0 0 1-4-4Z"/></svg>`,
    battery: `<svg width="${s}" height="${s}" viewBox="0 0 24 24" fill="none" stroke="#00A859" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><rect x="2" y="7" width="16" height="10" rx="2"/><path d="M22 11v2"/><path d="M10 10l-2 2h4l-2 2"/></svg>`,
    ticket: `<svg width="${s}" height="${s}" viewBox="0 0 24 24" fill="none" stroke="#0077E6" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M2 9a3 3 0 0 1 0 6v2a2 2 0 0 0 2 2h16a2 2 0 0 0 2-2v-2a3 3 0 0 1 0-6V7a2 2 0 0 0-2-2H4a2 2 0 0 0-2 2Z"/></svg>`,
    download: `<svg width="${s}" height="${s}" viewBox="0 0 24 24" fill="none" stroke="${color}" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><path d="M21 15v4a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2v-4"/><polyline points="7 10 12 15 17 10"/><line x1="12" y1="15" x2="12" y2="3"/></svg>`,
    check: `<svg width="${s}" height="${s}" viewBox="0 0 24 24" fill="none" stroke="${color}" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round"><path d="M20 6 9 17l-5-5"/></svg>`,
    x: `<svg width="${s}" height="${s}" viewBox="0 0 24 24" fill="none" stroke="${color}" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round"><path d="M18 6 6 18M6 6l12 12"/></svg>`,
    plus: `<svg width="${s}" height="${s}" viewBox="0 0 24 24" fill="none" stroke="${color}" stroke-width="2.5" stroke-linecap="round"><path d="M12 5v14M5 12h14"/></svg>`,
    logout: `<svg width="${s}" height="${s}" viewBox="0 0 24 24" fill="none" stroke="${color}" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><path d="M9 21H5a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2h4"/><polyline points="16 17 21 12 16 7"/><line x1="21" y1="12" x2="9" y2="12"/></svg>`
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
  setTimeout(() => el.remove(), 3500);
}

async function api(path, opts = {}) {
  const headers = { "Content-Type": "application/json", ...(opts.headers || {}) };
  if (state.token) headers["Authorization"] = "Bearer " + state.token;
  const res = await fetch(path, { ...opts, headers });
  const data = await res.json().catch(() => ({}));
  if (!res.ok) throw new Error(data.error || "Xatolik yuz berdi");
  return data;
}

function openModal(html) {
  document.getElementById("modalBody").innerHTML = html;
  document.getElementById("modalBackdrop").classList.remove("hidden");
}
function closeModal() {
  document.getElementById("modalBackdrop").classList.add("hidden");
}

function badge(status) {
  const map = {
    open: ["Qabul ochiq", "badge-green"],
    completed: ["Yakunlangan", "badge-blue"],
    closed: ["Yopilgan", "badge-gray"],
    pending: ["Kutilmoqda", "badge-gold"],
    approved: ["Tasdiqlangan", "badge-green"],
    delivered: ["Topshirildi", "badge-blue"],
    rejected: ["Rad etilgan", "badge-red"],
    active: ["Faol", "badge-green"],
    blocked: ["Bloklangan", "badge-red"],
    new: ["Yangi", "badge-gold"],
    replied: ["Javob berilgan", "badge-green"],
    valid: ["Haqiqiy", "badge-green"],
    revoked: ["Bekor qilingan", "badge-red"]
  };
  const [text, cls] = map[status] || [status, "badge-gray"];
  return `<span class="badge ${cls}">${esc(text)}</span>`;
}

function renderLogin() {
  document.getElementById("adminRoot").innerHTML = `
    <div class="login-shell">
      <div class="login-card">
        <div class="logo-box"><img src="assets/urdu-logo.jpg" alt="UrDU Yoshlar Ittifoqi" /></div>
        <h2 style="margin-bottom:4px;">Admin Boshqaruv Paneli</h2>
        <p style="color:var(--muted);font-size:0.9rem;margin-bottom:20px;">UrDU Yoshlar Ittifoqi — Volontyorlar platformasi</p>
        <form onsubmit="adminLogin(event)">
          <div class="form-group">
            <label>Administrator Email</label>
            <input class="input" type="email" id="aEmail" required placeholder="admin@urdu.uz" />
          </div>
          <div class="form-group">
            <label>Parol</label>
            <input class="input" type="password" id="aPass" required placeholder="••••••" />
          </div>
          <button class="btn btn-primary" type="submit" style="width:100%;padding:11px;">Kirish</button>
        </form>
      </div>
    </div>
  `;
}

async function adminLogin(e) {
  e.preventDefault();
  try {
    const res = await api("/api/auth/login", {
      method: "POST",
      body: JSON.stringify({
        email: document.getElementById("aEmail").value,
        password: document.getElementById("aPass").value,
        adminOnly: true
      })
    });
    state.token = res.token;
    state.admin = res.user;
    localStorage.setItem("urdu_admin_token", res.token);
    toast("Admin paneliga xush kelibsiz!");
    await loadTabData("dashboard");
  } catch (err) {
    toast(err.message, true);
  }
}

function adminLogout() {
  closeAdminMenu(false);
  state.token = "";
  state.admin = null;
  localStorage.removeItem("urdu_admin_token");
  renderLogin();
}

async function loadTabData(tab) {
  const fromMobileMenu = document.body.classList.contains("admin-menu-open");
  state.tab = tab;
  try {
    if (tab === "dashboard") {
      state.dashboard = await api("/api/admin/dashboard");
    } else if (tab === "events") {
      [state.events, state.settings] = await Promise.all([api("/api/admin/events"), api("/api/admin/settings")]);
    } else if (tab === "applications") {
      state.applications = await api("/api/admin/applications");
    } else if (tab === "users") {
      [state.users, state.settings] = await Promise.all([api("/api/admin/users"), api("/api/admin/settings")]);
    } else if (tab === "news") {
      state.news = await api("/api/admin/news");
    } else if (tab === "resources") {
      state.resources = await api("/api/admin/resources");
    } else if (tab === "messages") {
      state.messages = await api("/api/admin/messages");
    } else if (tab === "certificates") {
      [state.certificates, state.users] = await Promise.all([api("/api/admin/certificates"), api("/api/admin/users")]);
    } else if (tab === "market") {
      [state.marketItems, state.orders] = await Promise.all([api("/api/admin/market"), api("/api/admin/orders")]);
    } else if (tab === "settings") {
      [state.settings, state.logs] = await Promise.all([api("/api/admin/settings"), api("/api/admin/logs")]);
    }
    renderApp();
    if (fromMobileMenu) {
      window.scrollTo(0, 0);
      document.querySelector(".topbar-heading h2")?.focus();
    }
  } catch (err) {
    toast(err.message, true);
    if (err.message.includes("kirishingiz") || err.message.includes("huquqi")) adminLogout();
  }
}

function renderDashboardTab() {
  const d = state.dashboard || { kpis: {}, facultyStats: [], recentLogs: [], pendingApps: [] };
  const k = d.kpis || {};
  const maxHours = Math.max(1, ...(d.facultyStats || []).map(x => x.hours || 0));

  return `
    <div class="kpi-grid">
      <div class="kpi-card"><div class="kpi-label">Talaba-volontyorlar</div><div class="kpi-val">${k.studentsCount || 0}</div><div class="kpi-sub">UrDU faol talabalari</div></div>
      <div class="kpi-card"><div class="kpi-label">Jami tadbirlar</div><div class="kpi-val">${k.eventsCount || 0}</div><div class="kpi-sub">${k.openEventsCount || 0} ta qabul ochiq</div></div>
      <div class="kpi-card"><div class="kpi-label">Kutilayotgan arizalar</div><div class="kpi-val" style="color:#b45309;">${k.pendingAppsCount || 0}</div><div class="kpi-sub">Ko'rib chiqish kerak</div></div>
      <div class="kpi-card"><div class="kpi-label">Jami ezgu soatlar</div><div class="kpi-val">${k.totalHours || 0}</div><div class="kpi-sub" style="display:flex;align-items:center;gap:5px;">${uiIcon("coin", 14)} ${k.totalCoins || 0} Coin tarqatilgan</div></div>
      <div class="kpi-card"><div class="kpi-label">Berilgan sertifikatlar</div><div class="kpi-val">${k.certificatesCount || 0}</div><div class="kpi-sub">QR-kod bilan tasdiqlangan</div></div>
    </div>

    <div class="grid-2">
      <div class="panel">
        <div class="panel-head">
          <h3>Yangi arizalar (tezkor ko'rib chiqish)</h3>
          <button class="btn btn-outline btn-sm" onclick="loadTabData('applications')">Barchasi →</button>
        </div>
        ${(d.pendingApps || []).length ? `
          <div style="display:grid;gap:10px;">
            ${d.pendingApps.map(a => `
              <div style="border:1px solid var(--border);border-radius:10px;padding:12px;display:flex;justify-content:space-between;align-items:center;gap:10px;flex-wrap:wrap;">
                <div>
                  <strong>${esc(a.studentName)}</strong> <span style="font-size:0.8rem;color:var(--muted);">(${esc(a.faculty)})</span>
                  <div style="font-size:0.85rem;color:var(--blue);">${esc(a.eventTitle)}</div>
                </div>
                <div style="display:flex;gap:6px;">
                  <button class="btn btn-primary btn-sm" onclick="quickAppStatus('${esc(a.id)}','approved')">Tasdiqlash</button>
                  <button class="btn btn-danger btn-sm" onclick="quickAppStatus('${esc(a.id)}','rejected')">Rad etish</button>
                </div>
              </div>
            `).join("")}
          </div>
        ` : `<p style="color:var(--muted);">Kutilayotgan yangi arizalar yo'q.</p>`}
      </div>

      <div class="panel">
        <div class="panel-head"><h3>Fakultetlar faolligi (soatlar)</h3></div>
        ${(d.facultyStats || []).map(f => `
          <div class="bar-row">
            <div class="bar-top"><span>${esc(f.faculty)} (${f.count} talaba)</span><span>${f.hours} soat</span></div>
            <div class="bar-track"><div class="bar-fill" style="width:${Math.round((f.hours / maxHours) * 100)}%"></div></div>
          </div>
        `).join("")}
      </div>
    </div>

    <div class="panel">
      <div class="panel-head"><h3>So'nggi tizim harakatlari</h3></div>
      <div class="table-wrap">
        <table>
          <thead><tr><th>Vaqt</th><th>Foydalanuvchi</th><th>Harakat</th><th>Tafsilot</th></tr></thead>
          <tbody>
            ${(d.recentLogs || []).map(l => `
              <tr>
                <td style="white-space:nowrap;">${esc((l.createdAt || "").slice(0, 16).replace("T", " "))}</td>
                <td><strong>${esc(l.actorName)}</strong></td>
                <td>${esc(l.action)}</td>
                <td style="color:var(--muted);">${esc(l.detail)}</td>
              </tr>
            `).join("")}
          </tbody>
        </table>
      </div>
    </div>
  `;
}

async function quickAppStatus(id, status) {
  try {
    await api("/api/admin/applications/" + id, { method: "PUT", body: JSON.stringify({ status }) });
    toast("Ariza holati yangilandi!");
    loadTabData(state.tab);
  } catch (err) { toast(err.message, true); }
}

function renderEventsTab() {
  return `
    <div class="panel">
      <div class="panel-head">
        <h3>Tadbirlar va loyihalar (${state.events.length})</h3>
        <button class="btn btn-primary" onclick="showEventModal()">+ Yangi tadbir yaratish</button>
      </div>
      <div class="table-wrap">
        <table>
          <thead><tr><th>Sarlavha</th><th>Kategoriya / Format</th><th>Sana va joy</th><th>O'rinlar</th><th>Mukofot</th><th>Holat</th><th>Amallar</th></tr></thead>
          <tbody>
            ${state.events.map(ev => `
              <tr>
                <td><strong>${esc(ev.title)}</strong><br/><span style="font-size:0.78rem;color:var(--muted);">${esc(ev.faculty)}</span></td>
                <td>${esc(ev.category)}<br/><span class="badge badge-gray">${esc(ev.format)}</span></td>
                <td>${esc(ev.date)} ${esc(ev.time)}<br/><span style="font-size:0.78rem;color:var(--muted);">${esc(ev.location)}</span></td>
                <td>${ev.registeredCount || 0} / ${ev.capacity}</td>
                <td>+${ev.hours} soat<br/><span style="display:inline-flex;align-items:center;gap:4px;">${uiIcon("coin", 14)} +${ev.coins}</span></td>
                <td>${badge(ev.status)}</td>
                <td style="white-space:nowrap;display:flex;gap:6px;flex-wrap:wrap;">
                  <button class="btn btn-outline btn-sm" onclick="showEventModal('${esc(ev.id)}')">Tahrirlash</button>
                  ${ev.status === "open" ? `<button class="btn btn-blue btn-sm" onclick="completeEvent('${esc(ev.id)}')">Yakunlash</button>` : ""}
                  <button class="btn btn-danger btn-sm" onclick="deleteEvent('${esc(ev.id)}')">O'chirish</button>
                </td>
              </tr>
            `).join("")}
          </tbody>
        </table>
      </div>
    </div>
  `;
}

function showEventModal(id = null) {
  const ev = id ? state.events.find(e => e.id === id) : {};
  const faculties = ["Barcha fakultetlar", ...(state.settings.faculties || [])];
  openModal(`
    <h2 style="margin-bottom:14px;">${id ? "Tadbirni tahrirlash" : "Yangi tadbir yaratish"}</h2>
    <form onsubmit="saveEvent(event, '${esc(id || "")}')">
      <div class="form-group"><label>Tadbir nomi</label><input class="input" id="eTitle" value="${esc(ev.title || "")}" required /></div>
      <div class="form-grid-2">
        <div class="form-group"><label>Kategoriya</label>
          <select class="select" id="eCat">${["Ekologiya","Ta'lim","Xayriya","IT va Media","Madaniyat","Sport"].map(c => `<option ${ev.category===c?"selected":""}>${c}</option>`).join("")}</select>
        </div>
        <div class="form-group"><label>Format</label>
          <select class="select" id="eFmt">${["Oflayn","Onlayn"].map(c => `<option ${ev.format===c?"selected":""}>${c}</option>`).join("")}</select>
        </div>
        <div class="form-group"><label>Sana</label><input class="input" type="date" id="eDate" value="${esc(ev.date || "2026-12-30")}" required /></div>
        <div class="form-group"><label>Vaqt</label><input class="input" id="eTime" value="${esc(ev.time || "10:00")}" required /></div>
        <div class="form-group"><label>Joylashuv</label><input class="input" id="eLoc" value="${esc(ev.location || "UrDU Bosh bino")}" required /></div>
        <div class="form-group"><label>Fakultet qamrovi</label>
          <select class="select" id="eFac">${faculties.map(f => `<option ${ev.faculty===f?"selected":""}>${esc(f)}</option>`).join("")}</select>
        </div>
        <div class="form-group"><label>O'rinlar soni</label><input class="input" type="number" id="eCap" value="${ev.capacity || 30}" required /></div>
        <div class="form-group"><label>Holat</label>
          <select class="select" id="eStatus">
            <option value="open" ${ev.status==="open"?"selected":""}>Qabul ochiq</option>
            <option value="closed" ${ev.status==="closed"?"selected":""}>Yopilgan</option>
            <option value="completed" ${ev.status==="completed"?"selected":""}>Yakunlangan</option>
          </select>
        </div>
        <div class="form-group"><label>Ezgu soat</label><input class="input" type="number" id="eHours" value="${ev.hours || 4}" required /></div>
        <div class="form-group"><label>UrDU Coin</label><input class="input" type="number" id="eCoins" value="${ev.coins || 40}" required /></div>
      </div>
      <div class="form-group"><label>Imtiyozlar (vergul bilan)</label><input class="input" id="eBen" value="${esc((ev.benefits || ["Sertifikat","Coin"]).join(", "))}" /></div>
      <div class="form-group"><label>Tashkilotchi</label><input class="input" id="eOrg" value="${esc(ev.organizer || "UrDU Yoshlar Ittifoqi")}" /></div>
      <div class="form-group"><label>Batafsil tavsif</label><textarea class="textarea" id="eDesc">${esc(ev.description || "")}</textarea></div>
      <button class="btn btn-primary" type="submit" style="width:100%;">Saqlash</button>
    </form>
  `);
}

async function saveEvent(e, id) {
  e.preventDefault();
  const body = {
    title: document.getElementById("eTitle").value,
    category: document.getElementById("eCat").value,
    format: document.getElementById("eFmt").value,
    date: document.getElementById("eDate").value,
    time: document.getElementById("eTime").value,
    location: document.getElementById("eLoc").value,
    faculty: document.getElementById("eFac").value,
    capacity: Number(document.getElementById("eCap").value),
    status: document.getElementById("eStatus").value,
    hours: Number(document.getElementById("eHours").value),
    coins: Number(document.getElementById("eCoins").value),
    benefits: document.getElementById("eBen").value,
    organizer: document.getElementById("eOrg").value,
    description: document.getElementById("eDesc").value
  };
  try {
    if (id) await api("/api/admin/events/" + id, { method: "PUT", body: JSON.stringify(body) });
    else await api("/api/admin/events", { method: "POST", body: JSON.stringify(body) });
    closeModal();
    toast("Tadbir saqlandi!");
    loadTabData("events");
  } catch (err) { toast(err.message, true); }
}

async function completeEvent(id) {
  if (!confirm("Tadbirni yakunlaysizmi? Tasdiqlangan barcha talabalarga soat, Coin va sertifikat beriladi.")) return;
  try {
    const res = await api(`/api/admin/events/${id}/complete`, { method: "POST", body: "{}" });
    toast(`Tadbir yakunlandi! ${res.rewardedCount} ta talaba taqdirlandi.`);
    loadTabData("events");
  } catch (err) { toast(err.message, true); }
}

async function deleteEvent(id) {
  if (!confirm("Tadbirni o'chirishni tasdiqlaysizmi?")) return;
  try {
    await api("/api/admin/events/" + id, { method: "DELETE" });
    toast("Tadbir o'chirildi.");
    loadTabData("events");
  } catch (err) { toast(err.message, true); }
}

function renderApplicationsTab() {
  const list = state.applications.filter(a => state.appFilter === "all" || a.status === state.appFilter);
  return `
    <div class="panel">
      <div class="panel-head">
        <h3>Talabalar arizalari (${list.length})</h3>
        <select class="select" style="width:200px;" onchange="state.appFilter=this.value;renderApp();">
          <option value="all" ${state.appFilter==="all"?"selected":""}>Barcha holatlar</option>
          <option value="pending" ${state.appFilter==="pending"?"selected":""}>Kutilmoqda</option>
          <option value="approved" ${state.appFilter==="approved"?"selected":""}>Tasdiqlangan</option>
          <option value="completed" ${state.appFilter==="completed"?"selected":""}>Yakunlangan</option>
          <option value="rejected" ${state.appFilter==="rejected"?"selected":""}>Rad etilgan</option>
        </select>
      </div>
      <div class="table-wrap">
        <table>
          <thead><tr><th>Talaba</th><th>Tadbir</th><th>Izoh</th><th>Holat</th><th>Amallar</th></tr></thead>
          <tbody>
            ${list.map(a => `
              <tr>
                <td><strong>${esc(a.student ? a.student.fullName : "Noma'lum")}</strong><br/><span style="font-size:0.78rem;color:var(--muted);">${esc(a.student ? a.student.faculty : "")}</span></td>
                <td>${esc(a.event ? a.event.title : "Tadbir")}<br/><span style="font-size:0.78rem;color:var(--muted);">Sana: ${esc((a.createdAt||"").slice(0,10))}</span></td>
                <td style="max-width:260px;">${esc(a.note || "—")}${a.adminComment ? `<div style="font-size:0.78rem;color:var(--blue);margin-top:4px;">Admin: ${esc(a.adminComment)}</div>` : ""}</td>
                <td>${badge(a.status)}</td>
                <td style="white-space:nowrap;">
                  <button class="btn btn-outline btn-sm" onclick="openAppActionModal('${esc(a.id)}')">Ko'rib chiqish</button>
                </td>
              </tr>
            `).join("")}
          </tbody>
        </table>
      </div>
    </div>
  `;
}

function openAppActionModal(id) {
  const a = state.applications.find(x => x.id === id);
  if (!a) return;
  openModal(`
    <h3 style="margin-bottom:8px;">Arizani ko'rib chiqish</h3>
    <p><strong>Talaba:</strong> ${esc(a.student ? a.student.fullName : "")}</p>
    <p style="margin-bottom:14px;"><strong>Tadbir:</strong> ${esc(a.event ? a.event.title : "")}</p>
    <form onsubmit="saveAppStatus(event, '${esc(id)}')">
      <div class="form-group"><label>Holat</label>
        <select class="select" id="appSt">
          <option value="pending" ${a.status==="pending"?"selected":""}>Kutilmoqda</option>
          <option value="approved" ${a.status==="approved"?"selected":""}>Tasdiqlangan</option>
          <option value="completed" ${a.status==="completed"?"selected":""}>Yakunlangan (+Soat/Coin & Sertifikat)</option>
          <option value="rejected" ${a.status==="rejected"?"selected":""}>Rad etilgan</option>
        </select>
      </div>
      <div class="form-group"><label>Talabaga izoh</label><textarea class="textarea" id="appCmt">${esc(a.adminComment || "")}</textarea></div>
      <button class="btn btn-primary" type="submit" style="width:100%;">Saqlash</button>
    </form>
  `);
}

async function saveAppStatus(e, id) {
  e.preventDefault();
  try {
    await api("/api/admin/applications/" + id, {
      method: "PUT",
      body: JSON.stringify({
        status: document.getElementById("appSt").value,
        adminComment: document.getElementById("appCmt").value
      })
    });
    closeModal();
    toast("Ariza yangilandi!");
    loadTabData("applications");
  } catch (err) { toast(err.message, true); }
}

function renderUsersTab() {
  const q = state.userSearch.toLowerCase();
  const list = state.users.filter(u =>
    !q || u.fullName.toLowerCase().includes(q) || u.email.toLowerCase().includes(q) || (u.faculty || "").toLowerCase().includes(q)
  );
  return `
    <div class="panel">
      <div class="panel-head">
        <h3>Talaba-volontyorlar bazasi (${list.length})</h3>
        <div style="display:flex;gap:10px;flex-wrap:wrap;">
          <input class="input" id="uSearch" style="width:240px;" placeholder="Qidirish..." value="${esc(state.userSearch)}" oninput="updateUserSearch(this.value)" />
          <button class="btn btn-blue" onclick="exportCsv()">${uiIcon("download", 15)} CSV yuklab olish</button>
        </div>
      </div>
      <div class="table-wrap">
        <table>
          <thead><tr><th>№</th><th>F.I.Sh. / Email</th><th>Fakultet / Kurs</th><th>Rol</th><th>Faollik</th><th>Holat</th><th>Amallar</th></tr></thead>
          <tbody>
            ${list.map((u, i) => `
              <tr>
                <td><strong>${i + 1}</strong></td>
                <td>
                  <div style="display:flex;align-items:center;gap:10px;">
                    ${u.avatarUrl ? `<img src="${esc(u.avatarUrl)}" alt="" style="width:36px;height:36px;border-radius:50%;object-fit:cover;border:1px solid var(--border);flex-shrink:0;"/>` : ""}
                    <div><strong>${esc(u.fullName)}</strong><br/><span style="font-size:0.78rem;color:var(--muted);">${esc(u.email)} • ${esc(u.studentId)}</span></div>
                  </div>
                </td>
                <td>${esc(u.faculty)}<br/><span style="font-size:0.78rem;color:var(--muted);">${esc(u.course)}</span></td>
                <td><span class="badge ${u.role==="student"?"badge-blue":"badge-gold"}">${esc(u.role)}</span></td>
                <td style="display:flex;align-items:center;gap:10px;white-space:nowrap;">
                  <span style="display:inline-flex;align-items:center;gap:4px;">${uiIcon("clock", 14, "#008647")} ${u.hours} soat</span>
                  <span style="display:inline-flex;align-items:center;gap:4px;">${uiIcon("coin", 14)} ${u.coins}</span>
                </td>
                <td>${badge(u.status)}</td>
                <td style="white-space:nowrap;display:flex;gap:6px;flex-wrap:wrap;">
                  <button class="btn btn-gold btn-sm" onclick="openRewardModal('${esc(u.id)}','${esc(u.fullName)}')">+ Rag'bat</button>
                  ${u.role !== "superadmin" && (!state.admin || u.id !== state.admin.id)
                    ? `<button class="btn btn-outline btn-sm" onclick="toggleBlock('${esc(u.id)}','${u.status==="active"?"blocked":"active"}')">${u.status==="active"?"Bloklash":"Faollashtirish"}</button>`
                    : `<span class="badge badge-gray">Himoyalangan</span>`}
                </td>
              </tr>
            `).join("")}
          </tbody>
        </table>
      </div>
    </div>
  `;
}

async function exportCsv() {
  try {
    const res = await fetch("/api/admin/users/export", {
      headers: { "Authorization": "Bearer " + state.token }
    });
    if (!res.ok) throw new Error("CSV yuklab olishda xatolik");
    const blob = await res.blob();
    const url = URL.createObjectURL(blob);
    const a = document.createElement("a");
    a.href = url;
    a.download = "urdu-volontyorlar.csv";
    document.body.appendChild(a);
    a.click();
    a.remove();
    URL.revokeObjectURL(url);
  } catch (err) { toast(err.message, true); }
}

function updateUserSearch(val) {
  state.userSearch = val;
  const pos = document.getElementById("uSearch")?.selectionStart ?? val.length;
  renderApp();
  const el = document.getElementById("uSearch");
  if (el) { el.focus(); el.setSelectionRange(pos, pos); }
}

function openRewardModal(id, name) {
  openModal(`
    <h3 style="margin-bottom:6px;">Volontyorni rag'batlantirish</h3>
    <p style="color:var(--muted);margin-bottom:14px;">${esc(name)}</p>
    <form onsubmit="submitReward(event, '${esc(id)}')">
      <div class="form-grid-2">
        <div class="form-group"><label>Qo'shiladigan soat</label><input class="input" type="number" id="rwHours" value="4" required /></div>
        <div class="form-group"><label>Qo'shiladigan Coin</label><input class="input" type="number" id="rwCoins" value="50" required /></div>
      </div>
      <div class="form-group"><label>Sabab</label><input class="input" id="rwReason" value="Faol tashabbuskorlik uchun" required /></div>
      <button class="btn btn-primary" type="submit" style="width:100%;">Hisobga qo'shish</button>
    </form>
  `);
}

async function submitReward(e, id) {
  e.preventDefault();
  try {
    await api(`/api/admin/users/${id}/reward`, {
      method: "POST",
      body: JSON.stringify({
        hours: Number(document.getElementById("rwHours").value),
        coins: Number(document.getElementById("rwCoins").value),
        reason: document.getElementById("rwReason").value
      })
    });
    closeModal();
    toast("Soat va Coinlar muvaffaqiyatli qo'shildi!");
    loadTabData("users");
  } catch (err) { toast(err.message, true); }
}

async function toggleBlock(id, newStatus) {
  try {
    await api("/api/admin/users/" + id, { method: "PUT", body: JSON.stringify({ status: newStatus }) });
    toast("Foydalanuvchi holati o'zgartirildi.");
    loadTabData("users");
  } catch (err) { toast(err.message, true); }
}

function renderNewsTab() {
  return `
    <div class="panel">
      <div class="panel-head">
        <h3>Yangiliklar (${state.news.length})</h3>
        <button class="btn btn-primary" onclick="showNewsModal()">+ Yangilik qo'shish</button>
      </div>
      <div class="table-wrap">
        <table>
          <thead><tr><th>Sarlavha</th><th>Rasmlar</th><th>Kategoriya</th><th>Sana</th><th>Holat</th><th>Amallar</th></tr></thead>
          <tbody>
            ${state.news.map(n => {
              const imgs = Array.isArray(n.images) ? n.images : [];
              return `
                <tr>
                  <td><strong>${esc(n.title)}</strong></td>
                  <td>
                    ${imgs.length
                      ? `<div style="display:flex;align-items:center;gap:8px;"><img src="${esc(imgs[0])}" style="width:42px;height:42px;border-radius:8px;object-fit:cover;border:1px solid var(--border);"/><span class="badge badge-blue">${imgs.length} ta rasm</span></div>`
                      : `<span style="color:var(--muted);font-size:0.82rem;">Rasm yo'q</span>`}
                  </td>
                  <td>${esc(n.category)}</td>
                  <td>${esc((n.createdAt || "").slice(0, 10))}</td>
                  <td>${badge(n.published ? "active" : "closed")}</td>
                  <td style="white-space:nowrap;">
                    <button class="btn btn-outline btn-sm" onclick="showNewsModal('${esc(n.id)}')">Tahrirlash</button>
                    <button class="btn btn-danger btn-sm" onclick="deleteNews('${esc(n.id)}')">O'chirish</button>
                  </td>
                </tr>
              `;
            }).join("")}
          </tbody>
        </table>
      </div>
    </div>
  `;
}

let newsModalImages = [];

function resizeNewsImage(file) {
  return new Promise((resolve, reject) => {
    const reader = new FileReader();
    reader.onerror = () => reject(new Error("Faylni o'qib bo'lmadi"));
    reader.onload = () => {
      const img = new Image();
      img.onerror = () => reject(new Error("Rasm formati noto'g'ri"));
      img.onload = () => {
        const maxSide = 1400;
        let w = img.width, h = img.height;
        if (w > maxSide || h > maxSide) {
          const s = Math.min(maxSide / w, maxSide / h);
          w = Math.round(w * s);
          h = Math.round(h * s);
        }
        const canvas = document.createElement("canvas");
        canvas.width = w;
        canvas.height = h;
        canvas.getContext("2d").drawImage(img, 0, 0, w, h);
        resolve(canvas.toDataURL("image/jpeg", 0.88));
      };
      img.src = reader.result;
    };
    reader.readAsDataURL(file);
  });
}

function renderNewsImagesPreview() {
  const box = document.getElementById("newsImgsPreview");
  if (!box) return;
  if (!newsModalImages.length) {
    box.innerHTML = `<span style="font-size:0.82rem;color:var(--muted);">Hali rasm yuklanmagan. Bir vaqtda bir nechta rasm tanlashingiz mumkin.</span>`;
    return;
  }
  box.innerHTML = newsModalImages.map((url, idx) => `
    <div class="news-img-tile">
      <img src="${esc(url)}" alt=""/>
      <button type="button" class="news-img-del" title="Olib tashlash" onclick="removeNewsModalImage(${idx})">&times;</button>
    </div>
  `).join("");
}

function removeNewsModalImage(idx) {
  newsModalImages.splice(idx, 1);
  renderNewsImagesPreview();
}

async function uploadNewsImages(input) {
  const files = Array.from(input.files || []);
  if (!files.length) return;
  const st = document.getElementById("newsImgsStatus");
  const submitBtn = document.getElementById("newsSaveBtn");
  if (submitBtn) submitBtn.disabled = true;
  let uploaded = 0;
  for (let i = 0; i < files.length; i++) {
    st.textContent = `Yuklanmoqda: ${i + 1} / ${files.length}...`;
    try {
      const b64 = await resizeNewsImage(files[i]);
      const res = await api("/api/upload", {
        method: "POST",
        body: JSON.stringify({ base64Data: b64, fileName: files[i].name, requireFace: false })
      });
      newsModalImages.push(res.url);
      uploaded++;
      renderNewsImagesPreview();
    } catch (err) {
      toast(`${files[i].name}: ${err.message}`, true);
    }
  }
  st.textContent = uploaded ? `${uploaded} ta rasm yuklandi (jami: ${newsModalImages.length} ta)` : "Yuklashda xatolik";
  input.value = "";
  if (submitBtn) submitBtn.disabled = false;
}

function showNewsModal(id = null) {
  const n = id ? state.news.find(x => x.id === id) : {};
  newsModalImages = Array.isArray(n.images) ? [...n.images] : [];
  openModal(`
    <h3 style="margin-bottom:12px;">${id ? "Yangilikni tahrirlash" : "Yangi yangilik"}</h3>
    <form onsubmit="saveNews(event, '${esc(id || "")}')">
      <div class="form-group"><label>Sarlavha</label><input class="input" id="nTitle" value="${esc(n.title || "")}" required /></div>
      <div class="form-group"><label>Kategoriya</label><input class="input" id="nCat" value="${esc(n.category || "Yangilik")}" required /></div>
      <div class="form-group">
        <label>Yangilik rasmlari (bir nechta rasm yuklash mumkin)</label>
        <input type="file" id="nImagesInput" accept="image/jpeg,image/png,image/webp" multiple onchange="uploadNewsImages(this)" />
        <div id="newsImgsStatus" style="font-size:0.8rem;color:var(--blue);margin-top:4px;"></div>
        <div id="newsImgsPreview" class="news-imgs-grid"></div>
      </div>
      <div class="form-group"><label>Qisqacha mazmun</label><textarea class="textarea" id="nSum">${esc(n.summary || "")}</textarea></div>
      <div class="form-group"><label>To'liq matn</label><textarea class="textarea" id="nBody" style="min-height:130px;">${esc(n.body || "")}</textarea></div>
      <button class="btn btn-primary" id="newsSaveBtn" type="submit" style="width:100%;">Saqlash</button>
    </form>
  `);
  renderNewsImagesPreview();
}

async function saveNews(e, id) {
  e.preventDefault();
  const body = {
    title: document.getElementById("nTitle").value,
    category: document.getElementById("nCat").value,
    images: newsModalImages,
    summary: document.getElementById("nSum").value,
    body: document.getElementById("nBody").value,
    published: true
  };
  try {
    if (id) await api("/api/admin/news/" + id, { method: "PUT", body: JSON.stringify(body) });
    else await api("/api/admin/news", { method: "POST", body: JSON.stringify(body) });
    closeModal();
    toast("Yangilik saqlandi!");
    loadTabData("news");
  } catch (err) { toast(err.message, true); }
}

async function deleteNews(id) {
  try { await api("/api/admin/news/" + id, { method: "DELETE" }); toast("O'chirildi"); loadTabData("news"); }
  catch (err) { toast(err.message, true); }
}

function renderResourcesTab() {
  return `
    <div class="panel">
      <div class="panel-head">
        <h3>Qo'llanmalar va Nizomlar (${state.resources.length})</h3>
        <button class="btn btn-primary" onclick="showResModal()">+ Qo'llanma qo'shish</button>
      </div>
      <div style="display:grid;gap:12px;">
        ${state.resources.map(r => `
          <div style="border:1px solid var(--border);border-radius:12px;padding:14px;display:flex;justify-content:space-between;gap:12px;">
            <div>
              <span class="badge badge-blue">${esc(r.category)}</span>
              <h4 style="margin:6px 0;">${esc(r.title)}</h4>
              <p style="font-size:0.86rem;color:var(--muted);white-space:pre-line;">${esc(r.content)}</p>
            </div>
            <div><button class="btn btn-danger btn-sm" onclick="deleteRes('${esc(r.id)}')">O'chirish</button></div>
          </div>
        `).join("")}
      </div>
    </div>
  `;
}

function showResModal() {
  openModal(`
    <h3 style="margin-bottom:12px;">Yangi qo'llanma qo'shish</h3>
    <form onsubmit="saveRes(event)">
      <div class="form-group"><label>Sarlavha</label><input class="input" id="rTitle" required /></div>
      <div class="form-grid-2">
        <div class="form-group"><label>Kategoriya</label><input class="input" id="rCat" value="Qo'llanma" /></div>
        <div class="form-group"><label>O'qish vaqti</label><input class="input" id="rTime" value="3 daqiqa" /></div>
      </div>
      <div class="form-group"><label>Matn</label><textarea class="textarea" id="rCont" required></textarea></div>
      <button class="btn btn-primary" type="submit" style="width:100%;">Qo'shish</button>
    </form>
  `);
}

async function saveRes(e) {
  e.preventDefault();
  try {
    await api("/api/admin/resources", {
      method: "POST",
      body: JSON.stringify({
        title: document.getElementById("rTitle").value,
        category: document.getElementById("rCat").value,
        readTime: document.getElementById("rTime").value,
        content: document.getElementById("rCont").value
      })
    });
    closeModal();
    toast("Qo'llanma qo'shildi!");
    loadTabData("resources");
  } catch (err) { toast(err.message, true); }
}

async function deleteRes(id) {
  try { await api("/api/admin/resources/" + id, { method: "DELETE" }); toast("O'chirildi"); loadTabData("resources"); }
  catch (err) { toast(err.message, true); }
}

function renderMessagesTab() {
  return `
    <div class="panel">
      <div class="panel-head"><h3>Talabalar murojaatlari (${state.messages.length})</h3></div>
      <div style="display:grid;gap:12px;">
        ${state.messages.map(m => `
          <div style="border:1px solid var(--border);border-radius:12px;padding:16px;">
            <div style="display:flex;justify-content:space-between;align-items:center;margin-bottom:8px;">
              <div><strong>${esc(m.subject)}</strong> • <span style="color:var(--muted);font-size:0.86rem;">${esc(m.senderName)} (${esc(m.senderEmail)})</span></div>
              ${badge(m.status)}
            </div>
            <p style="font-size:0.9rem;margin-bottom:10px;">${esc(m.body)}</p>
            ${m.reply ? `<div style="background:#f0fdf4;padding:10px;border-radius:8px;font-size:0.88rem;margin-bottom:10px;"><strong>Javob:</strong> ${esc(m.reply)}</div>` : ""}
            <div style="display:flex;gap:8px;">
              <button class="btn btn-blue btn-sm" onclick="openReplyModal('${esc(m.id)}')">${m.reply ? "Javobni tahrirlash" : "Javob yozish"}</button>
              <button class="btn btn-danger btn-sm" onclick="deleteMsg('${esc(m.id)}')">O'chirish</button>
            </div>
          </div>
        `).join("")}
      </div>
    </div>
  `;
}

function openReplyModal(id) {
  const m = state.messages.find(x => x.id === id);
  openModal(`
    <h3 style="margin-bottom:8px;">Murojaatga javob</h3>
    <p style="color:var(--muted);margin-bottom:12px;">${esc(m.subject)}</p>
    <form onsubmit="submitReply(event, '${esc(id)}')">
      <div class="form-group"><textarea class="textarea" id="mReply" required>${esc(m.reply || "")}</textarea></div>
      <button class="btn btn-primary" type="submit" style="width:100%;">Javobni yuborish</button>
    </form>
  `);
}

async function submitReply(e, id) {
  e.preventDefault();
  try {
    await api(`/api/admin/messages/${id}/reply`, { method: "PUT", body: JSON.stringify({ reply: document.getElementById("mReply").value }) });
    closeModal();
    toast("Javob yuborildi!");
    loadTabData("messages");
  } catch (err) { toast(err.message, true); }
}

async function deleteMsg(id) {
  try { await api("/api/admin/messages/" + id, { method: "DELETE" }); toast("O'chirildi"); loadTabData("messages"); }
  catch (err) { toast(err.message, true); }
}

function renderCertificatesTab() {
  const students = state.users.filter(u => u.role === "student");
  return `
    <div class="panel">
      <div class="panel-head">
        <h3>Raqamli sertifikatlar (${state.certificates.length})</h3>
        <button class="btn btn-primary" onclick="showCertModal()">+ Yangi sertifikat berish</button>
      </div>
      <div class="table-wrap">
        <table>
          <thead><tr><th>Kod</th><th>Talaba</th><th>Tadbir</th><th>Soat</th><th>Sana</th><th>Holat</th><th>Amal</th></tr></thead>
          <tbody>
            ${state.certificates.map(c => `
              <tr>
                <td><strong style="font-family:Consolas,monospace;">${esc(c.code)}</strong></td>
                <td>${esc(c.studentName)}<br/><span style="font-size:0.78rem;color:var(--muted);">${esc(c.faculty)}</span></td>
                <td>${esc(c.eventTitle)}</td>
                <td>${c.hours} soat</td>
                <td>${esc(c.issuedAt)}</td>
                <td>${badge(c.status)}</td>
                <td>
                  <button class="btn btn-outline btn-sm" onclick="toggleCert('${esc(c.id)}','${c.status==="valid"?"revoked":"valid"}')">${c.status==="valid"?"Bekor qilish":"Tiklash"}</button>
                </td>
              </tr>
            `).join("")}
          </tbody>
        </table>
      </div>
    </div>
  `;
}

function showCertModal() {
  const students = state.users.filter(u => u.role === "student");
  openModal(`
    <h3 style="margin-bottom:12px;">Talabaga sertifikat berish</h3>
    <form onsubmit="issueCert(event)">
      <div class="form-group"><label>Talaba</label>
        <select class="select" id="cUser">${students.map(s => `<option value="${esc(s.id)}">${esc(s.fullName)} (${esc(s.faculty)})</option>`).join("")}</select>
      </div>
      <div class="form-group"><label>Tadbir / Loyiha nomi</label><input class="input" id="cTitle" required placeholder="Masalan: UrDU Yoshlar Forumi" /></div>
      <div class="form-group"><label>Ezgu soatlar</label><input class="input" type="number" id="cHours" value="6" required /></div>
      <button class="btn btn-primary" type="submit" style="width:100%;">Sertifikat berish</button>
    </form>
  `);
}

async function issueCert(e) {
  e.preventDefault();
  try {
    await api("/api/admin/certificates", {
      method: "POST",
      body: JSON.stringify({
        userId: document.getElementById("cUser").value,
        eventTitle: document.getElementById("cTitle").value,
        hours: Number(document.getElementById("cHours").value)
      })
    });
    closeModal();
    toast("Sertifikat rasmiylashtirildi!");
    loadTabData("certificates");
  } catch (err) { toast(err.message, true); }
}

async function toggleCert(id, status) {
  try { await api("/api/admin/certificates/" + id, { method: "PUT", body: JSON.stringify({ status }) }); loadTabData("certificates"); }
  catch (err) { toast(err.message, true); }
}

function renderSettingsTab() {
  const s = state.settings || {};
  return `
    <div class="grid-2">
      <div class="panel">
        <h3 style="margin-bottom:14px;">Platforma sozlamalari</h3>
        <form onsubmit="saveSettings(event)">
          <div class="form-group"><label>Sayt sarlavhasi</label><input class="input" id="sTitle" value="${esc(s.siteTitle || "")}" /></div>
          <div class="form-group"><label>Hero sarlavha</label><input class="input" id="sHero" value="${esc(s.heroTitle || "")}" /></div>
          <div class="form-group"><label>Hero tavsif</label><textarea class="textarea" id="sSub">${esc(s.heroSubtitle || "")}</textarea></div>
          <div class="form-grid-2">
            <div class="form-group"><label>Telefon</label><input class="input" id="sPhone" value="${esc(s.contactPhone || "")}" /></div>
            <div class="form-group"><label>Email</label><input class="input" id="sEmail" value="${esc(s.contactEmail || "")}" /></div>
          </div>
          <div class="form-group"><label>Telegram havolasi</label><input class="input" id="sTg" value="${esc(s.telegramUrl || "")}" /></div>
          <div class="form-group"><label>Manzil</label><input class="input" id="sAddr" value="${esc(s.address || "")}" /></div>
          <button class="btn btn-primary" type="submit">Sozlamalarni saqlash</button>
        </form>
      </div>
      <div class="panel">
        <h3 style="margin-bottom:14px;">Audit jurnali (${state.logs.length})</h3>
        <div style="max-height:460px;overflow-y:auto;display:grid;gap:10px;">
          ${state.logs.map(l => `
            <div style="border-bottom:1px solid var(--border);padding-bottom:8px;font-size:0.84rem;">
              <strong>${esc(l.action)}</strong> — <span>${esc(l.actorName)}</span>
              <div style="color:var(--muted);">${esc(l.detail)}</div>
              <div style="color:#94a3b8;font-size:0.75rem;">${esc((l.createdAt || "").slice(0, 19).replace("T", " "))}</div>
            </div>
          `).join("")}
        </div>
      </div>
    </div>
  `;
}

async function saveSettings(e) {
  e.preventDefault();
  try {
    state.settings = await api("/api/admin/settings", {
      method: "PUT",
      body: JSON.stringify({
        siteTitle: document.getElementById("sTitle").value,
        heroTitle: document.getElementById("sHero").value,
        heroSubtitle: document.getElementById("sSub").value,
        contactPhone: document.getElementById("sPhone").value,
        contactEmail: document.getElementById("sEmail").value,
        telegramUrl: document.getElementById("sTg").value,
        address: document.getElementById("sAddr").value
      })
    });
    toast("Sozlamalar saqlandi!");
  } catch (err) { toast(err.message, true); }
}

function renderMarketTab() {
  const pendingOrders = state.orders.filter(o => o.status === "pending").length;
  return `
    <div class="panel">
      <div class="panel-head">
        <div style="display:flex;gap:8px;flex-wrap:wrap;">
          <button class="btn ${state.marketSubTab === "items" ? "btn-primary" : "btn-outline"}" onclick="state.marketSubTab='items';renderApp();">Mahsulotlar (${state.marketItems.length})</button>
          <button class="btn ${state.marketSubTab === "orders" ? "btn-primary" : "btn-outline"}" onclick="state.marketSubTab='orders';renderApp();">Buyurtmalar (${state.orders.length})${pendingOrders ? ` • ${pendingOrders} yangi` : ""}</button>
        </div>
        ${state.marketSubTab === "items" ? `<button class="btn btn-blue" onclick="showMarketItemModal()">+ Yangi mahsulot qo'shish</button>` : ""}
      </div>

      ${state.marketSubTab === "items" ? `
        <div class="table-wrap">
          <table>
            <thead><tr><th>№</th><th>Mahsulot</th><th>Kategoriya</th><th>Narxi</th><th>Ombor</th><th>Holat</th><th>Amallar</th></tr></thead>
            <tbody>
              ${state.marketItems.map((m, i) => `
                <tr>
                  <td><strong>${i + 1}</strong></td>
                  <td>
                    <div style="display:flex;align-items:center;gap:10px;">
                      ${m.imageUrl ? `<img src="${esc(m.imageUrl)}" style="width:40px;height:40px;border-radius:8px;object-fit:cover;"/>` : `<span style="width:40px;height:40px;border-radius:8px;background:#eff6ff;display:inline-flex;align-items:center;justify-content:center;">${uiIcon(marketIconName(m), 22)}</span>`}
                      <div><strong>${esc(m.title)}</strong><br/><span style="font-size:0.78rem;color:var(--muted);">${esc((m.description || "").slice(0, 60))}</span></div>
                    </div>
                  </td>
                  <td>${esc(m.category)}</td>
                  <td><strong style="display:inline-flex;align-items:center;gap:5px;">${uiIcon("coin", 15)} ${m.price} Coin</strong></td>
                  <td>${m.stock} ta</td>
                  <td>${badge(m.active ? "active" : "closed")}</td>
                  <td style="white-space:nowrap;display:flex;gap:6px;flex-wrap:wrap;">
                    <button class="btn btn-outline btn-sm" onclick="showMarketItemModal('${esc(m.id)}')">Tahrirlash</button>
                    <button class="btn btn-danger btn-sm" onclick="deleteMarketItem('${esc(m.id)}')">O'chirish</button>
                  </td>
                </tr>
              `).join("")}
            </tbody>
          </table>
        </div>
      ` : `
        <div class="table-wrap">
          <table>
            <thead><tr><th>Kod</th><th>Talaba</th><th>Mahsulot</th><th>Izoh</th><th>Holat</th><th>Amallar</th></tr></thead>
            <tbody>
              ${state.orders.map(o => `
                <tr>
                  <td><strong style="font-family:Consolas,monospace;">${esc(o.code)}</strong><br/><span style="font-size:0.76rem;color:var(--muted);">${esc((o.createdAt || "").slice(0, 10))}</span></td>
                  <td><strong>${esc(o.studentName)}</strong><br/><span style="font-size:0.78rem;color:var(--muted);">${esc(o.faculty)} • ${esc(o.phone)}</span></td>
                  <td>${esc(o.itemTitle)}<br/><span style="font-size:0.8rem;color:#b45309;font-weight:700;display:inline-flex;align-items:center;gap:4px;">${uiIcon("coin", 14)} ${o.price} Coin</span></td>
                  <td>${esc(o.note || "—")}${o.adminComment ? `<div style="font-size:0.78rem;color:var(--blue);margin-top:4px;">Admin: ${esc(o.adminComment)}</div>` : ""}</td>
                  <td>${badge(o.status)}</td>
                  <td><button class="btn btn-outline btn-sm" onclick="openOrderModal('${esc(o.id)}')">Boshqarish</button></td>
                </tr>
              `).join("") || `<tr><td colspan="6" style="text-align:center;color:var(--muted);">Hali buyurtmalar yo'q.</td></tr>`}
            </tbody>
          </table>
        </div>
      `}
    </div>
  `;
}

let mktUploadImgUrl = "";
function showMarketItemModal(id = null) {
  const m = id ? state.marketItems.find(x => x.id === id) : {};
  mktUploadImgUrl = m.imageUrl || "";
  openModal(`
    <h3 style="margin-bottom:12px;">${id ? "Mahsulotni tahrirlash" : "Yangi mahsulot qo'shish"}</h3>
    <form onsubmit="saveMarketItem(event, '${esc(id || "")}')">
      <div class="form-group"><label>Mahsulot nomi</label><input class="input" id="mTitle" value="${esc(m.title || "")}" required /></div>
      <div class="form-grid-2">
        <div class="form-group"><label>Kategoriya</label>
          <select class="select" id="mCat">${["Kiyim-kechak","Aksessuarlar","Kanselyariya","Texnika","Imtiyozlar"].map(c => `<option ${m.category===c?"selected":""}>${c}</option>`).join("")}</select>
        </div>
        <div class="form-group"><label>Belgi turi (rasm bo'lmasa)</label>
          <select class="select" id="mEmoji">
            <option value="shirt" ${m.emoji==="shirt"?"selected":""}>Kiyim-kechak belgisi</option>
            <option value="cup" ${m.emoji==="cup"?"selected":""}>Aksessuar / Termos belgisi</option>
            <option value="book" ${m.emoji==="book"?"selected":""}>Bloknot / Kitob belgisi</option>
            <option value="battery" ${m.emoji==="battery"?"selected":""}>Texnika belgisi</option>
            <option value="ticket" ${m.emoji==="ticket"?"selected":""}>Vaucher / Imtiyoz belgisi</option>
            <option value="gift" ${!m.emoji||m.emoji==="gift"?"selected":""}>Sovg'a belgisi</option>
          </select>
        </div>
        <div class="form-group"><label>Narxi (UrDU Coin)</label><input class="input" type="number" min="1" id="mPrice" value="${m.price || 100}" required /></div>
        <div class="form-group"><label>Ombordagi soni</label><input class="input" type="number" min="0" id="mStock" value="${m.stock ?? 10}" required /></div>
      </div>
      <div class="form-group">
        <label>Mahsulot rasmi (ixtiyoriy)</label>
        <input type="file" accept="image/jpeg,image/png,image/webp" onchange="uploadMarketImg(this)" />
        <div id="mktImgStatus" style="font-size:0.8rem;color:var(--muted);margin-top:4px;">${mktUploadImgUrl ? "Rasm biriktirilgan" : "Rasm tanlanmagan (kategoriya shakli ko'rinadi)"}</div>
      </div>
      <div class="form-group"><label>Holat</label>
        <select class="select" id="mActive">
          <option value="true" ${m.active!==false?"selected":""}>Sotuvda (Faol)</option>
          <option value="false" ${m.active===false?"selected":""}>Yashirilgan</option>
        </select>
      </div>
      <div class="form-group"><label>Tavsif</label><textarea class="textarea" id="mDesc">${esc(m.description || "")}</textarea></div>
      <button class="btn btn-primary" type="submit" style="width:100%;">Saqlash</button>
    </form>
  `);
}

function uploadMarketImg(input) {
  const file = input.files && input.files[0];
  if (!file) return;
  const st = document.getElementById("mktImgStatus");
  st.textContent = "Yuklanmoqda...";
  const reader = new FileReader();
  reader.onload = async () => {
    try {
      const res = await api("/api/upload", {
        method: "POST",
        body: JSON.stringify({ base64Data: reader.result, fileName: file.name, requireFace: false })
      });
      mktUploadImgUrl = res.url;
      st.textContent = "Rasm yuklandi";
    } catch (err) {
      st.textContent = err.message;
      toast(err.message, true);
    }
  };
  reader.readAsDataURL(file);
}

async function saveMarketItem(e, id) {
  e.preventDefault();
  const body = {
    title: document.getElementById("mTitle").value,
    category: document.getElementById("mCat").value,
    emoji: document.getElementById("mEmoji").value,
    price: Number(document.getElementById("mPrice").value),
    stock: Number(document.getElementById("mStock").value),
    active: document.getElementById("mActive").value === "true",
    imageUrl: mktUploadImgUrl,
    description: document.getElementById("mDesc").value
  };
  try {
    if (id) await api("/api/admin/market/" + id, { method: "PUT", body: JSON.stringify(body) });
    else await api("/api/admin/market", { method: "POST", body: JSON.stringify(body) });
    closeModal();
    toast("Mahsulot saqlandi!");
    loadTabData("market");
  } catch (err) { toast(err.message, true); }
}

async function deleteMarketItem(id) {
  if (!confirm("Ushbu mahsulotni o'chirasizmi?")) return;
  try {
    await api("/api/admin/market/" + id, { method: "DELETE" });
    toast("Mahsulot o'chirildi.");
    loadTabData("market");
  } catch (err) { toast(err.message, true); }
}

function openOrderModal(id) {
  const o = state.orders.find(x => x.id === id);
  if (!o) return;
  openModal(`
    <h3 style="margin-bottom:8px;">Buyurtma: ${esc(o.code)}</h3>
    <p><strong>Talaba:</strong> ${esc(o.studentName)} (${esc(o.phone)})</p>
    <p style="margin-bottom:14px;display:flex;align-items:center;gap:6px;"><strong>Mahsulot:</strong> ${esc(o.itemTitle)} — ${uiIcon("coin", 15)} ${o.price} Coin</p>
    <form onsubmit="saveOrderStatus(event, '${esc(id)}')">
      <div class="form-group"><label>Holat</label>
        <select class="select" id="ordSt">
          <option value="pending" ${o.status==="pending"?"selected":""}>Kutilmoqda</option>
          <option value="approved" ${o.status==="approved"?"selected":""}>Tasdiqlangan (Olishga tayyor)</option>
          <option value="delivered" ${o.status==="delivered"?"selected":""}>Topshirildi</option>
          <option value="rejected" ${o.status==="rejected"?"selected":""}>Rad etilgan (Coin qaytariladi)</option>
        </select>
      </div>
      <div class="form-group"><label>Talabaga izoh</label><textarea class="textarea" id="ordCmt" placeholder="Masalan: Bosh bino 105-xonadan olib ketishingiz mumkin">${esc(o.adminComment || "")}</textarea></div>
      <button class="btn btn-primary" type="submit" style="width:100%;">Saqlash</button>
    </form>
  `);
}

async function saveOrderStatus(e, id) {
  e.preventDefault();
  try {
    await api("/api/admin/orders/" + id, {
      method: "PUT",
      body: JSON.stringify({
        status: document.getElementById("ordSt").value,
        adminComment: document.getElementById("ordCmt").value
      })
    });
    closeModal();
    toast("Buyurtma holati yangilandi!");
    loadTabData("market");
  } catch (err) { toast(err.message, true); }
}

function renderApp() {
  document.body.classList.remove("admin-menu-open");
  const pendingCount = state.dashboard?.kpis?.pendingAppsCount || 0;
  const pendingOrdersCount = state.dashboard?.kpis?.pendingOrdersCount || 0;
  const newMsgCount = state.dashboard?.kpis?.newMessagesCount || 0;
  const navItems = [
    ["dashboard", "Boshqaruv paneli", 0, "dashboard"],
    ["events", "Tadbirlar", 0, "calendar"],
    ["applications", "Arizalar", pendingCount, "clipboard"],
    ["market", "Market", pendingOrdersCount, "shop"],
    ["users", "Volontyorlar", 0, "users"],
    ["news", "Yangiliklar", 0, "news"],
    ["resources", "Qo'llanmalar", 0, "book"],
    ["messages", "Murojaatlar", newMsgCount, "message"],
    ["certificates", "Sertifikatlar", 0, "award"],
    ["settings", "Sozlamalar", 0, "settings"]
  ];

  let bodyHtml = "";
  if (state.tab === "dashboard") bodyHtml = renderDashboardTab();
  else if (state.tab === "events") bodyHtml = renderEventsTab();
  else if (state.tab === "applications") bodyHtml = renderApplicationsTab();
  else if (state.tab === "market") bodyHtml = renderMarketTab();
  else if (state.tab === "users") bodyHtml = renderUsersTab();
  else if (state.tab === "news") bodyHtml = renderNewsTab();
  else if (state.tab === "resources") bodyHtml = renderResourcesTab();
  else if (state.tab === "messages") bodyHtml = renderMessagesTab();
  else if (state.tab === "certificates") bodyHtml = renderCertificatesTab();
  else if (state.tab === "settings") bodyHtml = renderSettingsTab();

  const activeNav = navItems.find(x => x[0] === state.tab);

  document.getElementById("adminRoot").innerHTML = `
    <div class="admin-layout">
      <aside class="sidebar" id="adminSidebar" aria-label="Admin menyusi">
        <div>
          <div class="sidebar-brand">
            <div class="logo-box"><img src="assets/urdu-logo.jpg" alt="UrDU" /></div>
            <div>
              <div class="sidebar-title">UrDU Admin</div>
              <div class="sidebar-sub">Yoshlar Ittifoqi</div>
            </div>
            <button class="sidebar-close" type="button" aria-label="Menyuni yopish" onclick="closeAdminMenu()">&times;</button>
          </div>
          <nav class="nav-menu">
            ${navItems.map(([key, label, cnt, ic]) => `
              <button class="nav-item ${state.tab === key ? "active" : ""}" onclick="loadTabData('${key}')">
                <span>${uiIcon(ic, 16)} ${label}</span>
                ${cnt ? `<span class="pill-count">${cnt}</span>` : ""}
              </button>
            `).join("")}
          </nav>
        </div>
        <div class="sidebar-actions">
          <a class="btn btn-outline btn-sm" href="${esc(clientSiteUrl())}" target="_blank" rel="noopener noreferrer" style="background:rgba(255,255,255,0.08);color:#fff;border-color:rgba(255,255,255,0.16);">${uiIcon("globe", 15)} Foydalanuvchi sayti</a>
          <button class="btn btn-danger btn-sm" onclick="adminLogout()">${uiIcon("logout", 15)} Chiqish (${esc(state.admin ? state.admin.fullName.split(" ")[0] : "Admin")})</button>
        </div>
      </aside>
      <button class="sidebar-backdrop" type="button" aria-label="Menyuni yopish" tabindex="-1" onclick="closeAdminMenu()"></button>
      <div class="main-area">
        <header class="topbar">
          <button class="menu-toggle" id="adminMenuToggle" type="button" aria-label="Menyuni ochish" aria-controls="adminSidebar" aria-expanded="false" onclick="openAdminMenu()"><span></span><span></span><span></span></button>
          <div class="topbar-heading">
            <span class="topbar-caption">UrDU Admin</span>
            <h2 tabindex="-1" style="font-size:1.18rem;display:flex;align-items:center;gap:8px;">${activeNav ? uiIcon(activeNav[3], 20, "#0077E6") : ""} ${esc(activeNav ? activeNav[1] : "Admin")}</h2>
          </div>
          <div class="topbar-user">
            ${uiIcon("user", 15, "#0077E6")} <strong>${esc(state.admin ? state.admin.fullName : "")}</strong> <span class="topbar-email">(${esc(state.admin ? state.admin.email : "")})</span>
          </div>
        </header>
        <div class="content-wrap">${bodyHtml}</div>
      </div>
    </div>
  `;
  document.querySelectorAll(".table-wrap table").forEach(table => {
    const headings = Array.from(table.querySelectorAll("thead th"), th => th.textContent.trim());
    table.querySelectorAll("tbody tr").forEach(row => {
      Array.from(row.children).forEach((cell, index) => {
        if (cell.tagName === "TD" && !cell.hasAttribute("colspan") && headings[index]) cell.dataset.label = headings[index];
      });
    });
  });
}

function openAdminMenu() {
  document.body.classList.add("admin-menu-open");
  document.getElementById("adminMenuToggle").setAttribute("aria-expanded", "true");
  document.querySelector("#adminSidebar .nav-item.active")?.focus();
}

function closeAdminMenu(restoreFocus = true) {
  const wasOpen = document.body.classList.contains("admin-menu-open");
  document.body.classList.remove("admin-menu-open");
  const toggle = document.getElementById("adminMenuToggle");
  if (toggle) toggle.setAttribute("aria-expanded", "false");
  if (wasOpen && restoreFocus && toggle) toggle.focus();
}

document.addEventListener("keydown", e => {
  if (e.key === "Escape" && document.body.classList.contains("admin-menu-open")) closeAdminMenu();
});
window.matchMedia("(max-width: 960px)").addEventListener("change", () => closeAdminMenu(false));

document.getElementById("modalClose").onclick = closeModal;
document.getElementById("modalBackdrop").onclick = (e) => {
  if (e.target.id === "modalBackdrop") closeModal();
};

(async function init() {
  try {
    const config = await api("/api/public/config");
    const url = new URL(config.clientUrl);
    if (url.protocol === "http:" || url.protocol === "https:") state.clientUrl = url.href;
  } catch { /* Default to the current origin or local client port. */ }
  if (!state.token) { renderLogin(); return; }
  try {
    state.admin = await api("/api/me");
    if (state.admin.role !== "admin" && state.admin.role !== "superadmin") throw new Error("Admin emas");
    await loadTabData("dashboard");
  } catch {
    adminLogout();
  }
})();
