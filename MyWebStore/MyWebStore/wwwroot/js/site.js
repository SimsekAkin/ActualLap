// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// This function will automatically dismiss alert messages after a specified time. It looks for elements with the attribute `data-auto-dismiss="true"` 
// and fades them out after 4 seconds, then removes them from the DOM after the fade-out transition is complete.
document.addEventListener("DOMContentLoaded", function () {
	var alerts = document.querySelectorAll("[data-auto-dismiss='true']");// Select all alert elements that should be auto-dismissed.

	alerts.forEach(function (alertElement) {
		setTimeout(function () {// After 3 seconds, start the fade-out process.
			alertElement.style.transition = "opacity 0.5s ease";// Apply a CSS transition for smooth fading.
			alertElement.style.opacity = "0";// Set opacity to 0 to start fading

			setTimeout(function () {// After the fade-out transition (0.5 seconds), remove the alert element from the DOM.
				alertElement.remove();
			}, 500);//Wait for the fade-out transition to complete before removing the element.
		}, 3000);// Wait for 3 seconds before starting the fade-out process.
	});
});
