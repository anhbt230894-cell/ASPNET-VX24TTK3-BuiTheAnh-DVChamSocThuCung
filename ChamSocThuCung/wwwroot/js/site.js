(() => {
    const imagePicker = document.querySelector("[data-image-picker]");
    const imagePreview = document.querySelector("[data-image-preview]");
    if (imagePicker && imagePreview) {
        const originalSource = imagePreview.getAttribute("src");
        let previewUrl;
        imagePicker.addEventListener("change", () => {
            if (previewUrl) URL.revokeObjectURL(previewUrl);
            const file = imagePicker.files[0];
            previewUrl = file ? URL.createObjectURL(file) : undefined;
            imagePreview.src = previewUrl || originalSource || "";
            imagePreview.hidden = !imagePreview.getAttribute("src");
        });
    }
    document.querySelectorAll("[data-notice]").forEach((notice) => {
        const timer = window.setTimeout(() => notice.remove(), 2200);
        notice.querySelector("[data-dismiss-notice]").addEventListener("click", () => {
            window.clearTimeout(timer);
            notice.remove();
        });
    });

    const total = document.querySelector("#booking-total");
    if (total) {
        const services = Array.from(document.querySelectorAll("[data-service-price]"));
        const format = new Intl.NumberFormat("vi-VN");
        services.forEach((service) => service.addEventListener("change", () => {
            const price = services.reduce((sum, item) => sum + (item.checked ? Number(item.dataset.servicePrice) : 0), 0);
            total.textContent = format.format(price) + " ₫";
        }));
    }

    const dialog = document.querySelector("#confirm-dialog");
    if (dialog) {
        const modal = bootstrap.Modal.getOrCreateInstance(dialog);
        const message = document.querySelector("#confirm-message");
        const confirmButton = document.querySelector("#confirm-submit");
        let pendingForm;
        let trigger;

        document.querySelectorAll("form[data-confirm]").forEach((form) => {
            form.addEventListener("submit", (event) => {
                event.preventDefault();
                pendingForm = form;
                message.textContent = form.dataset.confirm;
                trigger = event.submitter;
                modal.show(trigger);
            });
        });

        confirmButton.addEventListener("click", () => {
            if (pendingForm) {
                const form = pendingForm;
                pendingForm = undefined;
                trigger = undefined;
                modal.hide();
                HTMLFormElement.prototype.submit.call(form);
            }
        });

        dialog.addEventListener("hidden.bs.modal", () => {
            pendingForm = undefined;
            trigger?.focus();
            trigger = undefined;
        });
    }
})();

