document.addEventListener("DOMContentLoaded", () => {

    const search = document.getElementById("search");
    const experience = document.getElementById("experience");
    const corp = document.getElementById("corp");

    function loadData() {
        const params = new URLSearchParams({
            search: search.value,
            experience: experience.value,
            corp: corp.value
        });

        fetch(`/Admin/FilterApplicants?${params}`)
            .then(r => r.text())
            .then(html => {
                document.getElementById("tableContainer").innerHTML = html;
            });
    }

    search.addEventListener("input", loadData);
    experience.addEventListener("change", loadData);
    corp.addEventListener("change", loadData);
});
