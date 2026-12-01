/** How long the self-check waits after a code, so a slider drag does not pay for a decode at each step. */
const VERIFY_DEBOUNCE_MS = 250;

/**
 * The preview column: the generated image, the lines that describe it and the buttons that export it.
 * `verify(png, expected)` runs the self-check and returns its line.
 */
export function createGeneratedOutput(document, verify) {
  const imageEl = document.getElementById('qr-preview');
  const errorEl = document.getElementById('generate-error');
  const statsEl = document.getElementById('qr-stats');
  const encodedEl = document.getElementById('gs1-encoded');
  const verifyEl = document.getElementById('decode-verify');
  const exportBtns = ['download-btn', 'download-svg-btn', 'copy-image-btn'].map(id => document.getElementById(id));
  let currentPng = null;
  let imageUrl = null;
  let verifyTimer = null;
  let pendingVerify = null;

  function describe(stats, encoded) {
    statsEl.textContent = stats;
    encodedEl.hidden = encoded === null;
    encodedEl.textContent = encoded ?? '';
    // Cleared at once so the line never describes a previous image.
    verifyEl.textContent = '';
  }

  function scheduleVerify(png, expected) {
    pendingVerify = { png, expected };
    if (verifyTimer !== null) return;
    verifyTimer = setTimeout(() => {
      verifyTimer = null;
      const job = pendingVerify;
      pendingVerify = null;
      if (job) verifyEl.textContent = verify(job.png, job.expected);
    }, VERIFY_DEBOUNCE_MS);
  }

  return {
    /** The PNG of the code the content gives, or null while it gives none. */
    get png() {
      return currentPng;
    },

    /** Shows a generated code. `encoded` is the line for GS1 data or null, and `expected` is what the image should decode to. */
    show(png, { stats, encoded, expected }) {
      currentPng = png;
      const url = URL.createObjectURL(new Blob([png], { type: 'image/png' }));
      if (imageUrl) URL.revokeObjectURL(imageUrl);
      imageUrl = url;
      imageEl.src = url;
      imageEl.hidden = false;
      imageEl.classList.remove('is-stale');
      errorEl.hidden = true;
      describe(stats, encoded);
      for (const button of exportBtns) button.disabled = false;
      scheduleVerify(png, expected);
    },

    /** Shows why the content gives no code. The image before it stays, dimmed, so typing a value does not make the column jump. */
    showError(message) {
      currentPng = null;
      // A check still waiting would put its verdict beside the error.
      pendingVerify = null;
      imageEl.classList.add('is-stale');
      describe('', null);
      for (const button of exportBtns) button.disabled = true;
      errorEl.hidden = false;
      errorEl.textContent = message;
    },
  };
}
