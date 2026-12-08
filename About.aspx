<%@ Page Title="About" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="About.aspx.cs" Inherits="AboutPage" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
<section class="ab-hero">
  <div>
    <span class="eyebrow rise">Our story</span>
    <h1><span class="line">Skincare, grown</span> <span class="line">from nature.</span></h1>
    <p class="rise d2">LOVA began with a simple idea: skin looks its best when it is treated gently. We pair botanical ingredients with dermatologist-led science to make routines that are simple, effective and kind.</p>
    <div class="rise d3"><a class="btn" href="Products.aspx">Explore products</a></div>
  </div>
  <div class="arch">
    <img src="Images/hero.jpg" alt="Woman with glowing skin" />
    <div class="badge2 a"><b>Since 2019</b>Made in small batches</div>
    <div class="badge2 b"><b>98%</b>saw visible results</div>
    <div class="sparkles" id="sparkles"></div>
  </div>
</section>

<section class="stats reveal">
  <div><b data-count="25000">0</b><span>Happy customers</span></div>
  <div><b data-count="40">0</b><span>Botanical ingredients</span></div>
  <div><b data-count="12">0</b><span>Weeks of clinical testing</span></div>
  <div><b data-count="100">0</b><span>% recyclable packaging</span></div>
</section>

<section class="block">
  <div class="mission">
    <div class="panel photo reveal"><img src="Images/mission.jpg" alt="LOVA Aloe and Green Tea Calming Face Gel surrounded by cucumber slices and aloe" loading="lazy" /></div>
    <div class="reveal">
      <span class="eyebrow">Our mission</span>
      <h2 class="left">Healthy skin should feel effortless</h2>
      <p class="body">We keep every formula short and purposeful. Each ingredient has a job, and nothing is added just to fill the bottle.</p>
      <ul class="ticks"><li>Formulated with practising dermatologists</li><li>No synthetic fragrance, no harsh sulfates</li><li>Tested on skin, never on animals</li></ul>
    </div>
  </div>
</section>

<section class="block">
  <div class="head reveal"><h2>What we stand for</h2><p>Three promises behind every product we make.</p></div>
  <div class="feats">
    <div class="feat reveal"><i class="ic">&#127807;</i><h3>Botanical first</h3><p>Aloe, green tea, chamomile and rosehip, sourced from growers we know by name.</p></div>
    <div class="feat reveal"><i class="ic">&#129514;</i><h3>Backed by science</h3><p>Every claim is reviewed by dermatologists and checked in clinical testing.</p></div>
    <div class="feat reveal"><i class="ic">&#127757;</i><h3>Kind to the planet</h3><p>Recyclable packaging, refill options and small batches that reduce waste.</p></div>
  </div>
</section>

<section class="block">
  <div class="head reveal"><h2>Our journey</h2></div>
  <div class="tl">
    <div class="tli reveal"><i></i><b>2019</b><h3>The first jar</h3><p>A single calming cream made in a small studio kitchen.</p></div>
    <div class="tli reveal"><i></i><b>2021</b><h3>Clinical testing</h3><p>Our serums go through their first 12-week dermatology trial.</p></div>
    <div class="tli reveal"><i></i><b>2023</b><h3>10,000 customers</h3><p>Word of mouth takes LOVA to skin lovers everywhere.</p></div>
    <div class="tli reveal"><i></i><b>2026</b><h3>Refill range</h3><p>Recyclable packaging and refills across the whole collection.</p></div>
  </div>
</section>

<section class="block">
  <div class="head reveal"><h2>What customers say</h2><p>Real words from people who use LOVA every day.</p></div>
  <div class="rate-sum reveal"><b>4.8</b><span class="stars" aria-hidden="true">&#9733;&#9733;&#9733;&#9733;&#9733;</span><em>average rating from verified customers</em></div>
  <div class="team">
    <div class="member review reveal"><div class="av photo"><img src="Images/reviews/r1.jpg" alt="Photo of Priya Nair" loading="lazy" /></div><h3>Priya Nair</h3><span>Verified customer &middot; Dry skin</span>
      <div class="stars" role="img" aria-label="5 out of 5 stars">&#9733;&#9733;&#9733;&#9733;&#9733;</div>
      <p>The Green Tea Hyaluronic Cream keeps my skin soft all day. It sinks in fast and never feels heavy.</p></div>
    <div class="member review reveal"><div class="av photo"><img src="Images/reviews/r2.jpg" alt="Photo of Aarav Mehta" loading="lazy" /></div><h3>Aarav Mehta</h3><span>Verified customer &middot; Oily skin</span>
      <div class="stars" role="img" aria-label="4 out of 5 stars">&#9733;&#9733;&#9733;&#9733;<i>&#9733;</i></div>
      <p>The Cica foam cleanser cleared my pores without drying me out. My skin looks calmer after two weeks.</p></div>
    <div class="member review reveal"><div class="av photo"><img src="Images/reviews/r3.jpg" alt="Photo of Sneha Iyer" loading="lazy" /></div><h3>Sneha Iyer</h3><span>Verified customer &middot; Sensitive skin</span>
      <div class="stars" role="img" aria-label="5 out of 5 stars">&#9733;&#9733;&#9733;&#9733;&#9733;</div>
      <p>Finally a sunscreen with no white cast. The aloe sun gel is light and I wear it every morning.</p></div>
  </div>
</section>

<section class="cta reveal"><h2>Let's find your routine</h2><p>Tell us about your skin and we will suggest where to start.</p><a class="btn light" href="Contact.aspx">Talk to us</a></section>
</asp:Content>
