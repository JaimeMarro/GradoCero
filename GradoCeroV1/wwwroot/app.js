(() => {
    const themeKey = "grado-cero-theme";

    window.gradoCeroTheme = {
        init() {
            let theme = "dark";
            try {
                const saved = localStorage.getItem(themeKey);
                if (saved === "light" || saved === "dark") theme = saved;
            } catch { }
            document.documentElement.dataset.theme = theme;
        },
        toggle() {
            const current = document.documentElement.dataset.theme === "light" ? "light" : "dark";
            const next = current === "dark" ? "light" : "dark";
            document.documentElement.dataset.theme = next;
            try { localStorage.setItem(themeKey, next); } catch { }
        }
    };

    window.copiarTexto = async (texto) => {
        try {
            await navigator.clipboard.writeText(texto);
            return true;
        } catch {
            const field = document.createElement("textarea");
            field.value = texto;
            field.style.position = "fixed";
            field.style.opacity = "0";
            document.body.appendChild(field);
            field.select();
            const copied = document.execCommand("copy");
            field.remove();
            return copied;
        }
    };

    window.gradoCeroVotes = {
        has(id) {
            try { return localStorage.getItem(`grado-cero-voted-${id}`) === "1"; }
            catch { return false; }
        },
        begin(id) {
            try {
                if (this.has(id)) return false;
                const key = "grado-cero-vote-pending-" + id;
                const pendingAt = Number(localStorage.getItem(key) || 0);
                if (pendingAt && Date.now() - pendingAt < 30000) return false;
                localStorage.setItem(key, String(Date.now()));
                return true;
            } catch { return true; }
        },
        mark(id) {
            try {
                localStorage.setItem(`grado-cero-voted-${id}`, "1");
                localStorage.removeItem("grado-cero-vote-pending-" + id);
            } catch { }
        },
        cancel(id) {
            try { localStorage.removeItem("grado-cero-vote-pending-" + id); } catch { }
        }
    };

    window.gradoCeroAdmin = {
        watch() {
            if (window.gradoCeroAdmin.timer) return;
            const verifySession = async () => {
                const path = window.location.pathname;
                if (!path.startsWith("/admin/") || path === "/admin/login") return;
                try {
                    const response = await fetch("/admin/session-check", {
                        credentials: "same-origin",
                        cache: "no-store",
                        headers: { "X-Requested-With": "XMLHttpRequest" }
                    });
                    if (response.status === 401) window.location.replace("/admin/login?error=session");
                } catch { }
            };
            window.gradoCeroAdmin.timer = window.setInterval(verifySession, 45000);
            verifySession();
        }
    };

    window.insertarEnCursor = (id, texto) => {
        const field = document.getElementById(id);
        if (!field) return;
        const start = field.selectionStart ?? field.value.length;
        const end = field.selectionEnd ?? start;
        field.value = field.value.substring(0, start) + texto + field.value.substring(end);
        field.focus();
        field.selectionStart = field.selectionEnd = start + texto.length;
        field.dispatchEvent(new Event("input", { bubbles: true }));
    };

    window.addEventListener("DOMContentLoaded", () => window.gradoCeroTheme.init(), { once: true });
    document.addEventListener("keydown", (event) => {
        if ((event.metaKey || event.ctrlKey) && event.key.toLowerCase() === "k") {
            const search = document.querySelector("#song-search, #admin-search");
            if (search) {
                event.preventDefault();
                search.focus();
            }
        }
    });
})();
