/* SafeHer seeker: shared logic for every seeker page.
   Works on any page: elements a page does not have are skipped.
   Data is kept in the browser (localStorage) so pages stay in sync until the database is connected. */
var KEY = "safeher.seeker.v1";
var reqs = [{id:"R-1042",date:"02 Dec 2026, 09:15",type:"Being followed",status:"Resolved",hName:"Sana Malik",hId:"H-21"},{id:"R-1017",date:"19 Nov 2026, 18:40",type:"Unsafe place",status:"Resolved",hName:"Hira Aslam",hId:"H-08"}];
var helpers = [{id:"H-21",name:"Sana Malik",dist:"0.4 km",ph:"0300 1234567"},{id:"H-08",name:"Hira Aslam",dist:"0.9 km",ph:"0321 7654321"}];
var live = null;
var contacts = [{name:"Amma",phone:"0300 5551234",rel:"Mother"}];
var fbs = [];
var profile = {};
var complaints = [];
(function load(){
  try {
    var d = JSON.parse(localStorage.getItem(KEY) || "null");
    if (d) {
      if (d.reqs) reqs = d.reqs;
      if ("live" in d) live = d.live;
      if (d.contacts) contacts = d.contacts;
      if (d.fbs) fbs = d.fbs;
      if (d.profile) profile = d.profile;
      if (d.complaints) complaints = d.complaints;
    }
  } catch (e) {}
})();
function save(){
  try { localStorage.setItem(KEY, JSON.stringify({reqs:reqs, live:live, contacts:contacts, fbs:fbs, profile:profile, complaints:complaints})); } catch (e) {}
}

/* $(id) returns the element, or a harmless stand-in when the current page does not have it */
var stubs = {};
function mk(){
  return {style:{}, innerHTML:"", textContent:"", value:"", hidden:false, disabled:false,
    classList:{toggle:function(){}, add:function(){}, remove:function(){}, contains:function(){return false}},
    setAttribute:function(){}, getAttribute:function(){return null}, addEventListener:function(){},
    focus:function(){}, showModal:function(){}, close:function(){}, scrollIntoView:function(){}};
}
var $ = function(i){ return document.getElementById(i) || stubs[i] || (stubs[i] = mk()); };

function esc(s){return String(s).replace(/[&<>"]/g,function(c){return{"&":"&amp;","<":"&lt;",">":"&gt;",'"':"&quot;"}[c]})}
function render(){
  $("reqRows").innerHTML=reqs.filter(function(r){return r.status!=="Resolved"&&r.status!=="Not fulfilled"}).map(function(r){
    var ok=r.status==="Resolved";
    return "<tr><td>"+r.id+"</td><td>"+r.date+"</td><td>"+esc(r.type)+"</td><td><span class='tag "+(ok?"ok":"warn")+"'>"+r.status+"</span></td><td>"+"<div class='acts'><button class='btn' data-res='"+r.id+"'>Mark resolved</button><button class='btn ghost' data-pend='"+r.id+"'>Pending</button><button class='btn ghost' data-nf='"+r.id+"'>Not fulfilled</button></div></td></tr>";
  }).join("");
  if(!$("reqRows").innerHTML)$("reqRows").innerHTML="<tr><td colspan='5' class='empty'>No active requests.</td></tr>";
  $("reqRowsHome").innerHTML=$("reqRows").innerHTML;
  $("histRows").innerHTML=reqs.filter(function(r){return r.status==="Resolved"||r.status==="Not fulfilled"}).map(function(r){return "<tr><td>"+r.id+"</td><td>"+r.date+"</td><td>"+esc(r.type)+"</td><td>"+esc(r.hName||"-")+"</td><td>"+(r.hId||"-")+"</td><td><span class='tag "+(r.status==="Resolved"?"ok":"bad")+"'>"+r.status+"</span></td></tr>"}).join("")||"<tr><td colspan='6' class='empty'>No past requests yet.</td></tr>";
  $("cList").innerHTML=contacts.map(function(c,i){return "<div class='crow'><div><strong>"+esc(c.name)+"</strong> <span class='tag'>"+c.rel+"</span><br><span class='sub'>"+esc(c.phone)+"</span></div><button class='btn ghost' data-del='"+i+"'>Remove</button></div>"}).join("")||"<p class='empty'>No contacts yet. Add someone you trust.</p>";
  $("pContacts").innerHTML=contacts.map(function(c){return "<div class='crow'><div><strong>"+esc(c.name)+"</strong> <span class='tag'>"+esc(c.rel)+"</span><br><span class='sub'>"+esc(c.phone)+"</span></div></div>"}).join("")||"<p class='empty'>No emergency contacts added yet.</p>";
  if(live){
    var done=live.status==="Resolved"||live.status==="Not fulfilled",nf=live.status==="Not fulfilled";
    var hl=helpers.map(function(h,i){var st=nf?"Not fulfilled":done?"Resolved":(i===0?"On the way":"Notified");return "<div class='lr'><span>"+h.id+" · "+h.name+" · "+h.dist+"</span><span class='tag "+(nf?"bad":done?"ok":"warn")+"'>"+st+"</span></div>"}).join("");
    var nowTips=(TIPS[live.type]||TIPS.Other).now.slice(0,3).map(function(t){return "<li>"+t+"</li>"}).join("");
    $("liveBody").innerHTML="<div class='lalert"+(nf?" bad":done?" ok":"")+"'><div class='lhead'><span class='ltitle'>"+(done?"":"<span class='dot'></span>")+"Live alert</span><span class='tag "+(nf?"bad":done?"ok":"warn")+"'>"+live.status+"</span></div><p class='lact'>"+(nf?"Request not fulfilled":done?"Issue resolved":live.status==="Pending"?"Action: waiting for a helper":"Action: helpers notified")+"</p><p class='sub'>Type: "+esc(live.type)+"</p><p class='sub'>Location: "+esc(live.loc)+"</p><p class='sub'>Description: "+esc(live.desc||"No details added")+"</p>"+hl+(done?"<p class='sub' style='margin-top:8px'>Moved to Request history with helper details.</p>":"<div class='ltips'><strong>What to do now</strong><ul>"+nowTips+"</ul></div>")+"</div>";
    $("helperRows").innerHTML=helpers.map(function(h,i){
      var st=nf?"Not fulfilled":done?"Resolved":(i===0?"On the way":"Notified");
      return "<tr><td>"+h.id+"</td><td>"+h.name+"</td><td>"+h.dist+"</td><td>"+h.ph+"</td><td><span class='tag "+(nf?"bad":done?"ok":"warn")+"'>"+st+"</span></td></tr>";
    }).join("");
    $("helperRowsHome").innerHTML=$("helperRows").innerHTML;
  }
}
var _render = render; render = function(){ _render(); save(); };
$("sosBtn").onclick=function(){
  $("time").value=new Date().toLocaleString("en-GB",{dateStyle:"medium",timeStyle:"short"});
  $("dlg").showModal();
};
$("cancel").onclick=function(){$("dlg").close()};
$("send").onclick=function(){
  var id="R-"+(1043+reqs.length-2);
  live={id:id,loc:$("loc").value,desc:$("desc").value,type:$("type").value,status:"Active"};tipType=$("type").value;renderTips();
  reqs.unshift({id:id,date:new Date().toLocaleString("en-GB",{day:"2-digit",month:"short",year:"numeric",hour:"2-digit",minute:"2-digit"}),type:$("type").value,status:"Active",hName:helpers[0].name,hId:helpers[0].id});
  $("desc").value="";$("dlg").close();render();
  $("live").scrollIntoView({behavior:"smooth"});
};
document.addEventListener("click",function(e){
  var a=e.target;if(!a||!a.getAttribute)return;
  var map={"data-res":"Resolved","data-pend":"Pending","data-nf":"Not fulfilled"},id=null,st=null;
  for(var k in map){var v=a.getAttribute(k);if(v){id=v;st=map[k]}}
  if(!id)return;
  reqs.forEach(function(r){if(r.id===id)r.status=st});
  if(live&&live.id===id)live.status=st;
  render();
});
$("addC").onclick=function(){
  var n=$("cName").value.trim(),p=$("cPhone").value.trim();
  if(!n||!p){(n?$("cPhone"):$("cName")).focus();return}
  contacts.push({name:n,phone:p,rel:$("cRel").value});
  $("cName").value="";$("cPhone").value="";render();
};
$("cList").addEventListener("click",function(e){
  var d=e.target.getAttribute("data-del");
  if(d!==null){contacts.splice(+d,1);render()}
});
var PF=["pName","pPhone","pCity","pGender","pEmail"],snap={};
function setEdit(on){
  PF.forEach(function(i){$(i).disabled=!on});
  $("editP").hidden=on;$("saveP").hidden=!on;$("cancelP").hidden=!on;
  if(on){PF.forEach(function(i){snap[i]=$(i).value});$("pName").focus()}
}
$("editP").onclick=function(){$("pMsg").textContent="";setEdit(true)};
$("cancelP").onclick=function(){PF.forEach(function(i){$(i).value=snap[i]});$("pMsg").textContent="";setEdit(false)};
setEdit(false);
var TIPS={
"Harassment":{call:[["Police 15","15"],["Women helpline 1043","1043"]],now:["Move to a busy, well-lit place with people around.","Say “stop” clearly and loudly. You don’t owe anyone politeness.","If it’s safe, note the time, place, and what the person looks like.","Call 15 if you feel threatened."],after:["Save messages, photos, and screenshots as evidence.","Report it to the police or the women helpline.","Tell someone you trust what happened."]},
"Being followed":{call:[["Police 15","15"]],now:["Don’t go home or to a quiet place.","Head to a shop, cafe, petrol station, or crowd.","Cross the street or change direction once to check.","Stay on a call with someone and tell them where you are."],after:["Write down what the person or vehicle looked like.","Share it with the police and your helper.","Next time, share your live location before you travel."]},
"Medical":{call:[["Rescue 1122","1122"],["Edhi 115","115"]],now:["Call 1122 right away and give your exact location.","Stay on the line and follow what they tell you.","For bleeding, press firmly on the wound with a clean cloth.","Don’t move someone with a serious injury unless they’re in danger."],after:["Keep ID and any medical records ready for the hospital.","Tell your family or emergency contact."]},
"Unsafe place":{call:[["Police 15","15"]],now:["Leave calmly toward a lit area with people.","Avoid alleys and shortcuts.","Share your live location with a trusted contact.","Call 15 if anyone threatens you."],after:["Report the place so it can be patrolled.","Avoid going there alone after dark."]},
"Cyber harassment":{call:[["FIA cyber crime 1991","1991"]],now:["Don’t reply or argue with the person.","Take screenshots of messages, profiles, and links.","Block the account and report it on the app.","Tell someone you trust so you’re not alone with it."],after:["Report it to FIA cyber crime on 1991.","Change your passwords and turn on two-step login.","Keep every screenshot until the case is closed."]},
"Other":{call:[["Police 15","15"],["Rescue 1122","1122"]],now:["Stay calm and move to a safe, public place.","Keep your phone charged and your location shared.","Follow your helper’s instructions.","Call 15 or 1122 if life is in danger."],after:["Write down what happened while you remember it.","Tell a trusted contact."]}
};
var tipType="Harassment";
function renderTips(){
  $("tipChips").innerHTML=Object.keys(TIPS).map(function(k){return "<button class='chip' data-tip='"+k+"' aria-pressed='"+(k===tipType)+"'>"+k+"</button>"}).join("");
  var t=TIPS[tipType];
  var li=function(a){return a.map(function(x){return "<li>"+x+"</li>"}).join("")};
  $("tipBody").innerHTML="<div class='tip' style='margin-bottom:12px'><strong>Do this now</strong><ul>"+li(t.now)+"</ul><div class='row'>"+t.call.map(function(c){return "<a class='btn' href='tel:"+c[1]+"'>"+c[0]+"</a>"}).join("")+"</div></div>";
}
$("tipChips").addEventListener("click",function(e){var k=e.target.getAttribute("data-tip");if(k){tipType=k;renderTips()}});
renderTips();
var rate=4.5,fbs=[];
function starsHtml(v){return "<span class='stars sm'><span class='fill' style='width:"+(v/5*100)+"%'>★★★★★</span>★★★★★</span>"}
function setRate(v){rate=Math.min(5,Math.max(0.5,v));$("starFill").style.width=(rate/5*100)+"%";$("rNum").textContent=rate.toFixed(1);$("stars").setAttribute("aria-valuenow",rate);$("stars").setAttribute("aria-valuetext",rate.toFixed(1)+" out of 5")}
$("stars").addEventListener("click",function(e){var r=this.getBoundingClientRect();setRate(Math.ceil((e.clientX-r.left)/r.width*10)/2)});
$("stars").addEventListener("keydown",function(e){if(e.key==="ArrowRight"||e.key==="ArrowUp"){e.preventDefault();setRate(rate+0.5)}else if(e.key==="ArrowLeft"||e.key==="ArrowDown"){e.preventDefault();setRate(rate-0.5)}});
function renderFb(){
  $("fbList").innerHTML=fbs.length?"<h2 style='margin-top:18px'>Your feedback</h2>"+fbs.map(function(f){return "<div class='crow'><div><strong>"+esc(f.h.name)+"</strong> <span class='tag'>"+f.h.id+"</span><br>"+starsHtml(f.rate)+" <strong>"+f.rate.toFixed(1)+"</strong><br><span class='sub'>"+esc(f.desc)+"</span></div></div>"}).join(""):"";
}
$("sendFb").onclick=function(){
  var d=$("fbDesc").value.trim();
  if(!d){$("fbDesc").focus();$("fbMsg").textContent="Please write a short description.";return}
  fbs.unshift({h:helpers[+$("fbHelper").value],rate:rate,desc:d});
  $("fbDesc").value="";$("fbMsg").textContent="Thank you! Your feedback was sent.";renderFb();
};
var _renderFb = renderFb; renderFb = function(){ _renderFb(); save(); };

$("saveP").onclick = function(){
  var n = $("pName").value.trim();
  if (!n) { $("pName").focus(); $("pMsg").textContent = "Please enter your name."; return; }
  if (!/^\S+@\S+\.\S+$/.test($("pEmail").value.trim())) { $("pEmail").focus(); $("pMsg").textContent = "Please enter a valid email."; return; }
  PF.forEach(function(i){ profile[i] = $(i).value; });
  $("wName").textContent = n; $("avInit").textContent = n.charAt(0).toUpperCase();
  $("pMsg").textContent = "Profile saved."; setEdit(false); save();
};
function applyProfile(){
  PF.forEach(function(i){ var el = document.getElementById(i); if (el && profile[i] !== undefined) el.value = profile[i]; });
  var n = profile.pName || "Ayesha";
  $("wName").textContent = n; $("avInit").textContent = n.charAt(0).toUpperCase();
}
if (live && TIPS[live.type]) { tipType = live.type; renderTips(); }

/* ---- Complaints (header button, Complaints page and the form) ---- */
var CMP_FIELDS = ["cmpRef", "cmpHelper", "cmpSubject", "cmpDesc"];
function cmpReset(){
  CMP_FIELDS.forEach(function(i){ $(i).value = ""; });
  $("cmpType").selectedIndex = 0; $("cmpMsg").textContent = ""; $("cmpSend").disabled = false;
}
function openCmp(){ $("cmpMsg").textContent = ""; $("complaintDlg").showModal(); }
function renderComplaints(){
  $("cmpRows").innerHTML = complaints.map(function(c){
    return "<tr><td>"+c.id+"</td><td>"+c.date+"</td><td>"+esc(c.type)+"</td><td>"+esc(c.subject)+"</td><td>"+esc(c.ref||"-")+" / "+esc(c.helper||"-")+"</td><td><span class='tag warn'>"+c.status+"</span></td></tr>";
  }).join("") || "<tr><td colspan='6' class='empty'>No complaints yet.</td></tr>";
  save();
}
$("complaintBtn").onclick = openCmp;
$("newCmp").onclick = openCmp;
$("cmpCancel").onclick = function(){ $("complaintDlg").close(); };
$("cmpSend").onclick = function(){
  var s = $("cmpSubject").value.trim(), d = $("cmpDesc").value.trim();
  if (!s) { $("cmpSubject").focus(); $("cmpMsg").textContent = "Please add a short subject."; return; }
  if (!d) { $("cmpDesc").focus(); $("cmpMsg").textContent = "Please describe what happened."; return; }
  var id = "C-" + (2001 + complaints.length);
  complaints.unshift({id:id, date:new Date().toLocaleString("en-GB",{day:"2-digit",month:"short",year:"numeric",hour:"2-digit",minute:"2-digit"}),
    type:$("cmpType").value, ref:$("cmpRef").value.trim(), helper:$("cmpHelper").value.trim(), subject:s, desc:d, status:"Submitted"});
  renderComplaints();
  $("cmpSend").disabled = true;
  $("cmpMsg").textContent = "Thank you. Your complaint " + id + " was submitted.";
  setTimeout(function(){ $("complaintDlg").close(); cmpReset(); }, 1400);
};
renderComplaints();
renderFb();
render();
applyProfile();
