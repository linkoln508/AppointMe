function getBusinesses(page, pageSize, categoryId, city, sort) {
  let url = API_URL + "/api/businesses?page=" + page + "&pageSize=" + pageSize + "&sort=" + sort;
  if (categoryId !== "all") {
    url += "&categoryId=" + categoryId;
  }
  if (city !== "") {
    url += "&city=" + encodeURIComponent(city);
  }
  return $.getJSON(url);
}

function getCities() {
  return $.getJSON(API_URL + "/api/cities");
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

function getMyBusinesses() {
  return $.getJSON(API_URL + "/api/me/businesses");
}

function createBusiness(data) {
  return $.ajax({
    url: API_URL + "/api/businesses",
    method: "POST",
    contentType: "application/json",
    data: JSON.stringify(data)
  });
}

function updateBusiness(id, data) {
  return $.ajax({
    url: API_URL + "/api/businesses/" + id,
    method: "PUT",
    contentType: "application/json",
    data: JSON.stringify(data)
  });
}

function getServices(businessId) {
  return $.getJSON(API_URL + "/api/businesses/" + businessId + "/services");
}

function createService(businessId, data) {
  return $.ajax({
    url: API_URL + "/api/businesses/" + businessId + "/services",
    method: "POST",
    contentType: "application/json",
    data: JSON.stringify(data)
  });
}

function updateService(businessId, serviceId, data) {
  return $.ajax({
    url: API_URL + "/api/businesses/" + businessId + "/services/" + serviceId,
    method: "PUT",
    contentType: "application/json",
    data: JSON.stringify(data)
  });
}

function getWorkingHours(businessId) {
  return $.getJSON(API_URL + "/api/businesses/" + businessId + "/working-hours");
}

function saveWorkingHours(businessId, days) {
  return $.ajax({
    url: API_URL + "/api/businesses/" + businessId + "/working-hours",
    method: "PUT",
    contentType: "application/json",
    data: JSON.stringify(days)
  });
}

function getBusinessDay(businessId, date) {
  return $.getJSON(API_URL + "/api/businesses/" + businessId + "/appointments?date=" + date);
}

function completeAppointment(id) {
  return $.ajax({ url: API_URL + "/api/appointments/" + id + "/complete", method: "POST" });
}
