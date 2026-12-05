const connection = new signalR.HubConnectionBuilder()
    .withUrl("/notifications")
    .withAutomaticReconnect()
    .build();

function notify(message) {
    const toast = document.createElement("div");
    toast.className = "toast text-bg-primary";

    const body = document.createElement("div");
    body.className = "toast-body";
    body.textContent = "[" + new Date().toLocaleTimeString() + "] " + message + " ";

    const reload = document.createElement("a");
    reload.className = "link-light";
    reload.href = window.location.href;
    reload.textContent = "Actualizar";

    body.appendChild(reload);
    toast.appendChild(body);
    document.getElementById("notifications").appendChild(toast);
    new bootstrap.Toast(toast, { delay: 10000 }).show();
}

connection.on("PaymentRegistered", function (paymentId, totalAmount) {
    notify("Nuevo pago N° " + paymentId + " por S/ " + totalAmount.toFixed(2) + ".");
});

connection.on("DebtsGenerated", function (count) {
    notify("Se generaron " + count + " deudas masivamente.");
});

connection.start().catch(function (err) {
    console.error(err.toString());
});
