/* LOVA guide: an animated virtual presenter ("Lova") with a Talk to us chat. No server code needed. */
(function () {
  'use strict';
  if (document.getElementById('lgWrap')) return;
  var synth = window.speechSynthesis || null;
  var voiceOn = false, talking = 0, introRunning = false, greeted = false;

  /* ---------- the animated person (inline SVG, no ids so it can be reused) ---------- */
  var FACE =
    '<svg viewBox="0 0 200 220" role="img" aria-label="Lova, the LOVA guide" xmlns="http://www.w3.org/2000/svg">' +
    '<path d="M38 112C28 40 78 12 100 12c32 0 78 28 62 104 4 40-8 70-20 86H58C46 186 34 156 38 112z" fill="#3a2a22"/>' +
    '<path d="M28 222c2-44 36-58 72-58s70 14 72 58z" fill="#2f5d3a"/>' +
    '<path d="M84 176c8 14 24 14 32 0l-6-14H90z" fill="#e7b08a"/>' +
    '<rect x="86" y="140" width="28" height="36" rx="10" fill="#e7b08a"/>' +
    '<path d="M86 164c4 12 24 12 28 0" fill="#f1c4a0"/>' +
    '<ellipse cx="100" cy="100" rx="45" ry="52" fill="#f1c4a0"/>' +
    '<ellipse cx="56" cy="106" rx="6" ry="10" fill="#e9b794"/><ellipse cx="144" cy="106" rx="6" ry="10" fill="#e9b794"/>' +
    '<path d="M54 98C52 52 88 36 112 44c28 8 36 36 34 56-10-20-26-32-48-32-20 0-36 12-44 30z" fill="#3a2a22"/>' +
    '<path d="M72 93q10-6 19-1M109 92q9-5 19 1" stroke="#3a2a22" stroke-width="3.2" fill="none" stroke-linecap="round"/>' +
    '<g class="lg-eyes"><ellipse cx="82" cy="106" rx="5.4" ry="6.6" fill="#2a1d17"/><ellipse cx="118" cy="106" rx="5.4" ry="6.6" fill="#2a1d17"/>' +
    '<circle cx="84" cy="103.5" r="1.8" fill="#fff"/><circle cx="120" cy="103.5" r="1.8" fill="#fff"/></g>' +
    '<circle cx="70" cy="124" r="8" fill="#f08f8a" opacity=".35"/><circle cx="130" cy="124" r="8" fill="#f08f8a" opacity=".35"/>' +
    '<path d="M100 108c-2 8-4 12-2 14 2 1 5 1 7 0" stroke="#d99d7b" stroke-width="2.2" fill="none" stroke-linecap="round"/>' +
    '<path class="lg-smile" d="M86 130q14 12 28 0" stroke="#b8453f" stroke-width="3.6" fill="none" stroke-linecap="round"/>' +
    '<ellipse class="lg-mouth" cx="100" cy="133" rx="9" ry="6" fill="#8e2f2c"/>' +
    '<path d="M122 190c8-10 18-10 28-4-4 12-16 16-28 4z" fill="#d6ecb0"/><path d="M124 190c8-3 16-4 24-3" stroke="#7c9d5e" stroke-width="1.6" fill="none"/>' +
    '<g class="lg-arm"><path d="M150 196c22-8 30-40 24-70" stroke="#2f5d3a" stroke-width="20" stroke-linecap="round" fill="none"/>' +
    '<path d="M168 150c4-12 4-22 4-30" stroke="#f1c4a0" stroke-width="15" stroke-linecap="round" fill="none"/>' +
    '<g class="lg-hand"><circle cx="172" cy="112" r="14" fill="#f1c4a0"/><path d="M162 104l-2-12M170 100l0-14M178 101l3-13M184 108l6-9" stroke="#f1c4a0" stroke-width="6" stroke-linecap="round"/></g></g>' +
    '</svg>';

  /* ---------- widget markup ---------- */
  var root = document.createElement('div');
  root.className = 'lg-wrap'; root.id = 'lgWrap';
  root.innerHTML =
    '<div class="lg-bubble" id="lgBubble"><button type="button" class="lg-bx" id="lgBx" aria-label="Dismiss">&times;</button><p id="lgBubbleText"></p></div>' +
    '<section class="lg-panel" id="lgPanel" role="dialog" aria-label="Chat with Lova">' +
    '<header class="lg-head"><span class="lg-av sm">' + FACE + '</span><span class="lg-who"><b>Lova</b><small>LOVA skincare guide</small></span>' +
    '<button type="button" class="lg-ic" id="lgVoice" aria-pressed="false" aria-label="Turn voice on" title="Voice">' +
    '<svg viewBox="0 0 24 24" width="18" height="18" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M11 5 6 9H3v6h3l5 4z"/><path class="lg-wv" d="M15.5 8.5a5 5 0 0 1 0 7M18.5 5.5a9 9 0 0 1 0 13"/></svg></button>' +
    '<button type="button" class="lg-ic" id="lgClose" aria-label="Close chat">&times;</button></header>' +
    '<div class="lg-msgs" id="lgMsgs" aria-live="polite"></div>' +
    '<div class="lg-chips" id="lgChips"></div>' +
    '<form class="lg-form" id="lgForm" autocomplete="off"><input id="lgInput" type="text" maxlength="200" placeholder="Ask about products, skin, prices" aria-label="Type your question"><button type="submit" class="lg-send">Send</button></form>' +
    '</section>' +
    '<div class="lg-dock"><button type="button" class="lg-talk" id="lgTalk">Talk to us</button>' +
    '<button type="button" class="lg-avatar" id="lgAvatar" aria-label="Open chat with Lova"><span class="lg-av">' + FACE + '</span><i class="lg-dot" aria-hidden="true"></i></button></div>';
  document.body.appendChild(root);

  var $ = function (id) { return document.getElementById(id); };
  var panel = $('lgPanel'), msgs = $('lgMsgs'), chips = $('lgChips'), bubble = $('lgBubble'), input = $('lgInput');

  function talk(on) { talking = Math.max(0, talking + (on ? 1 : -1)); root.classList.toggle('talking', talking > 0); }
  function wait(ms) { return new Promise(function (r) { setTimeout(r, ms); }); }

  /* ---------- voice ---------- */
  function pickVoice() {
    if (!synth) return null;
    var v = synth.getVoices() || [], i;
    for (i = 0; i < v.length; i++) if (/en[-_](IN|GB)/i.test(v[i].lang) && /female|zira|heera|neerja|libby|hazel|google uk english female/i.test(v[i].name)) return v[i];
    for (i = 0; i < v.length; i++) if (/^en/i.test(v[i].lang) && /female|zira|samantha|aria|jenny/i.test(v[i].name)) return v[i];
    for (i = 0; i < v.length; i++) if (/^en/i.test(v[i].lang)) return v[i];
    return null;
  }
  function speak(text) {
    return new Promise(function (resolve) {
      if (!voiceOn || !synth) return resolve();
      try {
        var u = new SpeechSynthesisUtterance(text), v = pickVoice();
        if (v) { u.voice = v; u.lang = v.lang; }
        u.rate = 1; u.pitch = 1.1;
        var done = false, fin = function () { if (done) return; done = true; talk(false); resolve(); };
        u.onstart = function () { talk(true); };
        u.onend = fin; u.onerror = fin;
        synth.speak(u);
        setTimeout(function () { if (!done && !synth.speaking) fin(); }, 1500);
      } catch (e) { resolve(); }
    });
  }
  function setVoice(on) {
    voiceOn = !!on && !!synth;
    var b = $('lgVoice'); b.setAttribute('aria-pressed', String(voiceOn));
    b.setAttribute('aria-label', voiceOn ? 'Turn voice off' : 'Turn voice on'); b.classList.toggle('on', voiceOn);
    if (!voiceOn && synth) synth.cancel();
  }
  if (!synth) $('lgVoice').style.display = 'none';

  /* ---------- messages ---------- */
  function scrollDown() { msgs.scrollTop = msgs.scrollHeight; }
  function addUser(t) {
    var d = document.createElement('div'); d.className = 'lg-m me'; d.textContent = t; msgs.appendChild(d); scrollDown();
  }
  function addBot(text, links, extra) {
    var d = document.createElement('div'); d.className = 'lg-m bot'; msgs.appendChild(d);
    var p = document.createElement('span'); d.appendChild(p);
    var typing = new Promise(function (resolve) {
      var i = 0, step = text.length > 140 ? 3 : 2;
      talk(true);
      (function tick() {
        i += step; p.textContent = text.slice(0, i); scrollDown();
        if (i < text.length) setTimeout(tick, 22); else { talk(false); resolve(); }
      })();
    });
    return Promise.all([typing, speak(text)]).then(function () {
      if (links && links.length) {
        var w = document.createElement('div'); w.className = 'lg-links';
        links.forEach(function (l) { var a = document.createElement('a'); a.href = l[1]; a.textContent = l[0]; w.appendChild(a); });
        d.appendChild(w);
      }
      if (extra) extra(d);
      scrollDown();
    });
  }
  var queue = Promise.resolve();
  function say(text, links, extra) { mem.hist.push(['assistant', text]); queue = queue.then(function () { return addBot(text, links, extra); }); return queue; }

  /* ---------- what Lova knows ---------- */
  var L = {
    products: ['Products', 'Products.aspx'], gallery: ['Gallery', 'Gallery.aspx'], contact: ['Message the team', 'Contact.aspx'],
    about: ['About LOVA', 'About.aspx'], reg: ['Create an account', 'Register.aspx'], login: ['Log in', 'Login.aspx']
  };
  var KB = [
    [/\b(hi|hello|hey|namaste|good (morning|evening|afternoon))\b/, 'Hello! I am Lova, your LOVA skincare guide. Ask me about our products, prices or your skin type, or tap Play brand intro.', [L.products]],
    [/intro|brand|story|who are you|about|company|lova\b.*\?|tell me about/, 'LOVA is botanical skincare grown from nature. We pair ingredients like green tea, centella and matcha with dermatologist-led science, and make our formulas in small batches since 2019. Our aim is routines that are simple, effective and kind.', [L.about, L.products]],
    [/ingredient|natural|botanical|plant|vegan|green tea|centella|matcha|aloe/, 'We use 37 botanical ingredients, including green tea, centella, matcha, aloe vera and heartleaf. Every formula is reviewed by our dermatologist for safety and results.', [L.products]],
    [/price|cost|cheap|expensive|budget|rupee|how much|rs\b/, 'Prices are in rupees. Sheet masks start at 349, most serums, creams and cleansers are between 1,349 and 3,549, and full routine sets go up to 10,949.', [L.products]],
    [/sun|spf|uv/, 'For sun care try the Fresh Aloe Sun Gel (1,549), the Sensitive Skin Sun Lotion (1,599) or the Daily Green SPF 50 (1,699). All are light and made for everyday wear.', [L.products]],
    [/dry|dehydrat|tight|flaky/, 'For dry skin I suggest the Green Tea Hyaluronic Cream (2,899) with the Green Tea Hyaluronic Serum (3,549). Together they hold moisture all day.', [L.products]],
    [/oil|pore|shine|greasy/, 'For oily skin try the Cica Pore Deep Cleansing Foam (1,849) and the Green Tea Oil Control Sheet Mask (349). Both help keep pores clear without over-drying.', [L.products]],
    [/sensitiv|redness|irritat|calm|barrier/, 'For sensitive skin the Calming Barrier Serum (2,799) and the Centella Asiatica Serum (2,999) are gentle favourites. Pair them with the Sensitive Skin Sun Lotion.', [L.products]],
    [/acne|pimple|breakout|spot|blemish|scar/, 'For breakouts try the Azelaic Acid Tea Tree Serum (2,449) with the Cica Pore Deep Cleansing Foam. Patch test first, and see a dermatologist for persistent acne.', [L.products]],
    [/eye|dark circle|puff/, 'For tired eyes there is the Caffeine Eye Serum (2,699) to de-puff and brighten, and the Vegan Collagen Eye Serum with a cooling roller tip.', [L.products]],
    [/lip/, 'The Aloe Vera Lip Care (699) keeps lips soft and comfortable.', [L.products]],
    [/mask/, 'We have sheet masks from 349, plus the Holy Basil Bubble Deep Mask and the Sea Kelp Deep Sheet Mask for a spa moment at home.', [L.products]],
    [/cleanser|face wash|foam|wash/, 'Our cleansers include the Cica Pore Deep Cleansing Foam, the Centella Milk Cleanser and the PDRN Bubble Cleanser. All are gentle on the skin barrier.', [L.products]],
    [/product|shop|buy|order|serum|cream|toner|moistur|routine|recommend|suggest/, 'We have 40 products across cleansers, serums, moisturizers, masks, eye care, lip care, toners and sun care. Online checkout is coming soon. For now tap Enquire on any product or message our team.', [L.products, L.contact]],
    [/photo|image|picture|gallery|look/, 'You can browse all our product photos in the Gallery and filter them by category.', [L.gallery]],
    [/contact|talk|human|person|team|email|support|help|message|call|reach|enquir/, 'I would love to connect you with the team. Send a message from the Contact page and we reply within two working days.', [L.contact]],
    [/login|log in|sign in|account|register|sign up|profile|member/, 'You can create a free account to get your own profile page. If you already have one, just log in.', [L.reg, L.login]],
    [/deliver|ship|return|refund|payment|pay|cart|checkout/, 'Online checkout and delivery are not live yet. Please use the Contact page and the team will help with your order.', [L.contact]],
    [/thank|thanks|bye|great|cool|nice/, 'You are welcome! I am here whenever you need me.', []]
  ];
  /* ---------- smart engine: knows the real catalog ---------- */
  var P = window.LOVA_PRODUCTS || [];
  var EP = window.LOVA_AI_ENDPOINT || '', aiDown = false;
  var mem = { skin: null, hist: [] };
  var inr = function (n) { return '\u20B9' + String(n).replace(/\B(?=(\d{3})+(?!\d))/g, ','); };
  var CONRX = { acne: /acne|pimple|breakout|blemish|zit|scar/, sensitive: /sensitiv|redness|irritat|rosacea|calm|barrier/, dry: /\bdry|dehydrat|tight skin|flak|hydrat/, oily: /oily|greas|shine|large pores|sebum/, combination: /combination|combo skin/, bright: /bright|glow|radian|dull|pigment|dark spot|\btan\b/, aging: /aging|ageing|wrinkle|fine line|firm|collagen|anti.?age/ };
  var CONKW = {
    acne: ['acne', 'azelaic', 'tea tree', 'blemish', 'pore', 'cica'], sensitive: ['calm', 'centella', 'sensitive', 'soothing', 'barrier', 'cica', 'gentle'],
    dry: ['hydrat', 'moistur', 'hyaluron', 'barrier', 'dry'], oily: ['oil', 'pore', 'tea tree', 'mattif', 'foam'], combination: ['pore', 'hydrat', 'balanc', 'toner'],
    bright: ['bright', 'glow', 'radian', 'matcha', 'vitamin'], aging: ['collagen', 'firm', 'peptide', 'wrinkle']
  };
  var CONLBL = { acne: 'acne-prone skin', sensitive: 'sensitive skin', dry: 'dry skin', oily: 'oily skin', combination: 'combination skin', bright: 'glowing skin', aging: 'youthful-looking skin' };
  var CATRX = [[/cleanser|face ?wash|\bfoam\b|\bwash\b/, 'Cleansers'], [/\bsun|spf|sunscreen|\buv\b/, 'Sun care'], [/serum|ampoule|essence/, 'Serums'], [/\bmasks?\b/, 'Masks'], [/toner/, 'Toners'], [/\beyes?\b|dark circle/, 'Eye care'], [/\blips?\b/, 'Lip care'], [/\bsets?\b|\bkits?\b/, 'Sets'], [/moisturi[sz]er|\bcream\b|\bgel\b|lotion/, 'Moisturizers']];
  var GENERIC = /^(skin|serum|serums|cream|mask|masks|cleanser|cleansers|face|care|sheet|with|from|that|this|what|tell|about|price|cost|much|does|good|best|which|show|need|have|want|your|lova|product|products|toner|moisturizer|lotion|foam|please|looking|something|recommend|suggest)$/;
  var SK = [['Dry', 'routine for dry skin'], ['Oily', 'routine for oily skin'], ['Sensitive', 'routine for sensitive skin'], ['Acne-prone', 'routine for acne-prone skin'], ['Combination', 'routine for combination skin']];
  var AIF = [['Build my routine', 'routine'], ['Best sellers', 'best sellers'], ['Talk to the team', 'contact']];

  function budget(q) {
    var m = q.match(/(?:under|below|less than|within|upto|up to|max(?:imum)?|budget(?: of| is)?|around|cheaper than)\s*(?:rs\.?|inr|\u20B9)?\s*(\d[\d,]*)/) || q.match(/(\d[\d,]*)\s*(?:rs\b|rupees|inr|\u20B9)/) || q.match(/\u20B9\s*(\d[\d,]*)/);
    if (!m) return null; var n = parseInt(m[1].replace(/,/g, ''), 10); return n >= 100 ? n : null;
  }
  function score(p, kws) { var t = (p.n + ' ' + p.d + ' ' + p.c).toLowerCase(), s = 0; for (var i = 0; i < kws.length; i++) if (t.indexOf(kws[i]) > -1) s++; return s; }
  function pick(o, n) {
    var kws = o.con ? CONKW[o.con] : null;
    var list = P.filter(function (p) {
      if (o.cat && p.c !== o.cat) return false;
      if (!o.cat && p.c === 'Sets') return false;
      return !o.budget || p.p <= o.budget;
    });
    list.forEach(function (p) { p._s = kws ? score(p, kws) : 0; });
    if (kws && list.some(function (p) { return p._s > 0; })) list = list.filter(function (p) { return p._s > 0; });
    list.sort(function (a, b) { return (b._s - a._s) || (b.f - a.f) || (a.p - b.p); });
    return list.slice(0, n || 3);
  }
  function cardsEx(list, tags) {
    return function (d) {
      var w = document.createElement('div'); w.className = 'lg-cards';
      list.forEach(function (p, i) {
        var a = document.createElement('a'); a.className = 'lg-card'; a.href = 'Contact.aspx';
        var im = document.createElement('img'); im.alt = ''; im.src = (window.LOVA_IMG && window.LOVA_IMG[p.i]) || p.i; a.appendChild(im);
        var t = document.createElement('div');
        if (tags && tags[i]) { var g = document.createElement('span'); g.className = 'lg-tag'; g.textContent = tags[i]; t.appendChild(g); }
        var b = document.createElement('b'); b.textContent = p.n; t.appendChild(b);
        var s = document.createElement('small'); var pr = document.createElement('span'); pr.className = 'pr'; pr.textContent = inr(p.p); s.appendChild(pr); s.appendChild(document.createTextNode(' \u00B7 Enquire')); t.appendChild(s);
        a.appendChild(t); w.appendChild(a);
      });
      d.appendChild(w);
    };
  }
  function qr(items) {
    return function (d) {
      var w = document.createElement('div'); w.className = 'lg-qr';
      items.forEach(function (it) {
        var b = document.createElement('button'); b.type = 'button'; b.className = 'lg-chip'; b.textContent = it[0];
        b.addEventListener('click', function () { [].forEach.call(msgs.querySelectorAll('.lg-qr'), function (x) { x.remove(); }); send(it[1], it[0]); });
        w.appendChild(b);
      });
      d.appendChild(w);
    };
  }
  function both(a, b) { return function (d) { a(d); b(d); }; }
  function send(q, label) { if (introRunning) return; addUser(label || q); reply(q); }

  function routine(b) {
    if (!mem.skin) return say('Happy to build a routine for you! What is your skin type?', [], qr(SK));
    var STEPS = [['1. Cleanse', 'Cleansers'], ['2. Treat', 'Serums'], ['3. Moisturize', 'Moisturizers'], ['4. Protect (morning)', 'Sun care']], list = [], tags = [];
    var cap = b ? Math.round(b / 4 * 1.25) : null;
    STEPS.forEach(function (s) {
      var r = pick({ cat: s[1], con: mem.skin, budget: cap }, 1)[0];
      if (!r && cap) r = pick({ cat: s[1], con: mem.skin }, 20).sort(function (x, y) { return x.p - y.p; })[0];
      if (r) { list.push(r); tags.push(s[0]); }
    });
    var total = list.reduce(function (a, p) { return a + p.p; }, 0);
    return say('Here is a simple routine for ' + CONLBL[mem.skin] + ', about ' + inr(total) + ' in total' + (b && total > b ? ' (a little over your budget, this is the closest I can get)' : '') + '. Use steps 1 to 3 morning and night, and sunscreen every morning.', [], both(cardsEx(list, tags), qr([['Make it cheaper', 'routine under ' + (Math.round(total * 0.6 / 100) * 100)], ['Different skin type', 'change skin type'], ['Talk to the team', 'contact']])));
  }
  function recommend(o) {
    var list = pick(o, o.cat && !o.con ? 4 : 3), head;
    if (!list.length) { list = pick({ cat: o.cat }, 3); head = 'Nothing fits that exact budget, but these are the closest:'; }
    else head = 'Here are my top ' + (o.cat ? o.cat.toLowerCase() : 'picks') + (o.con ? ' for ' + CONLBL[o.con] : '') + (o.budget ? ' under ' + inr(o.budget) : '') + ':';
    return say(head, [], both(cardsEx(list), qr([['Build my routine', 'routine'], o.budget ? ['Show best sellers', 'best sellers'] : ['Under ' + inr(2000), 'show under 2000'], ['Talk to the team', 'contact']])));
  }
  function byName(ql) {
    var words = ql.split(/[^a-z0-9]+/);
    var toks = words.filter(function (w) { return w.length > 3 && !GENERIC.test(w); });
    if (!toks.length) return [];
    var gen = words.filter(function (w) { return GENERIC.test(w); });
    var hits = P.filter(function (p) { var n = p.n.toLowerCase(); return toks.every(function (w) { return n.indexOf(w) > -1; }); });
    hits.forEach(function (p) { var n = p.n.toLowerCase(); p._s = gen.filter(function (w) { return n.indexOf(w) > -1; }).length; });
    hits.sort(function (a, b) { return b._s - a._s; });
    return hits.slice(0, 3);
  }
  function aiReply(q) {
    var d = document.createElement('div'); d.className = 'lg-m bot lg-think'; d.innerHTML = '<i></i><i></i><i></i>'; msgs.appendChild(d); scrollDown();
    return fetch(EP, { method: 'POST', headers: { 'Content-Type': 'application/json' }, body: JSON.stringify({ message: q, history: mem.hist.slice(-9, -1).map(function (h) { return { role: h[0], text: h[1] }; }) }) })
      .then(function (r) { return r.ok ? r.json() : null; }).catch(function () { return null; })
      .then(function (j) { d.remove(); if (j && j.reply) return say(j.reply, [], qr(AIF)); aiDown = true; return legacy(q); });
  }
  function legacy(q) {
    q = q.toLowerCase();
    for (var i = 0; i < KB.length; i++) if (KB[i][0].test(q)) return say(KB[i][1], KB[i][2]);
    return say('I am not sure about that one, but I can help you find products, build a routine or connect you with the team.', [L.products, L.contact], qr(AIF));
  }
  function reply(q) {
    mem.hist.push(['user', q]);
    var ql = q.toLowerCase();
    if (/change skin|different skin|another skin/.test(ql)) { mem.skin = null; return routine(null); }
    var o = { budget: budget(ql) }, k, i;
    for (k in CONRX) if (CONRX[k].test(ql)) { o.con = k; break; }
    if (o.con && /^(dry|oily|sensitive|acne|combination)$/.test(o.con)) mem.skin = o.con;
    for (i = 0; i < CATRX.length; i++) if (CATRX[i][0].test(ql)) { o.cat = CATRX[i][1]; break; }
    if (/routine|regimen|skin ?care plan|step by step/.test(ql)) return routine(o.budget);
    var named = byName(ql);
    if (named.length) return say(named.length === 1 ? named[0].n + ' (' + inr(named[0].p) + '): ' + named[0].d : 'I found these for you:', [], both(cardsEx(named), qr([['Build my routine', 'routine'], ['Talk to the team', 'contact']])));
    if (o.con || o.cat || o.budget) return recommend(o);
    if (/best ?sell|popular|favou?rite|top pick|featured|most loved/.test(ql)) return say('Here are our customer favourites:', [], both(cardsEx(P.filter(function (p) { return p.f; }).slice(0, 4)), qr([['Build my routine', 'routine'], ['Under ' + inr(2000), 'show under 2000']])));
    if (EP && !aiDown && !/^(hi|hello|hey|thanks?|thank you|bye)\b/.test(ql)) return aiReply(q);
    return legacy(q);
  }

  var CHIPS = [['Play brand intro', 'intro'], ['Build my routine', 'routine'], ['Best sellers', 'best sellers'], ['Under \u20B92,000', 'show under 2000'], ['Sun care', 'sun care'], ['Talk to the team', 'contact']];
  CHIPS.forEach(function (c) {
    var b = document.createElement('button'); b.type = 'button'; b.className = 'lg-chip'; b.textContent = c[0];
    b.addEventListener('click', function () { choose(c); });
    chips.appendChild(b);
  });
  function choose(c) {
    if (introRunning) return;
    if (c[1] === 'intro') return playIntro();
    addUser(c[0]);
    if (c[1] === 'skin') return say('Tell me your skin type: dry, oily, sensitive, or acne-prone, and I will suggest a routine. You can type it below.', []);
    reply(c[1]);
  }

  /* ---------- brand intro ---------- */
  function playIntro() {
    if (introRunning) return; introRunning = true;
    if (synth && !voiceOn) setVoice(true);       // started by a click, so the browser allows speech
    openPanel();
    addUser('Play brand intro');
    say('Hi, I am Lova! Welcome to LOVA, skincare grown from nature.');
    say('Every formula pairs botanical ingredients like green tea, centella and matcha with dermatologist-led science.');
    say('We make simple, effective and kind routines, in small batches, since 2019.');
    say('Explore 40 products from gentle cleansers to light sun care. Tap Talk to us any time you have a question.', [L.products, L.contact]).then(function () { introRunning = false; });
  }

  /* ---------- open / close ---------- */
  function showBubble(t) {
    $('lgBubbleText').textContent = t; bubble.classList.add('show');
    clearTimeout(showBubble.t); showBubble.t = setTimeout(hideBubble, 9000);
  }
  function hideBubble() { bubble.classList.remove('show'); }
  function openPanel() {
    hideBubble(); panel.classList.add('open'); root.classList.add('is-open');
    if (!greeted) {
      greeted = true;
      say('Hello, I am Lova. How can I help you today? Pick a topic below or type your question.');
    }
    setTimeout(function () { input.focus(); }, 60);
  }
  function closePanel() { panel.classList.remove('open'); root.classList.remove('is-open'); if (synth) synth.cancel(); $('lgAvatar').focus(); }

  $('lgAvatar').addEventListener('click', function () { panel.classList.contains('open') ? closePanel() : openPanel(); });
  $('lgTalk').addEventListener('click', openPanel);
  $('lgClose').addEventListener('click', closePanel);
  $('lgBx').addEventListener('click', hideBubble);
  bubble.addEventListener('click', function (e) { if (e.target.id !== 'lgBx') openPanel(); });
  $('lgVoice').addEventListener('click', function () { setVoice(!voiceOn); });
  document.addEventListener('keydown', function (e) { if (e.key === 'Escape' && panel.classList.contains('open')) closePanel(); });
  $('lgForm').addEventListener('submit', function (e) {
    e.preventDefault();
    var t = input.value.trim(); if (!t) return;
    input.value = ''; addUser(t); reply(t);
  });
  if (synth && synth.onvoiceschanged !== undefined) synth.onvoiceschanged = function () {};
  window.addEventListener('beforeunload', function () { if (synth) synth.cancel(); });

  /* friendly first hello after a moment, once per visit */
  var seen = false;
  try { seen = sessionStorage.getItem('lovaGuide') === '1'; sessionStorage.setItem('lovaGuide', '1'); } catch (e) {}
  if (!seen) setTimeout(function () { if (!panel.classList.contains('open')) showBubble('Hi, I am Lova! Tap me to meet LOVA, or say hello.'); }, 2500);
})();
