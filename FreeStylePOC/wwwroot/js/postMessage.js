console.log("pbiChannel.js loaded");

window.pbiChannel = {
    latest: null,

    start: function () {
        console.log("pbiChannel listening for messages");

        window.addEventListener("message", (e) => {
            // Optional: filter by your own type structure
            // if (!e.data || e.data.type !== "powerbi-flat") return;

            this.latest = e.data;
            console.log("pbiChannel updated payload:", this.latest);

            // Optional: also persist for reloads
            try {
                sessionStorage.setItem("pbi_last_payload", JSON.stringify(e.data));
            } catch (err) {
                console.warn("Failed to save payload to sessionStorage", err);
            }
        });

        // Try to restore last payload on reload
        try {
            const saved = sessionStorage.getItem("pbi_last_payload");
            if (saved) {
                this.latest = JSON.parse(saved);
                console.log("pbiChannel restored payload from sessionStorage");
            }
        } catch (err) {
            console.warn("Failed to restore payload from sessionStorage", err);
        }
    },

    getLatest: function () {
        return this.latest;
    }
};

// Start listening as soon as the script loads
window.pbiChannel.start();
