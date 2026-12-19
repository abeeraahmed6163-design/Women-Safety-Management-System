/* Emergency contacts, family and friends. */
(function () {
    var $ = SS.$, esc = SS.esc;
    var contacts = SS.get("contacts");

    function render() {
        $("cList").innerHTML = contacts.map(function (c, i) {
            return "<div class='crow'><div><strong>" + esc(c.name) + "</strong> <span class='tag'>" + esc(c.rel) + "</span><br><span class='sub'>" +
                esc(c.phone) + "</span></div><button class='btn ghost' data-del='" + i + "'>Remove</button></div>";
        }).join("") || "<p class='empty'>No contacts yet. Add someone you trust.</p>";
    }
    $("addC").onclick = function () {
        var n = $("cName").value.trim(), p = $("cPhone").value.trim();
        if (!n || !p) { (n ? $("cPhone") : $("cName")).focus(); return; }
        contacts.push({ name: n, phone: p, rel: $("cRel").value });
        SS.set("contacts", contacts);
        $("cName").value = ""; $("cPhone").value = "";
        render();
    };
    $("cList").addEventListener("click", function (e) {
        var d = e.target.getAttribute("data-del");
        if (d !== null) { contacts.splice(+d, 1); SS.set("contacts", contacts); render(); }
    });
    render();
})();
