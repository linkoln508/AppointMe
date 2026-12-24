const businessId = new URLSearchParams(window.location.search).get("id");

const STATUS_TEXT = {
  Confirmed: "Підтверджено",
  Cancelled: "Скасовано",
  Completed: "Завершено"
};

const DAYS = [
  { value: 1, name: "Понеділок" },
  { value: 2, name: "Вівторок" },
  { value: 3, name: "Середа" },
  { value: 4, name: "Четвер" },
  { value: 5, name: "П'ятниця" },
  { value: 6, name: "Субота" },
  { value: 0, name: "Неділя" }
];

let services = [];
let editingServiceId = null;

function clearErrors(form) {
  form.find(".field-error").text("");
  form.find(".form-message").text("");
}

function showErrors(form, xhr) {
  const problem = xhr.responseJSON;

  if (xhr.status === 400 && problem && problem.errors) {
    Object.keys(problem.errors).forEach(function (key) {
      const text = problem.errors[key].join(" ");
      const rowMatch = key.match(/^days\[(\d+)\]\.(\w+)$/);

      if (rowMatch) {
        form.find(`[data-row="${rowMatch[1]}"] [data-error="${rowMatch[2]}"]`).text(text);
        return;
      }

      const field = form.find(`[data-error="${key}"]`);
      if (field.length) {
        field.text(text);
      } else {
        form.find(".form-message").append(escapeHtml(text) + " ");
      }
    });
    return;
  }

  form.find(".form-message").text((problem && problem.detail) || "Не вдалося зберегти.");
}

function readBusinessForm(form) {
  return {
    name: form.find("[name=name]").val(),
    categoryId: Number(form.find("[name=categoryId]").val()),
    city: form.find("[name=city]").val(),
    address: form.find("[name=address]").val(),
    phone: form.find("[name=phone]").val() || null,
    description: form.find("[name=description]").val() || null
  };
}

function fillCategories() {
  return getCategories().done(function (categories) {
    let options = "";
    categories.forEach(function (c) {
      options += `<option value="${c.id}">${escapeHtml(c.name)}</option>`;
    });
    $("select[name=categoryId]").html(options);
  });
}

function showList() {
  getMyBusinesses()
    .done(function (businesses) {
      if (businesses.length === 0) {
        $("#my-businesses").text("У вас ще немає бізнесів.");
        return;
      }

      let html = "";
      businesses.forEach(function (b) {
        html += `<div class="service">
          <div><strong>${escapeHtml(b.name)}</strong>
          <p>${escapeHtml(b.categoryName)} · ${escapeHtml(b.city)}, ${escapeHtml(b.address)}</p></div>
          <a class="button" href="owner.html?id=${b.id}">Керувати</a>
        </div>`;
      });
      $("#my-businesses").html(html);
    })
    .fail(function () {
      $("#my-businesses").text("Не вдалося завантажити бізнеси.");
    });
}

$("#create-form").on("submit", function (event) {
  event.preventDefault();
  const form = $(this);
  clearErrors(form);

  createBusiness(readBusinessForm(form))
    .done(function (business) {
      window.location.href = "owner.html?id=" + business.id;
    })
    .fail(function (xhr) {
      showErrors(form, xhr);
    });
});

function showSection(name) {
  $("[data-panel]").attr("hidden", true);
  $(`[data-panel="${name}"]`).attr("hidden", false);

  if (name === "services") loadServices();
  if (name === "hours") loadHours();
  if (name === "schedule") loadSchedule();
}

$("#sections").on("click", "[data-section]", function () {
  showSection($(this).attr("data-section"));
});

function loadProfile() {
  getBusinessById(businessId)
    .done(function (b) {
      $("#business-title").text(b.name);
      const form = $("#profile-form");
      form.find("[name=name]").val(b.name);
      form.find("[name=categoryId]").val(b.categoryId);
      form.find("[name=city]").val(b.city);
      form.find("[name=address]").val(b.address);
      form.find("[name=phone]").val(b.phone || "");
      form.find("[name=description]").val(b.description || "");
    })
    .fail(function () {
      $("#business-title").text("Бізнес не знайдено.");
    });
}

$("#profile-form").on("submit", function (event) {
  event.preventDefault();
  const form = $(this);
  clearErrors(form);

  updateBusiness(businessId, readBusinessForm(form))
    .done(function () {
      form.find(".form-message").text("Збережено.");
      $("#business-title").text(form.find("[name=name]").val());
    })
    .fail(function (xhr) {
      showErrors(form, xhr);
    });
});

function loadServices() {
  getServices(businessId)
    .done(function (list) {
      services = list;

      if (list.length === 0) {
        $("#services-body").html(`<tr><td colspan="5">Послуг ще немає.</td></tr>`);
        return;
      }

      let rows = "";
      list.forEach(function (s) {
        rows += `<tr>
          <td>${escapeHtml(s.name)}</td>
          <td>${s.price.toFixed(2)} грн</td>
          <td>${s.durationMinutes} хв</td>
          <td>${s.isActive ? "Активна" : "Вимкнена"}</td>
          <td>
            <button class="button" data-edit="${s.id}">Редагувати</button>
            <button class="button" data-toggle="${s.id}">${s.isActive ? "Вимкнути" : "Увімкнути"}</button>
          </td>
        </tr>`;
      });
      $("#services-body").html(rows);
    })
    .fail(function () {
      $("#services-body").html(`<tr><td colspan="5">Не вдалося завантажити послуги.</td></tr>`);
    });
}

function readServiceForm(form) {
  return {
    name: form.find("[name=name]").val(),
    price: Number(form.find("[name=price]").val()),
    durationMinutes: Number(form.find("[name=durationMinutes]").val()),
    description: form.find("[name=description]").val() || null
  };
}

function resetServiceForm() {
  editingServiceId = null;
  const form = $("#service-form");
  form[0].reset();
  clearErrors(form);
  $("#service-form-title").text("Нова послуга");
  $("#service-cancel-edit").attr("hidden", true);
}

$("#services-body").on("click", "[data-edit]", function () {
  const s = services.find(x => x.id === $(this).attr("data-edit"));
  editingServiceId = s.id;
  const form = $("#service-form");
  clearErrors(form);
  form.find("[name=name]").val(s.name);
  form.find("[name=price]").val(s.price);
  form.find("[name=durationMinutes]").val(s.durationMinutes);
  form.find("[name=description]").val(s.description || "");
  $("#service-form-title").text("Редагування: " + s.name);
  $("#service-cancel-edit").attr("hidden", false);
});

$("#services-body").on("click", "[data-toggle]", function () {
  const s = services.find(x => x.id === $(this).attr("data-toggle"));
  const data = {
    name: s.name,
    description: s.description,
    price: s.price,
    durationMinutes: s.durationMinutes,
    isActive: !s.isActive
  };

  updateService(businessId, s.id, data)
    .done(loadServices)
    .fail(function () {
      alert("Не вдалося змінити статус послуги.");
    });
});

$("#service-cancel-edit").on("click", resetServiceForm);

$("#service-form").on("submit", function (event) {
  event.preventDefault();
  const form = $(this);
  clearErrors(form);
  const data = readServiceForm(form);

  let request;
  if (editingServiceId) {
    const s = services.find(x => x.id === editingServiceId);
    data.isActive = s.isActive;
    request = updateService(businessId, editingServiceId, data);
  } else {
    request = createService(businessId, data);
  }

  request
    .done(function () {
      resetServiceForm();
      form.find(".form-message").text("Збережено.");
      loadServices();
    })
    .fail(function (xhr) {
      showErrors(form, xhr);
    });
});

function shortTime(value) {
  return value ? value.slice(0, 5) : "";
}

function fullTime(value) {
  return value ? value + ":00" : null;
}

function loadHours() {
  getWorkingHours(businessId)
    .done(function (week) {
      let rows = "";
      DAYS.forEach(function (d, index) {
        const day = week.find(x => x.dayOfWeek === d.value) || { isClosed: true };
        rows += `<tr data-row="${index}" data-day="${d.value}">
          <td>${d.name}</td>
          <td><input type="checkbox" name="isClosed" ${day.isClosed ? "checked" : ""}></td>
          <td><input type="time" name="openTime" value="${shortTime(day.openTime)}"><span class="field-error" data-error="OpenTime"></span></td>
          <td><input type="time" name="closeTime" value="${shortTime(day.closeTime)}"><span class="field-error" data-error="CloseTime"></span></td>
          <td><input type="time" name="breakStart" value="${shortTime(day.breakStart)}"><span class="field-error" data-error="BreakStart"></span></td>
          <td><input type="time" name="breakEnd" value="${shortTime(day.breakEnd)}"><span class="field-error" data-error="BreakEnd"></span></td>
        </tr>`;
      });
      $("#hours-body").html(rows);
      $("#hours-body tr").each(function () { toggleClosed($(this)); });
    })
    .fail(function () {
      $("#hours-body").html(`<tr><td colspan="6">Не вдалося завантажити години роботи.</td></tr>`);
    });
}

function toggleClosed(row) {
  const closed = row.find("[name=isClosed]").is(":checked");
  row.find("input[type=time]").prop("disabled", closed);
}

$("#hours-body").on("change", "[name=isClosed]", function () {
  toggleClosed($(this).closest("tr"));
});

$("#hours-form").on("submit", function (event) {
  event.preventDefault();
  const form = $(this);
  clearErrors(form);

  const days = [];
  $("#hours-body tr").each(function () {
    const row = $(this);
    const closed = row.find("[name=isClosed]").is(":checked");
    days.push({
      dayOfWeek: Number(row.attr("data-day")),
      isClosed: closed,
      openTime: closed ? null : fullTime(row.find("[name=openTime]").val()),
      closeTime: closed ? null : fullTime(row.find("[name=closeTime]").val()),
      breakStart: closed ? null : fullTime(row.find("[name=breakStart]").val()),
      breakEnd: closed ? null : fullTime(row.find("[name=breakEnd]").val())
    });
  });

  saveWorkingHours(businessId, days)
    .done(function () {
      form.find(".form-message").text("Тиждень збережено.");
    })
    .fail(function (xhr) {
      showErrors(form, xhr);
    });
});

function today() {
  const now = new Date();
  const local = new Date(now.getTime() - now.getTimezoneOffset() * 60000);
  return local.toISOString().slice(0, 10);
}

function loadSchedule() {
  const date = $("#schedule-date").val();
  $("#schedule-message").text("");

  getBusinessDay(businessId, date)
    .done(function (list) {
      if (list.length === 0) {
        $("#schedule-list").text("На цей день записів немає.");
        return;
      }

      const now = new Date();
      let html = "";
      list.forEach(function (a) {
        const start = new Date(a.startTime);
        const end = new Date(a.endTime);
        let buttons = "";

        if (a.status === "Confirmed" && start > now) {
          buttons += `<button class="button" data-cancel="${a.id}">Скасувати</button> `;
        }
        if (a.status === "Confirmed" && end <= now) {
          buttons += `<button class="button" data-complete="${a.id}">Завершити</button>`;
        }

        html += `<div class="service">
          <div>
            <strong>${a.startTime.slice(11, 16)}–${a.endTime.slice(11, 16)} · ${escapeHtml(a.serviceName)}</strong>
            <p>${escapeHtml(a.customerName)} (${escapeHtml(a.customerEmail)}) · ${a.price.toFixed(2)} грн · ${STATUS_TEXT[a.status]}</p>
          </div>
          <div>${buttons}</div>
        </div>`;
      });
      $("#schedule-list").html(html);
    })
    .fail(function () {
      $("#schedule-list").text("Не вдалося завантажити розклад.");
    });
}

$("#schedule-date").on("change", loadSchedule);

$("#schedule-list").on("click", "[data-cancel]", function () {
  if (!confirm("Скасувати запис?")) {
    return;
  }
  cancelAppointment($(this).attr("data-cancel"))
    .done(function () {
      loadSchedule();
      $("#schedule-message").text("Запис скасовано.");
    })
    .fail(function (xhr) {
      $("#schedule-message").text((xhr.responseJSON && xhr.responseJSON.detail) || "Не вдалося скасувати запис.");
    });
});

$("#schedule-list").on("click", "[data-complete]", function () {
  completeAppointment($(this).attr("data-complete"))
    .done(function () {
      loadSchedule();
      $("#schedule-message").text("Запис завершено.");
    })
    .fail(function (xhr) {
      $("#schedule-message").text((xhr.responseJSON && xhr.responseJSON.detail) || "Не вдалося завершити запис.");
    });
});

fillCategories().always(function () {
  if (businessId) {
    $("#list-view").attr("hidden", true);
    $("#business-view").attr("hidden", false);
    $("#schedule-date").val(today());
    loadProfile();
  } else {
    showList();
  }
});
