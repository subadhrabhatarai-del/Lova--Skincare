(function () {
  var burger = document.getElementById('burger'), menu = document.getElementById('menu');
  if (burger && menu) burger.addEventListener('click', function () { menu.classList.toggle('open'); });
  var page = (location.pathname.split('/').pop() || 'Default.aspx').toLowerCase();
  if (menu) [].forEach.call(menu.querySelectorAll('a'), function (a) {
    var h = a.getAttribute('href').toLowerCase();
    if (h === page || (page === '' && h === 'default.aspx')) a.classList.add('active');
  });
  var els = document.querySelectorAll('.reveal');
  if ('IntersectionObserver' in window) {
    var io = new IntersectionObserver(function (en) {
      en.forEach(function (e) {
        if (!e.isIntersecting) return;
        e.target.classList.add('in'); io.unobserve(e.target);
        var c = e.target.querySelectorAll('[data-count]');
        [].forEach.call(c, count);
      });
    }, { threshold: .15 });
    [].forEach.call(els, function (el, i) { el.style.transitionDelay = (i % 4) * 90 + 'ms'; io.observe(el); });
  } else { [].forEach.call(els, function (el) { el.classList.add('in'); }); [].forEach.call(document.querySelectorAll('[data-count]'), count); }
  function count(el) {
    var end = +el.getAttribute('data-count'), t0 = null;
    function step(t) {
      if (!t0) t0 = t;
      var p = Math.min((t - t0) / 1600, 1);
      el.textContent = Math.floor(end * (1 - Math.pow(1 - p, 3))).toLocaleString() + (end === 25000 && p === 1 ? '+' : '');
      if (p < 1) requestAnimationFrame(step);
    }
    requestAnimationFrame(step);
  }
  var sp = document.getElementById('sparkles');
  if (sp) for (var i = 0; i < 18; i++) {
    var s = document.createElement('span'); s.className = 'sp';
    s.style.left = Math.random() * 100 + '%'; s.style.top = Math.random() * 90 + '%';
    s.style.animationDelay = (Math.random() * 3) + 's'; s.style.animationDuration = (2 + Math.random() * 3) + 's';
    sp.appendChild(s);
  }
})();

/* ===== gallery: category filter + lightbox ===== */
(function () {
  var g = document.getElementById('gallery');
  if (!g) return;
  var items = [].slice.call(g.querySelectorAll('.gitem')), visible = items.slice(), cur = 0;
  function layout() {
    visible = items.filter(function (i) { return !i.classList.contains('gone'); });
    items.forEach(function (i) { i.classList.remove('big'); });
    visible.forEach(function (i, n) { if (n % 7 === 0) i.classList.add('big'); });
  }
  layout();
  var bar = document.getElementById('galFilters');
  bar.addEventListener('click', function (e) {
    var b = e.target.closest('.gchip'); if (!b) return;
    [].forEach.call(bar.querySelectorAll('.gchip'), function (c) { c.classList.toggle('on', c === b); });
    var f = b.getAttribute('data-filter');
    items.forEach(function (i) {
      var show = !f || i.getAttribute('data-cat') === f;
      i.classList.toggle('gone', !show);
      if (show) i.classList.add('in');
    });
    layout();
  });
  var lb = document.createElement('div');
  lb.className = 'lb'; lb.setAttribute('role', 'dialog'); lb.setAttribute('aria-modal', 'true');
  lb.innerHTML = '<button type="button" class="x" aria-label="Close">&times;</button><button type="button" class="pv" aria-label="Previous">&lsaquo;</button><img alt=""><p></p><button type="button" class="nx" aria-label="Next">&rsaquo;</button>';
  document.body.appendChild(lb);
  var im = lb.querySelector('img'), cap = lb.querySelector('p');
  function show(n) {
    if (!visible.length) return;
    cur = (n + visible.length) % visible.length;
    var el = visible[cur];
    im.src = el.querySelector('img').src; im.alt = el.querySelector('img').alt;
    cap.textContent = el.querySelector('b').textContent + ' \u00b7 ' + el.querySelector('small').textContent;
  }
  function open(el) { show(visible.indexOf(el)); lb.classList.add('open'); document.body.style.overflow = 'hidden'; lb.querySelector('.x').focus(); }
  function close() { lb.classList.remove('open'); document.body.style.overflow = ''; }
  g.addEventListener('click', function (e) { var f = e.target.closest('.gitem'); if (f) open(f); });
  g.addEventListener('keydown', function (e) { if ((e.key === 'Enter' || e.key === ' ') && e.target.classList.contains('gitem')) { e.preventDefault(); open(e.target); } });
  lb.querySelector('.x').addEventListener('click', close);
  lb.querySelector('.pv').addEventListener('click', function () { show(cur - 1); });
  lb.querySelector('.nx').addEventListener('click', function () { show(cur + 1); });
  lb.addEventListener('click', function (e) { if (e.target === lb) close(); });
  document.addEventListener('keydown', function (e) {
    if (!lb.classList.contains('open')) return;
    if (e.key === 'Escape') close(); else if (e.key === 'ArrowLeft') show(cur - 1); else if (e.key === 'ArrowRight') show(cur + 1);
  });
  var x0 = null;
  lb.addEventListener('touchstart', function (e) { x0 = e.changedTouches[0].clientX; }, { passive: true });
  lb.addEventListener('touchend', function (e) { if (x0 === null) return; var d = e.changedTouches[0].clientX - x0; if (Math.abs(d) > 50) show(cur + (d < 0 ? 1 : -1)); x0 = null; }, { passive: true });
})();

/* splash: show LOVA logo first, then reveal the site (once per visit) */
(function(){var s=document.getElementById('splash');if(!s)return;
var seen=false;try{seen=sessionStorage.getItem('lovaSplash')==='1'}catch(e){}
if(seen){s.remove();return}
var t0=Date.now(),MIN=2000;
function go(){var w=Math.max(0,MIN-(Date.now()-t0));setTimeout(function(){s.classList.add('hide');try{sessionStorage.setItem('lovaSplash','1')}catch(e){}setTimeout(function(){s.remove()},800)},w)}
if(document.readyState==='complete')go();else window.addEventListener('load',go);
})();

/* sign-in gate: log in / sign up (email + Google) before the site opens */
(function(){var g=document.getElementById('gate');if(!g)return;
function store(k,v){try{localStorage.setItem(k,v)}catch(e){}}
function load(k){try{return localStorage.getItem(k)}catch(e){return null}}
function skipped(){try{return sessionStorage.getItem('lovaSkip')==='1'}catch(e){return false}}
var onAuthPage=/login|register/i.test(location.pathname+location.hash);
if(window.LOVA_AUTH||load('lovaUser')||skipped()||onAuthPage){g.remove();return}
g.hidden=false;document.body.classList.add('gate-open');
var $=function(id){return document.getElementById(id)},EP=window.LOVA_AUTH_ENDPOINT||'',mode='login';
var nm=$('gName'),em=$('gEmail'),pw=$('gPass'),er=$('gErr'),go=$('gGo');
function toast(t){var d=document.createElement('div');d.textContent=t;d.style.cssText='position:fixed;left:50%;bottom:40px;transform:translateX(-50%);background:#2f5d3a;color:#fff;padding:12px 18px;border-radius:12px;z-index:1000001;font:14px sans-serif;max-width:90%;text-align:center';document.body.appendChild(d);setTimeout(function(){d.remove()},3200)}
function close(){g.classList.add('hide');document.body.classList.remove('gate-open');setTimeout(function(){g.remove()},600)}
function setMode(m){mode=m;var s=m==='signup';
 [].forEach.call(g.querySelectorAll('.gt-tabs button'),function(b){b.classList.toggle('on',b.getAttribute('data-tab')===m)});
 $('gtTitle').textContent=s?'Create your account':'Welcome back';$('gtSub').textContent=s?'Join LOVA in a few seconds':'Log in to continue';
 nm.hidden=!s;$('gHint').hidden=!s;$('gForgot').style.visibility=s?'hidden':'visible';go.textContent=s?'Create account':'Log in';
 pw.setAttribute('autocomplete',s?'new-password':'current-password');er.textContent=''}
[].forEach.call(g.querySelectorAll('.gt-tabs button'),function(b){b.addEventListener('click',function(){setMode(b.getAttribute('data-tab'))})});
$('gEye').addEventListener('click',function(){var h=pw.type==='password';pw.type=h?'text':'password';this.textContent=h?'Hide':'Show'});
function post(body){return fetch(EP,{method:'POST',headers:{'Content-Type':'application/json','X-Requested-With':'lova'},body:JSON.stringify(body),credentials:'same-origin'})
 .then(function(r){return r.json().catch(function(){return{ok:false,error:'Server error. Please try again.'}})}).catch(function(){return{ok:false,error:'Could not reach the server. Check your connection.'}})}
function finish(u,destination){if(EP){location.assign(destination||'Profile.aspx');return}store('lovaUser',JSON.stringify(u));close();toast('Welcome'+(u.name?', '+u.name.split(' ')[0]:'')+'! (preview mode: saved in this browser only)')}
function submit(){var n=(nm.value||'').trim(),e=(em.value||'').trim(),p=pw.value;
 if(mode==='signup'&&n.length<2){er.textContent='Please enter your name.';nm.focus();return}
 if(!/^[^\s@]+@[^\s@]+\.[^\s@]{2,}$/.test(e)){er.textContent='Please enter a valid email address.';em.focus();return}
 if(mode==='login'&&!p){er.textContent='Please enter your password.';pw.focus();return}
  if(mode==='signup'&&(p.length<12||p.length>128)){er.textContent='Use a password between 12 and 128 characters.';pw.focus();return}
 er.textContent='';
 if(!EP){finish({email:e,name:n,via:'demo'});return}
 go.disabled=true;var old=go.textContent;go.textContent='Please wait...';
 post({action:mode==='signup'?'register':'login',name:n,email:e,password:p,remember:$('gRem').checked}).then(function(r){go.disabled=false;go.textContent=old;if(r&&r.ok)finish({email:e,name:n},r.redirect);else er.textContent=(r&&r.error)||'Something went wrong.'})}
go.addEventListener('click',submit);
[nm,em,pw].forEach(function(x){x.addEventListener('keydown',function(ev){if(ev.key==='Enter')submit()})});
$('gSkip').addEventListener('click',function(e){e.preventDefault();try{sessionStorage.setItem('lovaSkip','1')}catch(x){}close()});
$('gForgot').addEventListener('click',function(){g.remove();document.body.classList.remove('gate-open')});
function jwt(t){try{var p=t.split('.')[1].replace(/-/g,'+').replace(/_/g,'/');return JSON.parse(decodeURIComponent(escape(atob(p))))}catch(e){return null}}
$('gGoogle').addEventListener('click',function(){
 var id=window.LOVA_GOOGLE_CLIENT_ID;
 if(!id){toast('Google sign-in needs a Google Client ID (set GoogleClientId in Web.config).');return}
 function init(){google.accounts.id.initialize({client_id:id,callback:function(r){
   if(EP){post({action:'google',credential:r.credential}).then(function(x){if(x&&x.ok)finish({},x.redirect);else er.textContent=(x&&x.error)||'Google sign-in failed.'})}
   else{var p=jwt(r.credential);if(p)finish({email:p.email,name:p.name,via:'google'})}}});google.accounts.id.prompt()}
 if(window.google&&google.accounts){init();return}
 var s=document.createElement('script');s.src='https://accounts.google.com/gsi/client';s.onload=init;document.head.appendChild(s)});
})();
