/* Safety tips that match the emergency type. */
(function () {
    var $ = SS.$, TIPS = SS.TIPS;
    var type = SS.get("tipType");
    if (!TIPS[type]) type = "Harassment";

    function render() {
        $("tipChips").innerHTML = Object.keys(TIPS).map(function (k) {
            return "<button class='chip' data-tip='" + k + "' aria-pressed='" + (k === type) + "'>" + k + "</button>";
        }).join("");
        var t = TIPS[type];
        $("tipBody").innerHTML = "<div class='tip'><strong>Do this now</strong><ul>" +
            t.now.map(function (x) { return "<li>" + x + "</li>"; }).join("") + "</ul><div class='row'>" +
            t.call.map(function (c) { return "<a class='btn' href='tel:" + c[1] + "'>" + c[0] + "</a>"; }).join("") + "</div></div>";
    }
    $("tipChips").addEventListener("click", function (e) {
        var k = e.target.getAttribute("data-tip");
        if (k) { type = k; SS.set("tipType", k); render(); }
    });
    render();
})();
