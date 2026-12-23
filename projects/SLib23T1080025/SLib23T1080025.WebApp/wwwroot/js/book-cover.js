(() => {
  const MAX_BYTES = 5 * 1024 * 1024;
  const TYPES = ['image/jpeg', 'image/png', 'image/webp', 'image/gif'];

  document.querySelectorAll('[data-cover-upload]').forEach((root) => {
    const drop = root.querySelector('[data-cover-drop]');
    const input = root.querySelector('[data-cover-file]');
    const preview = root.querySelector('[data-cover-preview]');
    const empty = root.querySelector('[data-cover-empty]');
    const choose = root.querySelector('[data-cover-choose]');
    const remove = root.querySelector('[data-cover-remove]');
    const removeFlag = root.querySelector('[data-cover-remove-flag]');
    const urlInput = root.querySelector('[data-cover-url]');
    const error = root.querySelector('[data-cover-error]');
    let objectUrl = null;

    const showError = (message) => {
      error.textContent = message || '';
      error.hidden = !message;
    };
    const showPreview = (src) => {
      if (src) {
        preview.src = src;
        preview.hidden = false;
        empty.hidden = true;
        remove.hidden = false;
      } else {
        preview.removeAttribute('src');
        preview.hidden = true;
        empty.hidden = false;
        remove.hidden = true;
      }
    };
    const acceptFile = (file) => {
      showError('');
      if (!file) return;
      if (!TYPES.includes(file.type)) {
        showError('Ảnh bìa phải là file JPG, PNG, WebP hoặc GIF.');
        input.value = '';
        return;
      }
      if (file.size > MAX_BYTES) {
        showError('Ảnh bìa tối đa 5 MB. Vui lòng chọn ảnh nhỏ hơn.');
        input.value = '';
        return;
      }
      if (objectUrl) URL.revokeObjectURL(objectUrl);
      objectUrl = URL.createObjectURL(file);
      removeFlag.value = 'false';
      showPreview(objectUrl);
    };

    choose.addEventListener('click', () => input.click());
    drop.addEventListener('click', () => input.click());
    drop.addEventListener('keydown', (event) => {
      if (event.key === 'Enter' || event.key === ' ') {
        event.preventDefault();
        input.click();
      }
    });
    input.addEventListener('change', () => acceptFile(input.files[0]));

    ['dragenter', 'dragover'].forEach((name) =>
      drop.addEventListener(name, (event) => {
        event.preventDefault();
        drop.classList.add('is-dragover');
      }));
    ['dragleave', 'drop'].forEach((name) =>
      drop.addEventListener(name, (event) => {
        event.preventDefault();
        drop.classList.remove('is-dragover');
      }));
    drop.addEventListener('drop', (event) => {
      const file = event.dataTransfer.files && event.dataTransfer.files[0];
      if (!file) return;
      try {
        const transfer = new DataTransfer();
        transfer.items.add(file);
        input.files = transfer.files;
      } catch {
        // Trình duyệt cũ không gán được FileList: vẫn xem trước, người dùng chọn lại bằng nút.
        showError('Trình duyệt không nhận thả file, vui lòng bấm "Chọn / thay ảnh".');
        return;
      }
      acceptFile(file);
    });

    remove.addEventListener('click', () => {
      input.value = '';
      urlInput.value = '';
      removeFlag.value = 'true';
      if (objectUrl) URL.revokeObjectURL(objectUrl);
      objectUrl = null;
      showError('');
      showPreview(null);
    });

    urlInput.addEventListener('input', () => {
      const value = urlInput.value.trim();
      if (input.files.length > 0) return;
      removeFlag.value = value ? 'false' : removeFlag.value;
      showPreview(value || null);
    });
    preview.addEventListener('error', () => {
      if (!objectUrl) showPreview(null);
    });
  });
})();
