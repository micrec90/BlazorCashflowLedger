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
    }
};