const themeToggle = document.querySelector("[data-theme-toggle]");

function applyTheme(theme) {
    document.documentElement.dataset.theme = theme;
    if (themeToggle) {
        const isDark = theme === "dark";
        const label = isDark ? themeToggle.dataset.themeLightLabel : themeToggle.dataset.themeDarkLabel;
        themeToggle.setAttribute("aria-label", label);
        themeToggle.querySelector("[data-theme-text]").textContent = label;
        themeToggle.querySelector("[data-theme-icon]").textContent = isDark ? "☀" : "☾";
    }
}

applyTheme(document.documentElement.dataset.theme || "light");
themeToggle?.addEventListener("click", () => {
    const theme = document.documentElement.dataset.theme === "dark" ? "light" : "dark";
    localStorage.setItem("we-school-theme", theme);
    applyTheme(theme);
});

document.querySelectorAll("form[data-loading-indicator]").forEach((form) => {
    form.addEventListener("submit", () => {
        const button = form.querySelector('button[type="submit"]');
        if (!button || button.disabled) {
            return;
        }

        button.disabled = true;
        const spinner = document.createElement("span");
        spinner.className = "spinner-border spinner-border-sm me-2";
        spinner.setAttribute("role", "status");
        spinner.setAttribute("aria-hidden", "true");
        button.replaceChildren(spinner, document.createTextNode(button.dataset.loadingText || document.documentElement.dataset.loadingText));
    });
});
