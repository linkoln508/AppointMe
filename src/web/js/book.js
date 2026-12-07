function toIsoDate(d) {
  const year = d.getFullYear();
  const month = String(d.getMonth() + 1).padStart(2, "0");
  const day = String(d.getDate()).padStart(2, "0");
  return `${year}-${month}-${day}`;
}

const params = new URLSearchParams(window.location.search);
const businessId = params.get("businessId");
const serviceId = params.get("serviceId");

getBusinessById(businessId)
  .done(function (business) {
    const service = business.services.find(function (s) {
      return s.id === serviceId;
    });

    if (!service) {
      $("#service-info").text("Послугу не знайдено.");
      return;
    }
    $("#service-info").html(`
    <strong>${escapeHtml(service.name)}</strong> - ${escapeHtml(business.name)}
    <p>${service.price.toFixed(2)} грн · ${service.durationMinutes} хв</p>
    `);
  })
  .fail(function () {
    $("#service-info").text("Не вдалося завантажити послугу.");
  });

const today = new Date();
const maxDate = new Date();
maxDate.setDate(today.getDate() + 60);

$("#date").attr("min", toIsoDate(today));
$("#date").attr("max", toIsoDate(maxDate));
$("#date").val(toIsoDate(today));

function loadSlots() {
  const date = $("#date").val(); // выбранная дата
  $("#book-message").text("");  // убрать старое сообщение

  getSlots(businessId, serviceId, date)
    .done(function (response) {
      if (response.slots.length === 0) {
        $("#slots").text("На цей день вільного часу немає.");
        return;
      }
      let buttons = "";
      response.slots.forEach(function (time) {
        buttons += `<button class="button" data-time="${time}">${time}</button>`;
      });
      $("#slots").html(buttons);
    })
    .fail(function () {
      $("#slots").text("Не вдалося завантажити вільний час.");
    });
}

loadSlots();  // при открытии страницы
$("#date").on("change", loadSlots);  // каждый раз, когда сменили дату

$("#slots").on("click", "[data-time]", function () {
  const time = $(this).attr("data-time");  // какую кнопку нажали
  const date = $("#date").val();

  if(!confirm(`Записатися на ${date} о ${time}?`)){
    return;
  }

  createAppointment({
    businessId: businessId,
    serviceId: serviceId,
    startTime: `${date}T${time}:00`
  })
    .done(function () {
      loadSlots();
      $("#book-message").html(`Готово! Ви записані. <a href="my-appointments.html">Мої записи</a>`);
    })
    .fail(function (xhr) {
      if(xhr.status === 409) {
        loadSlots();
        $("#book-message").html(`Вибачте, цей час щойно зайняли.`);
      } else {
        $("#book-message").html(`Не вдалося записатися.`);
      }
    });
});