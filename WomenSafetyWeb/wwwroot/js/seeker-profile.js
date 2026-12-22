/* Profile: view, edit, save, cancel. Password is never shown. */
(function () {
    var $ = SS.$;
    var map = { pName: "name", pPhone: "phone", pCity: "city", pGender: "gender", pEmail: "email" };
    var ids = Object.keys(map), snap = {};

    function fill() {
        var p = SS.get("profile");
        ids.forEach(function (i) { $(i).value = p[map[i]]; });
    }
    function setEdit(on) {
        ids.forEach(function (i) { $(i).disabled = !on; });
        $("editP").hidden = on; $("saveP").hidden = !on; $("cancelP").hidden = !on;
        if (on) { ids.forEach(function (i) { snap[i] = $(i).value; }); $("pName").focus(); }
    }

    $("editP").onclick = function () { $("pMsg").textContent = ""; setEdit(true); };
    $("cancelP").onclick = function () { ids.forEach(function (i) { $(i).value = snap[i]; }); $("pMsg").textContent = ""; setEdit(false); };
    $("saveP").onclick = function () {
        if (!$("pName").value.trim()) { $("pName").focus(); $("pMsg").textContent = "Please enter your name."; return; }
        if (!/^\S+@\S+\.\S+$/.test($("pEmail").value.trim())) { $("pEmail").focus(); $("pMsg").textContent = "Please enter a valid email."; return; }
        var p = {};
        ids.forEach(function (i) { p[map[i]] = $(i).value.trim(); });
        SS.set("profile", p);
        $("avInit").textContent = p.name.charAt(0).toUpperCase();
        $("pMsg").textContent = "Profile saved.";
        setEdit(false);
    };

    function renderContacts() {
        $("pContacts").innerHTML = SS.get("contacts").map(function (c) {
            return "<div class='crow'><div><strong>" + SS.esc(c.name) + "</strong> <span class='tag'>" + SS.esc(c.rel) + "</span><br><span class='sub'>" + SS.esc(c.phone) + "</span></div></div>";
        }).join("") || "<p class='empty'>No emergency contacts added yet.</p>";
    }

    fill();
    renderContacts();
    setEdit(false);
})();
