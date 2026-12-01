import test from 'node:test';
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import { createGeneratedOutput } from '../../src/FeatherQR.Playground/wwwroot/generated-output.js';

const wwwroot = new URL('../../src/FeatherQR.Playground/wwwroot/', import.meta.url);
const html = readFileSync(new URL('index.html', wwwroot), 'utf8');
const css = readFileSync(new URL('style.css', wwwroot), 'utf8');

const EXPORT_BUTTONS = ['download-btn', 'download-svg-btn', 'copy-image-btn'];
const PNG = Uint8Array.of(0x89, 1);
const NEXT_PNG = Uint8Array.of(0x89, 2);
const CODE = { stats: 'QR version 5', encoded: 'Digital Link URI: https://id.gs1.org/01/00000000000123', expected: { content: 'a' } };

function fixture(t) {
  t.mock.timers.enable({ apis: ['setTimeout'] });
  const elements = new Map();
  const document = {
    getElementById(id) {
      if (!elements.has(id)) {
        const tag = new RegExp(`<[^>]*\\sid="${id}"[^>]*>`).exec(html)?.[0];
        assert.ok(tag, `index.html has no #${id}`);
        const classes = new Set();
        elements.set(id, {
          textContent: '',
          src: '',
          hidden: /\shidden\b/.test(tag),
          disabled: /\sdisabled\b/.test(tag),
          classList: { contains: name => classes.has(name), add: name => classes.add(name), remove: name => classes.delete(name) },
        });
      }
      return elements.get(id);
    },
  };
  const checked = [];
  const output = createGeneratedOutput(document, (png, expected) => {
    checked.push([png, expected]);
    return '✓ Decodes back';
  });
  return { output, checked, el: id => document.getElementById(id), tick: ms => t.mock.timers.tick(ms) };
}

function assertCurrent({ output, el }, png, code) {
  assert.equal(output.png, png);
  assert.equal(el('qr-preview').hidden, false);
  assert.ok(el('qr-preview').src.startsWith('blob:'));
  assert.equal(el('qr-preview').classList.contains('is-stale'), false);
  assert.equal(el('generate-error').hidden, true);
  assert.equal(el('qr-stats').textContent, code.stats);
  assert.equal(el('gs1-encoded').hidden, code.encoded === null);
  assert.equal(el('gs1-encoded').textContent, code.encoded ?? '');
  for (const id of EXPORT_BUTTONS) assert.equal(el(id).disabled, false, id);
}

function assertNoCurrentCode({ output, el }, message) {
  assert.equal(output.png, null);
  assert.equal(el('generate-error').hidden, false);
  assert.equal(el('generate-error').textContent, message);
  assert.equal(el('qr-stats').textContent, '');
  assert.equal(el('gs1-encoded').hidden, true);
  assert.equal(el('gs1-encoded').textContent, '');
  assert.equal(el('decode-verify').textContent, '');
  for (const id of EXPORT_BUTTONS) assert.equal(el(id).disabled, true, id);
}

test('a code shows its image, its lines and its buttons', t => {
  const page = fixture(t);
  page.output.show(PNG, CODE);
  assertCurrent(page, PNG, CODE);
  assert.equal(page.el('decode-verify').textContent, '');
  page.tick(1000);
  assert.deepEqual(page.checked, [[PNG, CODE.expected]]);
  assert.equal(page.el('decode-verify').textContent, '✓ Decodes back');
});

test('an error leaves nothing that describes or exports the code before it', t => {
  const page = fixture(t);
  page.output.show(PNG, CODE);
  page.tick(1000);
  const { src } = page.el('qr-preview');
  page.output.showError('InvalidCheckDigit');
  assertNoCurrentCode(page, 'InvalidCheckDigit');
  // The image stays so the column does not jump at each keystroke of a half-typed value.
  assert.equal(page.el('qr-preview').hidden, false);
  assert.equal(page.el('qr-preview').src, src);
  assert.equal(page.el('qr-preview').classList.contains('is-stale'), true);
});

test('a self-check still waiting when the error comes does not run', t => {
  const page = fixture(t);
  page.output.show(PNG, CODE);
  page.tick(100);
  page.output.showError('InvalidCheckDigit');
  page.tick(1000);
  assert.deepEqual(page.checked, []);
  assertNoCurrentCode(page, 'InvalidCheckDigit');
});

test('a code after an error is current again, and is the only one checked', t => {
  const page = fixture(t);
  page.output.show(PNG, CODE);
  page.output.showError('InvalidCheckDigit');
  const plain = { stats: 'QR version 1', encoded: null, expected: { content: 'b' } };
  page.output.show(NEXT_PNG, plain);
  assertCurrent(page, NEXT_PNG, plain);
  page.tick(1000);
  assert.deepEqual(page.checked, [[NEXT_PNG, plain.expected]]);
});

test('an error before any code shows no image', t => {
  const page = fixture(t);
  page.output.showError('Enter content to encode.');
  assertNoCurrentCode(page, 'Enter content to encode.');
  assert.equal(page.el('qr-preview').hidden, true);
});

test('codes in quick succession take one self-check, of the last', t => {
  const page = fixture(t);
  page.output.show(PNG, CODE);
  page.tick(100);
  const next = { ...CODE, expected: { content: 'b' } };
  page.output.show(NEXT_PNG, next);
  page.tick(1000);
  assert.deepEqual(page.checked, [[NEXT_PNG, next.expected]]);
});

test('a new code clears the self-check line of the code before it', t => {
  const page = fixture(t);
  page.output.show(PNG, CODE);
  page.tick(1000);
  page.output.show(NEXT_PNG, CODE);
  assert.equal(page.el('decode-verify').textContent, '');
});

test('a stale image looks stale', () => {
  assert.ok(/#qr-preview\.is-stale \{\s*opacity: 0\.\d+;/.test(css), 'style.css does not dim #qr-preview.is-stale');
});
