function getBusinesses(page, pageSize, categoryId) {
  let url = API_URL + "/api/businesses?page=" + page + "&pageSize=" + pageSize;
  if (categoryId !== "all") {
    url += "&categoryId=" + categoryId;
  }
  return $.getJSON(url);
}

function getCategories() {
  return $.getJSON(API_URL + "/api/categories");
}

function getBusinessById(id) {
  return $.getJSON(API_URL + "/api/businesses/" + id);
}

function registerUser(data) {
  return $.ajax({
    url: API_URL + "/api/auth/register",
    method: "POST",
    contentType: "application/json",
    data: JSON.stringify(data)
  });
}

function loginUser(data) {
  return $.ajax({
    url: API_URL + "/api/auth/login",
    method: "POST",
    contentType: "application/json",
    data: JSON.stringify(data)
  });
}

// пока без кнопок страниц: берём первые 100, отдаём только items
function getAdminUsers() {
  return $.getJSON(API_URL + "/api/admin/users?page=1&pageSize=100")
    .then(function (result) { return result.items; });
}

function blockUser(id) {
  return $.ajax({ url: API_URL + "/api/admin/users/" + id + "/block", method: "POST" });
}

function unblockUser(id) {
  return $.ajax({ url: API_URL + "/api/admin/users/" + id + "/unblock", method: "POST" });
}

function getAdminBusinesses() {
  return $.getJSON(API_URL + "/api/admin/businesses?page=1&pageSize=100")
    .then(function (result) { return result.items; });
}

function deactivateBusiness(id) {
  return $.ajax({ url: API_URL + "/api/admin/businesses/" + id + "/deactivate", method: "POST" });
}

function activateBusiness(id) {
  return $.ajax({ url: API_URL + "/api/admin/businesses/" + id + "/activate", method: "POST" });
}

function getSlots(businessId, serviceId, date) {
  return $.getJSON( API_URL + "/api/businesses/" + businessId + "/services/" + serviceId + "/slots?date=" + date);
}

function createAppointment(data) {
  return $.ajax({
    url: API_URL + "/api/appointments",
    method: "POST",
    contentType: "application/json",
    data: JSON.stringify(data)
  });
}

function getMyAppointments(scope) {
  return $.getJSON(API_URL + "/api/me/appointments?scope=" + scope + "&page=1&pageSize=100")
    .then(function (result) { return result.items; });
}

function cancelAppointment(id) {
  return $.ajax({ url: API_URL + "/api/appointments/" + id + "/cancel", method: "POST" });
}

