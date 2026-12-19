/* Shared helpers, sample data and storage for all SafetySeeker pages.
   Data is kept in the browser (localStorage) until a real database/API is connected. */
var SS = (function () {
    var $ = function (id) { return document.getElementById(id); };
    var esc = function (s) {
        return String(s).replace(/[&<>"]/g, function (c) {
            return { "&": "&amp;", "<": "&lt;", ">": "&gt;", '"': "&quot;" }[c];
        });
    };

    var helpers = [
        { id: "H-21", name: "Sana Malik", dist: "0.4 km", ph: "0300 1234567" },
        { id: "H-08", name: "Hira Aslam", dist: "0.9 km", ph: "0321 7654321" }
    ];

    var TIPS = {
        "Harassment": { call: [["Police 15", "15"], ["Women helpline 1043", "1043"]],
            now: ["Move to a busy, well-lit place with people around.", "Say \u201cstop\u201d clearly and loudly. You don\u2019t owe anyone politeness.", "If it\u2019s safe, note the time, place, and what the person looks like.", "Call 15 if you feel threatened."] },
        "Being followed": { call: [["Police 15", "15"]],
            now: ["Don\u2019t go home or to a quiet place.", "Head to a shop, cafe, petrol station, or crowd.", "Cross the street or change direction once to check.", "Stay on a call with someone and tell them where you are."] },
        "Medical": { call: [["Rescue 1122", "1122"], ["Edhi 115", "115"]],
            now: ["Call 1122 right away and give your exact location.", "Stay on the line and follow what they tell you.", "For bleeding, press firmly on the wound with a clean cloth.", "Don\u2019t move someone with a serious injury unless they\u2019re in danger."] },
        "Unsafe place": { call: [["Police 15", "15"]],
            now: ["Leave calmly toward a lit area with people.", "Avoid alleys and shortcuts.", "Share your live location with a trusted contact.", "Call 15 if anyone threatens you."] },
        "Cyber harassment": { call: [["FIA cyber crime 1991", "1991"]],
            now: ["Don\u2019t reply or argue with the person.", "Take screenshots of messages, profiles, and links.", "Block the account and report it on the app.", "Tell someone you trust so you\u2019re not alone with it."] },
        "Other": { call: [["Police 15", "15"], ["Rescue 1122", "1122"]],
            now: ["Stay calm and move to a safe, public place.", "Keep your phone charged and your location shared.", "Follow your helper\u2019s instructions.", "Call 15 or 1122 if life is in danger."] }
    };

    var DEF = {
        reqs: [
            { id: "R-1042", date: "02 Dec 2026, 09:15", type: "Being followed", status: "Resolved", hName: "Sana Malik", hId: "H-21" },
            { id: "R-1017", date: "19 Nov 2026, 18:40", type: "Unsafe place", status: "Resolved", hName: "Hira Aslam", hId: "H-08" }
        ],
        contacts: [{ name: "Amma", phone: "0300 5551234", rel: "Mother" }],
        live: null,
        tipType: "Harassment",
        fbs: [],
        profile: { name: "Ayesha", phone: "0300 1112233", city: "Lahore", gender: "Female", email: "ayesha@example.com" }
    };

    function get(k) {
        try {
            var v = localStorage.getItem("ss_" + k);
            if (v !== null) return JSON.parse(v);
        } catch (e) { }
        return JSON.parse(JSON.stringify(DEF[k]));
    }
    function set(k, v) {
        try { localStorage.setItem("ss_" + k, JSON.stringify(v)); } catch (e) { }
    }
    function closed(r) { return r.status === "Resolved" || r.status === "Not fulfilled"; }

    function actions(id) {
        return "<div class='acts'><button class='btn' data-res='" + id + "'>Mark resolved</button>" +
            "<button class='btn ghost' data-pend='" + id + "'>Pending</button>" +
            "<button class='btn ghost' data-nf='" + id + "'>Not fulfilled</button></div>";
    }
    function reqRowsHtml(reqs) {
        var open = reqs.filter(function (r) { return !closed(r); });
        if (!open.length) return "<tr><td colspan='5' class='empty'>No active requests.</td></tr>";
        return open.map(function (r) {
            return "<tr><td>" + r.id + "</td><td>" + esc(r.date) + "</td><td>" + esc(r.type) + "</td>" +
                "<td><span class='tag warn'>" + r.status + "</span></td><td>" + actions(r.id) + "</td></tr>";
        }).join("");
    }
    function flags(live) {
        var nf = live.status === "Not fulfilled", done = live.status === "Resolved" || nf;
        return { nf: nf, done: done, cls: nf ? "bad" : done ? "ok" : "warn" };
    }
    function helperStatus(live, i) {
        var f = flags(live);
        return f.nf ? "Not fulfilled" : f.done ? "Resolved" : (i === 0 ? "On the way" : "Notified");
    }
    function helperRowsHtml(live) {
        if (!live) return "<tr><td colspan='5' class='empty'>Helpers appear here once you send an alert.</td></tr>";
        var cls = flags(live).cls;
        return helpers.map(function (h, i) {
            return "<tr><td>" + h.id + "</td><td>" + h.name + "</td><td>" + h.dist + "</td><td>" + h.ph + "</td>" +
                "<td><span class='tag " + cls + "'>" + helperStatus(live, i) + "</span></td></tr>";
        }).join("");
    }
    /* Mark resolved / Pending / Not fulfilled buttons (data-res, data-pend, data-nf). */
    function bindActions(after) {
        document.addEventListener("click", function (e) {
            var a = e.target;
            if (!a.getAttribute) return;
            var map = { "data-res": "Resolved", "data-pend": "Pending", "data-nf": "Not fulfilled" }, id = null, st = null;
            for (var k in map) { var v = a.getAttribute(k); if (v) { id = v; st = map[k]; } }
            if (!id) return;
            var reqs = get("reqs"), live = get("live");
            reqs.forEach(function (r) { if (r.id === id) r.status = st; });
            if (live && live.id === id) live.status = st;
            set("reqs", reqs); set("live", live);
            after();
        });
    }

    return { $: $, esc: esc, helpers: helpers, TIPS: TIPS, get: get, set: set, closed: closed,
             reqRowsHtml: reqRowsHtml, helperRowsHtml: helperRowsHtml, flags: flags, helperStatus: helperStatus, bindActions: bindActions };
})();
