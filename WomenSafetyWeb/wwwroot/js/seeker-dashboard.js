/* Dashboard: SOS, Live alert, Helper status and My requests. */
(function () {
    var $ = SS.$, esc = SS.esc, helpers = SS.helpers, TIPS = SS.TIPS;

    function render() {
        var live = SS.get("live");
        var welcomeName = $("wName");
        welcomeName.textContent = welcomeName.dataset.userName || SS.get("profile").name;
        $("reqRowsHome").innerHTML = SS.reqRowsHtml(SS.get("reqs"));
        $("helperRowsHome").innerHTML = SS.helperRowsHtml(live);
        if (!live) return;

        var f = SS.flags(live);
        var hl = helpers.map(function (h, i) {
            return "<div class='lr'><span>" + h.id + " \u00b7 " + h.name + " \u00b7 " + h.dist + "</span><span class='tag " + f.cls + "'>" + SS.helperStatus(live, i) + "</span></div>";
        }).join("");
        var tips = (TIPS[live.type] || TIPS.Other).now.slice(0, 3).map(function (t) { return "<li>" + t + "</li>"; }).join("");

        $("liveBody").innerHTML =
            "<div class='lalert" + (f.nf ? " bad" : f.done ? " ok" : "") + "'>" +
            "<div class='lhead'><span class='ltitle'>" + (f.done ? "" : "<span class='dot'></span>") + "Live alert</span>" +
            "<span class='tag " + f.cls + "'>" + live.status + "</span></div>" +
            "<p class='lact'>" + (f.nf ? "Request not fulfilled" : f.done ? "Issue resolved" : live.status === "Pending" ? "Action: waiting for a helper" : "Action: helpers notified") + "</p>" +
            "<p class='sub'>Type: " + esc(live.type) + "</p><p class='sub'>Location: " + esc(live.loc) + "</p>" +
            "<p class='sub'>Description: " + esc(live.desc || "No details added") + "</p>" + hl +
            (f.done ? "<p class='sub' style='margin-top:8px'>Moved to Request history with helper details.</p>"
                    : "<div class='ltips'><strong>What to do now</strong><ul>" + tips + "</ul></div>") + "</div>";
    }

    $("sosBtn").onclick = function () {
        $("time").value = new Date().toLocaleString("en-GB", { dateStyle: "medium", timeStyle: "short" });
        $("dlg").showModal();
    };
    $("cancel").onclick = function () { $("dlg").close(); };

    $("send").onclick = function () {
        var reqs = SS.get("reqs");
        var nums = reqs.map(function (r) { return parseInt(r.id.slice(2), 10); });
        var id = "R-" + (Math.max.apply(null, nums.concat([1042])) + 1);
        var type = $("type").value;
        reqs.unshift({
            id: id, type: type, status: "Active", hName: helpers[0].name, hId: helpers[0].id,
            date: new Date().toLocaleString("en-GB", { day: "2-digit", month: "short", year: "numeric", hour: "2-digit", minute: "2-digit" })
        });
        SS.set("reqs", reqs);
        SS.set("live", { id: id, loc: $("loc").value, desc: $("desc").value, type: type, status: "Active" });
        SS.set("tipType", type);
        $("desc").value = "";
        $("dlg").close();
        render();
        $("live").scrollIntoView({ behavior: "smooth" });
    };

    SS.bindActions(render);
    render();
})();
