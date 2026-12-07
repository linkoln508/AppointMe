// статус с сервера = текст на сайте
const STATUS_TEXT = {
    Confirmed: "Підтверджено",
    Cancelled: "Скасовано",
    Completed: "Завершено"
};

function formatDateTime(value) {
    return value.replace("T", " ").slice(0, 16);
}

function loadAppointments(scope) {
    getMyAppointments(scope)
        .done(function (appointments) {
            if (appointments.length === 0) {
                $("#appointments").text("Записів немає.");
                return;
            }

            let buttons = "";
            appointments.forEach(function (a) {
                // кнопка только у будущих подтверждённых
                let cancelButton = "";
                if (scope === "upcoming" && a.status === "Confirmed") {
                    cancelButton = `<button class="button" data-cancel="${a.id}">Скасувати</button>`;
                }
                buttons += `<div class="card"><strong>${escapeHtml(a.serviceName)}</strong> —
            ${escapeHtml(a.businessName)}<p>${formatDateTime(a.startTime)} · ${a.price.toFixed(2)} грн
            </p> <p>${STATUS_TEXT[a.status]}</p> ${cancelButton} </div>`;
            });
            $("#appointments").html(buttons);
        })
        .fail(function () {
            $("#appointments").text("Не вдалося завантажити записи.");
        });
}
// по клику scope из кнопки и загружаем
$("#tabs").on("click", "[data-scope]", function () {
    loadAppointments($(this).attr("data-scope"));
});

loadAppointments("upcoming");

$("#appointments").on("click", "[data-cancel]", function () {

    const id = $(this).attr("data-cancel");

    if (!confirm("Скасувати запис?"))
        {
        return;
        }

    cancelAppointment(id)
        .done(function () {
            loadAppointments("upcoming");
            $("#appointments-message").text("Запис скасовано.");
        })
        .fail(function () {
            $("#appointments-message").text("Не вдалося скасувати запис.");
        });
});