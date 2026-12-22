/* My requests page: active requests with Mark resolved / Pending / Not fulfilled. */
(function () {
    function render() { SS.$("reqRows").innerHTML = SS.reqRowsHtml(SS.get("reqs")); }
    SS.bindActions(render);
    render();
})();
