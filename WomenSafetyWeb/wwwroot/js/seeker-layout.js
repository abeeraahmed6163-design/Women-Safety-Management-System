/* SafeHer seeker: side menu open/close */
(function(){
  var g = function(i){ return document.getElementById(i); };
  var nav = g("sideNav"), scrim = g("scrim"), b1 = g("burger"), b2 = g("burger2");
  if (!nav || !scrim || !b1) return;
  function toggleNav(o){
    nav.classList.toggle("open", o);
    scrim.classList.toggle("open", o);
    b1.setAttribute("aria-expanded", o);
    b1.setAttribute("aria-label", o ? "Close menu" : "Open menu");
  }
  b1.addEventListener("click", function(){ toggleNav(!nav.classList.contains("open")); });
  if (b2) b2.addEventListener("click", function(){ toggleNav(false); });
  scrim.addEventListener("click", function(){ toggleNav(false); });
  document.addEventListener("keydown", function(e){ if (e.key === "Escape") toggleNav(false); });
  nav.addEventListener("click", function(e){ if (e.target.closest && e.target.closest("a")) toggleNav(false); });
})();
