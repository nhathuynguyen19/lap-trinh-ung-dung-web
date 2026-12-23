// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
// Live filter for long selectors: type to filter options, empty state shown
document.querySelectorAll('select').forEach(s=>{if(s.options.length<8)return;const i=document.createElement('input');i.type='search';i.className='form-control mb-1';i.placeholder='Tìm nhanh…';i.setAttribute('aria-label','Tìm nhanh trong danh sách');s.before(i);i.addEventListener('input',()=>{const q=i.value.toLowerCase();let n=0;[...s.options].forEach(o=>{const show=!q||o.text.toLowerCase().includes(q);o.hidden=!show;if(show)n++});i.setCustomValidity(n?'':'Không có kết quả phù hợp');i.reportValidity&&n===0&&i.reportValidity()})});
// Success feedback + destructive confirmation
document.querySelectorAll('form[action*="Delete"],form[action*="delete"]').forEach(f=>f.addEventListener('submit',e=>{if(!confirm('Bạn chắc chắn muốn xóa? Hành động này không thể hoàn tác.'))e.preventDefault()}));
