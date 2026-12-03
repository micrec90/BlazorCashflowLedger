window.cashflowLedgerInterop = {
    getLocalStorage: function(key) {
        try {
            return window.localStorage.getItem(key);
        } catch {
            return null;
        }
    },
    setLocalStorage: function(key, value) {
        try {
            window.localStorage.setItem(key, value);
            return true;
        } catch {
            return false;
        }
    },
    removeLocalStorage: function(key) {
        try {
            window.localStorage.removeItem(key);
            return true;
        } catch {
            return false;
        }
    },
    downloadJsonFile: function(fileName, jsonContent) {
        try {
            const blob = new Blob([jsonContent], { type: "application/json;charset=utf-8" });
            const url = URL.createObjectURL(blob);
            const anchor = document.createElement("a");
            anchor.href = url;
            anchor.download = fileName;
            document.body.appendChild(anchor);
            anchor.click();
            document.body.removeChild(anchor);
            URL.revokeObjectURL(url);
            return true;
        } catch {
            return false;
        }
    }
};