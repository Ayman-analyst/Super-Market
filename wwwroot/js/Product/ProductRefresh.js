$(document).ready(function () {

    // Get URL from cshtml
    var filterUrl = $("#productTable").data("filter-url");

    // Listen to dropdown change
    $("#categoryDropdown").change(function () {

        var categoryId = $(this).val();

        $.ajax({
            url: filterUrl,
            type: "GET",
            data: { categoryId: categoryId },

            success: function (result) {
                // Replace table with filtered partial
                $("#productTable").html(result);
            },
            error: function (xhr) {
                console.log("AJAX Error:", xhr.responseText);
            }
        });
    });
});
