/* Feedback for a helper: half-star rating (4.5) and description. */
(function () {
    var $ = SS.$, esc = SS.esc, helpers = SS.helpers;
    var rate = 4.5, fbs = SS.get("fbs");

    function starsHtml(v) {
        return "<span class='stars sm'><span class='fill' style='width:" + (v / 5 * 100) + "%'>\u2605\u2605\u2605\u2605\u2605</span>\u2605\u2605\u2605\u2605\u2605</span>";
    }
    function setRate(v) {
        rate = Math.min(5, Math.max(0.5, v));
        $("starFill").style.width = (rate / 5 * 100) + "%";
        $("rNum").textContent = rate.toFixed(1);
        $("stars").setAttribute("aria-valuenow", rate);
        $("stars").setAttribute("aria-valuetext", rate.toFixed(1) + " out of 5");
    }
    function renderList() {
        $("fbList").innerHTML = fbs.length ? "<h2 style='margin-top:18px'>Your feedback</h2>" + fbs.map(function (f) {
            return "<div class='crow'><div><strong>" + esc(f.name) + "</strong> <span class='tag'>" + f.id + "</span><br>" +
                starsHtml(f.rate) + " <strong>" + f.rate.toFixed(1) + "</strong><br><span class='sub'>" + esc(f.desc) + "</span></div></div>";
        }).join("") : "";
    }

    $("stars").addEventListener("click", function (e) {
        var r = this.getBoundingClientRect();
        setRate(Math.ceil((e.clientX - r.left) / r.width * 10) / 2);
    });
    $("stars").addEventListener("keydown", function (e) {
        if (e.key === "ArrowRight" || e.key === "ArrowUp") { e.preventDefault(); setRate(rate + 0.5); }
        else if (e.key === "ArrowLeft" || e.key === "ArrowDown") { e.preventDefault(); setRate(rate - 0.5); }
    });
    $("sendFb").onclick = function () {
        var d = $("fbDesc").value.trim();
        if (!d) { $("fbDesc").focus(); $("fbMsg").textContent = "Please write a short description."; return; }
        var h = helpers[+$("fbHelper").value];
        fbs.unshift({ id: h.id, name: h.name, rate: rate, desc: d });
        SS.set("fbs", fbs);
        $("fbDesc").value = "";
        $("fbMsg").textContent = "Thank you! Your feedback was sent.";
        renderList();
    };
    renderList();
})();
