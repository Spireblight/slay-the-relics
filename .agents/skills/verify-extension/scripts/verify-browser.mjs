#!/usr/bin/env node
import fs from "node:fs";
import path from "node:path";
import { createRequire } from "node:module";
import { fileURLToPath, pathToFileURL } from "node:url";

const __filename = fileURLToPath(import.meta.url);
const __dirname = path.dirname(__filename);
const repoRoot = path.resolve(__dirname, "../../../..");

const require = createRequire(
  path.join(repoRoot, "slay-the-relics-extension", "package.json"),
);
const { chromium } = require("playwright-core");

function usage() {
  return [
    "Usage: verify-browser.mjs --url <url> --out-dir <dir> [options]",
    "",
    "Options:",
    "  --url <url>               Overlay URL to open (required)",
    "  --out-dir <dir>           Output directory for screenshots and report.json (required)",
    "  --backend-url <url>       Backend URL for live SSE patch POSTs",
    "  --channel <id>            Twitch channel ID",
    "  --fixture <path>          Initial game-state JSON fixture used for assertions",
    "  --patch <path>            Incremental patch JSON fixture to POST",
    "  --viewport <WxH>          Browser viewport (default: 1920x1080)",
    "  --chromium <path>         Path to Chromium executable",
    "  --actions <file.mjs>      Custom Playwright verification module",
    "  --skip-default-checks     Run only --actions without built-in smoke checks",
    "  --no-fail                 Exit 0 even if verification finds errors",
    "  -h, --help                Show this help",
  ].join("\n");
}

function parseArgs(argv) {
  const opts = {
    url: "",
    backendUrl: "",
    channel: "",
    outDir: "",
    fixture: "",
    patch: "",
    viewport: "1920x1080",
    chromiumBin: process.env.CHROMIUM_BIN || "",
    actions: "",
    noFail: false,
    skipDefaultChecks: false,
  };

  function nextValue(flag, i) {
    if (i + 1 >= argv.length) {
      throw new Error(`Option '${flag}' requires a value`);
    }
    return argv[i + 1];
  }

  for (let i = 0; i < argv.length; i++) {
    const arg = argv[i];
    switch (arg) {
      case "-h":
      case "--help":
        console.log(usage());
        process.exit(0);
      case "--url":
        opts.url = nextValue(arg, i++);
        break;
      case "--backend-url":
        opts.backendUrl = nextValue(arg, i++);
        break;
      case "--channel":
        opts.channel = nextValue(arg, i++);
        break;
      case "--out-dir":
        opts.outDir = nextValue(arg, i++);
        break;
      case "--fixture":
        opts.fixture = nextValue(arg, i++);
        break;
      case "--patch":
        opts.patch = nextValue(arg, i++);
        break;
      case "--viewport":
        opts.viewport = nextValue(arg, i++);
        break;
      case "--chromium":
        opts.chromiumBin = nextValue(arg, i++);
        break;
      case "--actions":
        opts.actions = nextValue(arg, i++);
        break;
      case "--no-fail":
        opts.noFail = true;
        break;
      case "--skip-default-checks":
        opts.skipDefaultChecks = true;
        break;
      default:
        throw new Error(`Unknown argument: ${arg}`);
    }
  }

  if (!opts.url) throw new Error("--url is required");
  if (!opts.outDir) throw new Error("--out-dir is required");
  return opts;
}

function findChromium(explicit) {
  const candidates = [
    explicit,
    "/bin/chromium",
    "/usr/bin/chromium",
    "/usr/bin/chromium-browser",
    "/usr/bin/google-chrome",
    "/usr/bin/google-chrome-stable",
  ].filter(Boolean);

  for (const candidate of candidates) {
    if (fs.existsSync(candidate)) {
      return candidate;
    }
  }
  throw new Error(
    `Could not find Chromium binary. Checked: ${candidates.join(", ")}. Set CHROMIUM_BIN or pass --chromium.`,
  );
}

function parseViewport(str) {
  const match = /^(\d+)x(\d+)$/i.exec(str);
  if (!match) {
    throw new Error(`Invalid --viewport "${str}", expected WxH (e.g. 1920x1080)`);
  }
  return { width: Number(match[1]), height: Number(match[2]) };
}

async function postStateFile(backendUrl, channel, filePath) {
  const raw = JSON.parse(fs.readFileSync(filePath, "utf-8"));
  raw.channel = channel;
  const resp = await fetch(`${backendUrl.replace(/\/$/, "")}/api/v2/game-state`, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(raw),
  });
  if (!resp.ok) {
    const text = await resp.text();
    throw new Error(`POST /api/v2/game-state failed (${resp.status}): ${text}`);
  }
  return raw;
}

async function collectBrokenImages(page, stepName) {
  return await page.evaluate((step) => {
    const broken = [];
    for (const img of document.querySelectorAll("img")) {
      const style = window.getComputedStyle(img);
      if (style.display === "none" || style.visibility === "hidden") continue;
      if (!img.complete || img.naturalWidth === 0) {
        broken.push({
          step,
          src: img.currentSrc || img.getAttribute("src") || "",
          alt: img.alt || "",
        });
      }
    }
    return broken;
  }, stepName);
}

async function waitForImagesLoaded(page, timeoutMs = 5000) {
  await page
    .waitForFunction(
      () =>
        Array.from(document.querySelectorAll("img")).every(
          (img) => img.complete,
        ),
      { timeout: timeoutMs },
    )
    .catch(() => {});
}

async function verifyTooltip(ctx, { locator, checkName, screenshotName }) {
  await locator.hover();
  await ctx.page.locator("#root-tooltip").waitFor({ state: "visible", timeout: 3000 }).catch(() => {});
  await ctx.page.waitForTimeout(150);
  const tipText = (await ctx.page.locator("#root-tooltip").textContent())?.trim() || "";
  ctx.addCheck(checkName, tipText.length > 0, tipText.slice(0, 120));
  await ctx.screenshot(screenshotName);
}

async function dismissTooltip(page) {
  const vp = page.viewportSize() || { width: 1920, height: 1080 };
  await page.mouse.move(Math.floor(vp.width / 2), Math.floor(vp.height / 2));
  await page.locator("#root-tooltip").waitFor({ state: "hidden", timeout: 3000 }).catch(() => {});
  await page.waitForTimeout(100);
}

function loadJsonIfExists(filePath) {
  if (!filePath || !fs.existsSync(filePath)) return null;
  return JSON.parse(fs.readFileSync(filePath, "utf-8"));
}

function getStatsTip(payload, relicName) {
  const tips = payload?.relicTipMap?.[relicName];
  if (!Array.isArray(tips)) return null;
  return tips.find((tip) => tip?.header === "Stats") || null;
}

function hasBbcodeColorTags(description) {
  return /\[(gold|blue|red|green|purple)\].*?\[\/\1\]/.test(description || "");
}

function countExpectedBreaks(description) {
  if (!description) return 0;
  if (hasBbcodeColorTags(description)) {
    return (description.match(/\n/g) || []).length;
  }
  return description.split(" ").filter((token) => token === "NL").length;
}

function stripBbcodeAndNormalize(description) {
  return (description || "")
    .replace(/\[\/?(?:gold|blue|red|green|purple)\]/g, "")
    .replace(/\bNL\b/g, " ")
    .replace(/\s+/g, " ")
    .trim();
}

async function inspectStatsPowertip(page) {
  return await page.evaluate(() => {
    const powertips = Array.from(document.querySelectorAll("#root-tooltip .powertip"));
    const statsCard = powertips.find(
      (el) => el.querySelector(".powertip-header")?.textContent?.trim() === "Stats",
    );
    if (!statsCard) {
      return {
        found: false,
        normalizedText: "",
        brCount: 0,
        colorSpanCount: 0,
        hasRawBbcode: false,
        hasRawNl: false,
      };
    }
    const headerEl = statsCard.querySelector(".powertip-header");
    const clone = statsCard.cloneNode(true);
    clone.querySelector(".powertip-header")?.remove();
    clone.querySelectorAll("br").forEach((br) => br.replaceWith(" "));
    const bodyText = (clone.textContent || "").replace(/\s+/g, " ").trim();
    return {
      found: true,
      header: headerEl?.textContent?.trim() || "",
      normalizedText: bodyText,
      brCount: statsCard.querySelectorAll("br").length,
      colorSpanCount: statsCard.querySelectorAll(
        ".sts2-blue, .sts2-gold, .sts2-green, .sts2-red, .sts2-purple",
      ).length,
      hasRawBbcode: /\[\/?(?:gold|blue|red|green|purple)\]/.test(bodyText),
      hasRawNl: /\bNL\b/.test(bodyText),
    };
  });
}

function validateStatsPowertip(relicName, statsTip, info) {
  const expectedBreaks = countExpectedBreaks(statsTip.description);
  const expectsColor = hasBbcodeColorTags(statsTip.description);
  const expectedText = stripBbcodeAndNormalize(statsTip.description);

  const passed =
    info.found &&
    info.brCount >= expectedBreaks &&
    (!expectsColor || info.colorSpanCount > 0) &&
    !info.hasRawBbcode &&
    !info.hasRawNl &&
    info.normalizedText.includes(expectedText);

  const details = `${relicName}: found=${info.found}, br=${info.brCount}/${expectedBreaks}, colorSpans=${info.colorSpanCount}, text="${info.normalizedText}"`;
  return { passed, details };
}

async function verifyInitialOverlay(ctx) {
  const initialRelicCount = await ctx.page.locator("#relic-bar .hitbox").count();
  ctx.addCheck(
    "initial-snapshot-loaded",
    initialRelicCount > 0,
    `Rendered ${initialRelicCount} relic hitboxes`,
  );
  ctx.addCheck(
    "sse-connected",
    ctx.report.sse.connected,
    `SSE HTTP status: ${ctx.report.sse.status}`,
  );
  await ctx.screenshot("01-overlay.png");
  ctx.report.brokenImages.push(...(await collectBrokenImages(ctx.page, "overlay")));
}

async function verifyRelicAndHitboxTooltips(ctx) {
  const relicLocators = ctx.page.locator("#relic-bar .hitbox");
  const relicCount = await relicLocators.count();
  const initialRelics = Array.isArray(ctx.initialFixture?.relics)
    ? ctx.initialFixture.relics
    : [];

  if (relicCount > 0) {
    await verifyTooltip(ctx, {
      locator: relicLocators.first(),
      checkName: "relic-tooltip",
      screenshotName: "02-relic-tooltip.png",
    });

    const firstStatsTip =
      initialRelics.length > 0 ? getStatsTip(ctx.initialFixture, initialRelics[0]) : null;
    if (firstStatsTip) {
      const info = await inspectStatsPowertip(ctx.page);
      const { passed, details } = validateStatsPowertip(initialRelics[0], firstStatsTip, info);
      ctx.addCheck("relic-stats-tooltip", passed, details);
    }

    const multiLineIdx = initialRelics.findIndex((name) => {
      const tip = getStatsTip(ctx.initialFixture, name);
      return tip && countExpectedBreaks(tip.description) > 0;
    });
    if (multiLineIdx >= 0 && multiLineIdx < relicCount) {
      await dismissTooltip(ctx.page);
      await verifyTooltip(ctx, {
        locator: relicLocators.nth(multiLineIdx),
        checkName: "relic-stats-multiline-tooltip",
        screenshotName: "02b-relic-stats-tooltip.png",
      });
      const multiStatsTip = getStatsTip(ctx.initialFixture, initialRelics[multiLineIdx]);
      const info = await inspectStatsPowertip(ctx.page);
      const { passed, details } = validateStatsPowertip(
        initialRelics[multiLineIdx],
        multiStatsTip,
        info,
      );
      const lastCheck = ctx.report.checks[ctx.report.checks.length - 1];
      lastCheck.passed = lastCheck.passed && passed;
      lastCheck.details = details;
      if (!lastCheck.passed) {
        ctx.report.ok = false;
      }
    }
  }

  const nonRelicHitboxes = ctx.page.locator(".App > div:not(#relic-bar) .hitbox");
  const nonRelicCount = await nonRelicHitboxes.count();
  if (nonRelicCount > 0) {
    await dismissTooltip(ctx.page);
    const potionHitbox = nonRelicHitboxes.first();
    await verifyTooltip(ctx, {
      locator: potionHitbox,
      checkName: "potion-tooltip",
      screenshotName: "03-potion-tooltip.png",
    });
  }

  if (nonRelicCount > 1) {
    await dismissTooltip(ctx.page);
    const combatOrStaticHitbox = nonRelicHitboxes.last();
    await verifyTooltip(ctx, {
      locator: combatOrStaticHitbox,
      checkName: "combat-or-static-tooltip",
      screenshotName: "04-hitbox-tooltip.png",
    });
  }

  await dismissTooltip(ctx.page);
}

async function verifyMapModal(ctx) {
  const mapBtn = ctx.page.locator("#map_button");
  if ((await mapBtn.count()) === 0) return;

  await mapBtn.click();
  await ctx.page.locator("#spire-map canvas").waitFor({ state: "visible", timeout: 5000 });
  await ctx.page.waitForTimeout(500);
  const mapPixels = await ctx.page.evaluate(() => {
    const canvas = document.querySelector("#spire-map canvas");
    if (!canvas) return { width: 0, height: 0, nonZeroAlpha: 0 };
    const ctx2d = canvas.getContext("2d");
    if (!ctx2d) return { width: canvas.width, height: canvas.height, nonZeroAlpha: 0 };
    const data = ctx2d.getImageData(0, 0, canvas.width, canvas.height).data;
    let nonZeroAlpha = 0;
    for (let i = 3; i < data.length; i += 4) {
      if (data[i] > 0) nonZeroAlpha++;
    }
    return { width: canvas.width, height: canvas.height, nonZeroAlpha };
  });
  ctx.addCheck(
    "map-canvas-rendered",
    mapPixels.width > 0 && mapPixels.height > 0 && mapPixels.nonZeroAlpha > 0,
    `${mapPixels.width}x${mapPixels.height}, ${mapPixels.nonZeroAlpha} painted pixels`,
  );
  await ctx.screenshot("05-map.png");
  await ctx.page.keyboard.press("Escape");
  await ctx.page.waitForTimeout(150);
}

async function verifyDeckAndCardModals(ctx) {
  const deckButtons = ctx.page.locator("#deck_button");
  const deckBtnCount = await deckButtons.count();

  if (deckBtnCount > 0) {
    const masterDeckButton = deckButtons.nth(0);
    await masterDeckButton.click();
    await ctx.page.locator(".deck-card").first().waitFor({ state: "visible", timeout: 5000 });
    await ctx.page.waitForTimeout(500);
    await waitForImagesLoaded(ctx.page);
    const cardCount = await ctx.page.locator(".deck-card:visible").count();
    ctx.addCheck("deck-modal-opened", cardCount > 0, `${cardCount} visible cards`);
    ctx.report.brokenImages.push(...(await collectBrokenImages(ctx.page, "deck")));
    await ctx.screenshot("06-deck.png");

    const targetIdx = cardCount > 1 ? 1 : 0;
    await ctx.page.locator(".deck-card:visible").nth(targetIdx).click();
    await ctx.page.locator(".card-view.flex").waitFor({ state: "visible", timeout: 5000 });
    await ctx.page.waitForTimeout(300);
    await waitForImagesLoaded(ctx.page);
    ctx.addCheck("card-view-opened", true, `Opened card index ${targetIdx}`);
    ctx.report.brokenImages.push(...(await collectBrokenImages(ctx.page, "card-view")));
    await ctx.screenshot("07-card-view.png");

    await ctx.page.keyboard.press("Escape");
    await ctx.page.waitForTimeout(150);
    await ctx.page.keyboard.press("Escape");
    await ctx.page.waitForTimeout(150);
  }

  const drawPileButton = deckButtons.nth(1);
  if (deckBtnCount > 1 && (await drawPileButton.isVisible())) {
    await drawPileButton.click();
    await ctx.page.locator(".deck-card:visible").first().waitFor({ state: "visible", timeout: 5000 });
    await ctx.page.waitForTimeout(350);
    await waitForImagesLoaded(ctx.page);
    const drawCount = await ctx.page.locator(".deck-card:visible").count();
    ctx.addCheck("draw-pile-opened", drawCount > 0, `${drawCount} visible draw-pile cards`);
    await ctx.screenshot("08-draw-pile.png");
    await ctx.page.keyboard.press("Escape");
    await ctx.page.waitForTimeout(150);
  }
}

async function verifyLiveSsePatch(ctx) {
  if (!ctx.opts.patch || !ctx.opts.backendUrl) return;

  const sseBefore = ctx.report.sse.events.length;
  const relicsBefore = await ctx.page.locator("#relic-bar .hitbox").count();
  const patchedPayload = await postStateFile(
    ctx.opts.backendUrl,
    ctx.opts.channel,
    ctx.opts.patch,
  );
  const expectedRelics = Array.isArray(patchedPayload.relics)
    ? patchedPayload.relics.length
    : relicsBefore;

  const deadline = Date.now() + 5000;
  while (Date.now() < deadline) {
    const curRelics = await ctx.page.locator("#relic-bar .hitbox").count();
    if (ctx.report.sse.events.length > sseBefore && curRelics === expectedRelics) {
      break;
    }
    await ctx.page.waitForTimeout(100);
  }

  const relicsAfter = await ctx.page.locator("#relic-bar .hitbox").count();
  const sseDelta = ctx.report.sse.events.length - sseBefore;
  ctx.addCheck(
    "live-sse-patch",
    sseDelta > 0 && relicsAfter === expectedRelics,
    `SSE frames received: ${sseDelta}, relics: ${relicsBefore} -> ${relicsAfter} (expected ${expectedRelics})`,
  );

  await ctx.screenshot("09-after-patch.png");

  if (relicsAfter > 0) {
    await dismissTooltip(ctx.page);
    await verifyTooltip(ctx, {
      locator: ctx.page.locator("#relic-bar .hitbox").last(),
      checkName: "patched-relic-tooltip",
      screenshotName: "10-patched-relic-tooltip.png",
    });

    const patchedRelics = Array.isArray(patchedPayload.relics) ? patchedPayload.relics : [];
    const lastRelicName = patchedRelics[patchedRelics.length - 1];
    const lastStatsTip = lastRelicName ? getStatsTip(patchedPayload, lastRelicName) : null;
    if (lastStatsTip) {
      const info = await inspectStatsPowertip(ctx.page);
      const { passed, details } = validateStatsPowertip(lastRelicName, lastStatsTip, info);
      ctx.addCheck("patched-relic-stats-tooltip", passed, details);
    }

    const initialRelics = Array.isArray(ctx.initialFixture?.relics)
      ? ctx.initialFixture.relics
      : [];
    const updatedIdx = patchedRelics.findIndex((name, idx) => {
      if (initialRelics[idx] !== name) return false;
      const beforeTip = getStatsTip(ctx.initialFixture, name);
      const afterTip = getStatsTip(patchedPayload, name);
      return beforeTip && afterTip && beforeTip.description !== afterTip.description;
    });
    if (updatedIdx >= 0 && updatedIdx < relicsAfter) {
      const updatedName = patchedRelics[updatedIdx];
      const updatedStatsTip = getStatsTip(patchedPayload, updatedName);
      await dismissTooltip(ctx.page);
      await verifyTooltip(ctx, {
        locator: ctx.page.locator("#relic-bar .hitbox").nth(updatedIdx),
        checkName: "patched-existing-relic-stats-updated",
        screenshotName: "11-patched-existing-relic-stats.png",
      });
      const info = await inspectStatsPowertip(ctx.page);
      const { passed, details } = validateStatsPowertip(updatedName, updatedStatsTip, info);
      const lastCheck = ctx.report.checks[ctx.report.checks.length - 1];
      lastCheck.passed = lastCheck.passed && passed;
      lastCheck.details = details;
      if (!lastCheck.passed) {
        ctx.report.ok = false;
      }
    }
  }
}

async function runDefaultChecks(ctx) {
  await verifyInitialOverlay(ctx);
  await verifyRelicAndHitboxTooltips(ctx);
  await verifyMapModal(ctx);
  await verifyDeckAndCardModals(ctx);
  await verifyLiveSsePatch(ctx);
}

async function runCustomActions(ctx, cdp) {
  if (!ctx.opts.actions) return;

  const mod = await import(pathToFileURL(path.resolve(ctx.opts.actions)).href);
  if (typeof mod.default !== "function") {
    throw new Error(`--actions module ${ctx.opts.actions} must have a default export function`);
  }
  await mod.default({
    page: ctx.page,
    cdp,
    backendUrl: ctx.opts.backendUrl,
    channel: ctx.opts.channel,
    outDir: ctx.opts.outDir,
    postState: (filePath) => postStateFile(ctx.opts.backendUrl, ctx.opts.channel, filePath),
    screenshot: ctx.screenshot,
    addCheck: ctx.addCheck,
    report: ctx.report,
  });
}

async function main() {
  const opts = parseArgs(process.argv.slice(2));
  const viewport = parseViewport(opts.viewport);
  const executablePath = findChromium(opts.chromiumBin);

  fs.mkdirSync(opts.outDir, { recursive: true });

  const report = {
    ok: true,
    timestamp: new Date().toISOString(),
    url: opts.url,
    backendUrl: opts.backendUrl,
    channel: opts.channel,
    viewport,
    chromium: executablePath,
    screenshots: [],
    checks: [],
    sse: {
      connected: false,
      status: null,
      events: [],
    },
    consoleErrors: [],
    consoleWarnings: [],
    pageErrors: [],
    failedRequests: [],
    httpErrors: [],
    brokenImages: [],
  };

  function addCheck(name, passed, details = "") {
    report.checks.push({ name, passed, details });
    if (!passed) {
      report.ok = false;
    }
  }

  const browser = await chromium.launch({
    executablePath,
    headless: true,
    args: ["--no-sandbox", "--disable-gpu"],
  });

  try {
    const context = await browser.newContext({ viewport });
    const page = await context.newPage();
    const cdp = await context.newCDPSession(page);
    await cdp.send("Network.enable");

    cdp.on("Network.eventSourceMessageReceived", (ev) => {
      report.sse.events.push({
        eventName: ev.eventName,
        eventId: ev.eventId,
        dataLength: ev.data ? ev.data.length : 0,
        timestamp: ev.timestamp,
      });
    });

    page.on("console", (msg) => {
      const loc = msg.location();
      if (loc?.url?.endsWith("/favicon.ico")) {
        return;
      }
      const entry = {
        type: msg.type(),
        text: msg.text(),
        location: loc,
      };
      if (msg.type() === "error") {
        report.consoleErrors.push(entry);
      } else if (msg.type() === "warning") {
        report.consoleWarnings.push(entry);
      }
    });

    page.on("pageerror", (err) => {
      report.pageErrors.push({
        message: err.message,
        stack: err.stack || "",
      });
    });

    page.on("requestfailed", (req) => {
      // EventSource aborts cleanly when the browser closes at the end of verification.
      const failure = req.failure()?.errorText || "unknown";
      if (req.url().includes("/api/dev/events/") && failure === "net::ERR_ABORTED") {
        return;
      }
      report.failedRequests.push({
        url: req.url(),
        method: req.method(),
        resourceType: req.resourceType(),
        failure,
      });
    });

    page.on("response", (resp) => {
      const url = resp.url();
      const status = resp.status();
      if (url.includes("/api/dev/events/")) {
        report.sse.status = status;
        report.sse.connected = status === 200;
      }
      if (status >= 400 && !url.endsWith("/favicon.ico")) {
        report.httpErrors.push({
          url,
          status,
          statusText: resp.statusText(),
        });
      }
    });

    async function screenshot(filename) {
      const fullPath = path.join(opts.outDir, filename);
      await page.screenshot({ path: fullPath });
      report.screenshots.push(fullPath);
      return fullPath;
    }

    await page.goto(opts.url, { waitUntil: "domcontentloaded", timeout: 15000 });
    await page
      .locator("#relic-bar .hitbox, #map_button")
      .first()
      .waitFor({ state: "visible", timeout: 10000 });
    await page.waitForTimeout(400);
    await waitForImagesLoaded(page);

    const initialFixture = loadJsonIfExists(opts.fixture);
    const ctx = { page, report, opts, initialFixture, screenshot, addCheck };

    if (!opts.skipDefaultChecks) {
      await runDefaultChecks(ctx);
    }

    await runCustomActions(ctx, cdp);
  } catch (err) {
    report.ok = false;
    report.fatalError = err instanceof Error ? err.message : String(err);
    try {
      const pages = browser.contexts().flatMap((c) => c.pages());
      if (pages.length > 0) {
        const failPath = path.join(opts.outDir, "fatal-error.png");
        await pages[0].screenshot({ path: failPath });
        report.screenshots.push(failPath);
      }
    } catch {
      report.fatalErrorScreenshotFailed = true;
    }
    throw err;
  } finally {
    await browser.close();

    if (
      report.consoleErrors.length > 0 ||
      report.pageErrors.length > 0 ||
      report.failedRequests.length > 0 ||
      report.httpErrors.length > 0 ||
      report.brokenImages.length > 0
    ) {
      report.ok = false;
    }

    const reportPath = path.join(opts.outDir, "report.json");
    fs.writeFileSync(reportPath, JSON.stringify(report, null, 2));

    console.log("");
    console.log("=== Extension Verification Summary ===");
    console.log(`Status:           ${report.ok ? "PASS" : "FAIL"}`);
    console.log(`Channel:          ${report.channel}`);
    console.log(`Viewport:         ${viewport.width}x${viewport.height}`);
    console.log(`SSE Connected:    ${report.sse.connected} (${report.sse.events.length} broadcast events)`);
    console.log(`Console Errors:   ${report.consoleErrors.length}`);
    console.log(`Console Warnings: ${report.consoleWarnings.length}`);
    console.log(`Page Errors:      ${report.pageErrors.length}`);
    console.log(`Failed Requests:  ${report.failedRequests.length}`);
    console.log(`HTTP >=400:       ${report.httpErrors.length}`);
    console.log(`Broken Images:    ${report.brokenImages.length}`);
    console.log(`Screenshots:      ${report.screenshots.length}`);
    console.log(`Report:           ${reportPath}`);
    for (const check of report.checks) {
      console.log(`  [${check.passed ? "OK" : "FAIL"}] ${check.name}: ${check.details}`);
    }
    if (report.fatalError) {
      console.error(`Fatal Error:      ${report.fatalError}`);
    }
  }

  if (!report.ok && !opts.noFail) {
    process.exitCode = 1;
  }
}

main().catch((err) => {
  console.error(err);
  process.exit(1);
});
