// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
// Live filter for long selectors: type to filter options, empty state shown
document.querySelectorAll('select').forEach(s=>{if(s.options.length<8)return;const i=document.createElement('input');i.type='search';i.className='au-control mb-1';i.placeholder='Tìm nhanh…';i.setAttribute('aria-label','Tìm nhanh trong danh sách');s.before(i);i.addEventListener('input',()=>{const q=i.value.toLowerCase();let n=0;[...s.options].forEach(o=>{const show=!q||o.text.toLowerCase().includes(q);o.hidden=!show;if(show)n++});i.setCustomValidity(n?'':'Không có kết quả phù hợp');i.reportValidity&&n===0&&i.reportValidity()})});
// Success feedback + destructive confirmation
document.querySelectorAll('form[action*="Delete"],form[action*="delete"]').forEach(f=>f.addEventListener('submit',e=>{if(!confirm('Bạn chắc chắn muốn xóa? Hành động này không thể hoàn tác.'))e.preventDefault()}));

// One active sidebar item for the current module; parent groups stay open.
(()=>{const path=location.pathname.replace(/\/+$/,'').toLowerCase()||'/home';document.querySelectorAll('.sidebar-menu a.nav-link[href]').forEach(a=>{const raw=a.getAttribute('href');if(!raw||raw==='#'){a.classList.remove('active');a.removeAttribute('aria-current');return}const href=new URL(a.href,location.origin).pathname.replace(/\/+$/,'').toLowerCase();const match=href!=='#'&&(path===href||path.startsWith(href+'/')||(href==='/home'&&path==='/'));a.classList.toggle('active',match);if(match)a.setAttribute('aria-current','page');else a.removeAttribute('aria-current')})})();

// Deterministic sidebar toggle for desktop/mobile.
document.querySelectorAll('[data-slib-toggle="sidebar"]').forEach(btn=>btn.addEventListener('click',e=>{e.preventDefault();const open=document.body.classList.toggle('sidebar-open');document.body.classList.toggle('sidebar-collapse',!open);btn.setAttribute('aria-expanded',open)}));

// live-book-search: filter table rows on typing
document.querySelectorAll('input[type="search"],input[name="search"],input[name="Search"]').forEach(inp=>inp.addEventListener('input',()=>{const q=inp.value.toLowerCase();document.querySelectorAll('tbody tr').forEach(r=>r.style.display=r.textContent.toLowerCase().includes(q)?'':'none')}));

// child-active sidebar
document.querySelectorAll('.sidebar-menu .nav-link').forEach(a=>{const h=a.getAttribute('href')||'';if(h.startsWith('/')&&location.pathname.toLowerCase().startsWith(h.toLowerCase())&&h.length>1){a.classList.add('active');a.closest('.nav-item')?.parentElement?.closest('.nav-item')?.classList.add('menu-open')}});
