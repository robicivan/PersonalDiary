window.personalDiary = window.personalDiary || {};

window.personalDiary.getTheme = function () {
    try {
        return window.localStorage.getItem("personalDiary.theme");
    } catch {
        return null;
    }
};

window.personalDiary.setTheme = function (theme) {
    try {
        window.localStorage.setItem("personalDiary.theme", theme);
    } catch {
        // The selected theme still applies for the current session.
    }
};

window.personalDiary.preventTagSubmit = function (element) {
    if (!element || element.dataset.preventTagSubmit === "true") {
        return;
    }

    element.dataset.preventTagSubmit = "true";
    element.addEventListener("keydown", function (event) {
        if (event.key === "Enter") {
            event.preventDefault();
        }
    });
};
