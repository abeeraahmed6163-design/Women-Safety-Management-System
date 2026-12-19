/* Three-lines menu: open, close, Esc, click outside. */
(function () {
    var $ = SS.$;
    function toggleNav(open) {
        $("sideNav").classList.toggle("open", open);
        $("scrim").classList.toggle("open", open);
        $("burger").setAttribute("aria-expanded", open);
        $("burger").setAttribute("aria-label", open ? "Close menu" : "Open menu");
    }
    $("burger").onclick = function () { toggleNav(!$("sideNav").classList.contains("open")); };
    $("burger2").onclick = function () { toggleNav(false); };
    $("scrim").onclick = function () { toggleNav(false); };
    document.addEventListener("keydown", function (e) { if (e.key === "Escape") toggleNav(false); });
    $("sideNav").addEventListener("click", function (e) { if (e.target.tagName === "A") toggleNav(false); });
    // Profile icon shows the first letter of the user's name
    var nm = (SS.get("profile").name || "A").trim();
    if ($("avInit")) $("avInit").textContent = nm.charAt(0).toUpperCase();
})();
