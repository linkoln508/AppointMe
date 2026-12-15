let allBusinesses = [];
let currentPage = 1;
let currentCategory = "all";
const PAGE_SIZE = 10;

// одна страница бизнесов
function loadPage(page) {
  getBusinesses(page, PAGE_SIZE, currentCategory)
    .done(function (result) {
      currentPage = result.page;
      allBusinesses = result.items;
      drawBusinesses(allBusinesses);
      drawPager(result);
    })
    .fail(function () {
      $("#content").text("Не вдалося завантажити дані");
    });
}

// кнопки страниц
function drawPager(result) {
  if (result.totalPages <= 1) {
    $("#pager").empty();
    return;
  }
  $("#pager").html(`
    <button class="button" data-page="${result.page - 1}" ${result.page === 1 ? "disabled" : ""}>← Назад</button>
    <span>Сторінка ${result.page} з ${result.totalPages}</span>
    <button class="button" data-page="${result.page + 1}" ${result.page === result.totalPages ? "disabled" : ""}>Далі →</button>
  `);
}

function drawBusinesses(list) {
  if (list.length === 0) {
    $("#content").text("У цій категорії поки немає бізнесів.");
    return;
  }
  $("#content").html("<div id='businesses'></div>");
      list.forEach(function (b) {
           $("#businesses").append(`
          <div class='card'>
            <h3><a href='pages/business.html?id=${b.id}'>${escapeHtml(b.name)}</a></h3>
            <p>${escapeHtml(b.categoryName)} · ${escapeHtml(b.city)}</p>
          </div>
        `);
      });
}

$(function () {
  getCategories()
    .done(function (categories) {
      let buttons = `<button class="button" data-category="all">Усі</button>`;
      categories.forEach(function (c) {
        buttons += `<button class="button" data-category="${c.id}">${escapeHtml(c.name)}</button>`;
      });
      $("#categories").html(buttons);
    });

  loadPage(1);
});

// категорию фильтрует сервер, начинаем с 1-й страницы
$("#categories").on("click", "[data-category]", function () {
  currentCategory = $(this).attr("data-category");
  loadPage(1);
});

$("#pager").on("click", "[data-page]", function () {
  loadPage(Number($(this).attr("data-page")));
});