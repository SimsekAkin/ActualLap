// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// This function will automatically dismiss alert messages after a specified time. It looks for elements with the attribute `data-auto-dismiss="true"` 
// and fades them out after 4 seconds, then removes them from the DOM after the fade-out transition is complete.
document.addEventListener("DOMContentLoaded", function () {
	var alerts = document.querySelectorAll("[data-auto-dismiss='true']");

	alerts.forEach(function (alertElement) {
		setTimeout(function () {
			alertElement.style.transition = "opacity 0.5s ease";
			alertElement.style.opacity = "0";

			setTimeout(function () {
				alertElement.remove();
			}, 500);
		}, 4000);
	});
});
