/* Request history: closed requests with helper name and ID. */
(function () {
    var $ = SS.$, esc = SS.esc;
    var rows = SS.get("reqs").filter(SS.closed);
    $("histRows").innerHTML = rows.map(function (r) {
        return "<tr><td>" + r.id + "</td><td>" + esc(r.date) + "</td><td>" + esc(r.type) + "</td><td>" + esc(r.hName || "-") +
            "</td><td>" + (r.hId || "-") + "</td><td><span class='tag " + (r.status === "Resolved" ? "ok" : "bad") + "'>" + r.status + "</span></td></tr>";
    }).join("") || "<tr><td colspan='6' class='empty'>No past requests yet.</td></tr>";
})();
