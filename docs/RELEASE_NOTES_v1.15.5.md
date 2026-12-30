# MDPlus v1.15.5 Release Notes

> **Release Date:** December 29, 2026  
> **Tag:** v1.15.5  
> **Target Framework:** .NET 8.0 Windows Desktop (WPF)  

MDPlus v1.15.5 fixes vertical elevation and pill height bloat across inline code pills (dates, tickers, metrics, identifiers), HTML `<code>`/`<kbd>` elements, broken image placeholders, and inline/display LaTeX math by breaking `FlowDocument.LineHeight = 24` inheritance inside `InlineUIContainer` elements and recalibrating font-proportional vertical baseline offsets.

---

## 🚀 Key Feature Highlights & Fixes

### 1. Eliminated `LineHeight = 24` Inheritance Bloat in Inline Containers
- **Compact Pill Geometry:** Reset `LineHeight` to `double.NaN` (`TextBlock.SetLineHeight(..., double.NaN)` and inner `TextBlock.LineHeight = double.NaN`) across `CodeInline` pills, HTML `<code>` and `<kbd>` tags, broken image fallback placeholders, and LaTeX display/inline math containers.
- **Root Cause Fixed:** Previously, WPF inherited `FlowDocument.LineHeight = 24` into every nested `TextBlock` inside `InlineUIContainer`s, pinning glyphs at the top of a 24-DIP box with ~9 DIPs of dead space below — bloating inline code pills to 28 DIPs (35 px at 125% DPI) and hoisting glyphs far above the prose baseline.

### 2. Calibrated Baseline Offsets & Ambient Font Scaling
- **Inline Code & HTML `<code>`/`<kbd>`:** Recalibrated zero-sum vertical margin from `-1.0 / 15.0` to `+1.7 / 15.0` so Cascadia Code/Consolas glyphs sit collinearly with Segoe UI prose across body text and headings H1–H6.
- **Inline LaTeX Math (`$...$`):** Recalibrated zero-sum vertical margin from `-1.0 / 15.0` to `+0.8 / 15.0` and updated internal `MathFont`/`TextFont` harmonization shift from `1.8 / 14.5` to `0.8 / 15.0`, eliminating line-step contraction (`21.98` → `24.0` DIP invariance).
- **Ambient Font Parity:** Updated default `ConvertInline` font size from `14.5` to `15.0` (matching `FlowDocument.FontSize`) and forwarded `ambientFontSize` to `HtmlWpfRenderer.RenderHtmlInline`.

### 3. Automated Regression & E2E Test Updates
- **New Regression Test (`TestInlineCodeBaselineAndLineHeightIsolation`):** Verifies `LineHeight` isolation (`double.NaN`), scaled zero-sum margins across paragraphs, lists, callouts (`NOTE`/`TIP`), headings H1–H6, tables, HTML `<code>`/`<kbd>`, and image placeholders, round-trip serialization, compact `ActualHeight < 22.0` / `TextBlock.ActualHeight < 18.0`, `24.0` DIP line-step invariance, and rendered baseline delta `<= 1.5` DIPs.
- **Updated Alignment Tests:** Synchronized `TestRunner.cs` and E2E Tiers 1–5 math margin expectations (`+0.8 / 15.0`), tightened non-elevation guards back to `-2.5` DIPs, and updated version synchronization checks to `v1.15.5`.

---

## 🛡️ Cryptographic Verification

All distributed assets are authenticated using cryptographic SHA-256 digests:

```powershell
# PowerShell verification:
Get-FileHash MDPlus-Setup.exe -Algorithm SHA256
Get-FileHash MDPlus.exe -Algorithm SHA256
Get-FileHash MDPlus-1.15.5-src.zip -Algorithm SHA256
```

```cmd
:: Command Prompt verification:
certutil -hashfile MDPlus-Setup.exe SHA256
certutil -hashfile MDPlus.exe SHA256
certutil -hashfile MDPlus-1.15.5-src.zip SHA256
```

### Official Assets
- [**MDPlus-Setup.exe**](https://github.com/nickf-sudomania/mdplusplus/releases/download/v1.15.5/MDPlus-Setup.exe) — Windows Setup Installer with .NET 8 Bootstrapper, Multi-Format Associations & Folder Context Menu
- [**MDPlus.exe**](https://github.com/nickf-sudomania/mdplusplus/releases/download/v1.15.5/MDPlus.exe) — Standalone Portable Single-File Binary
- [**MDPlus-win-x64.zip**](https://github.com/nickf-sudomania/mdplusplus/releases/download/v1.15.5/MDPlus-win-x64.zip) — Portable Zip Distribution
- [**MDPlus-1.15.5-src.zip**](https://github.com/nickf-sudomania/mdplusplus/releases/download/v1.15.5/MDPlus-1.15.5-src.zip) — Source Code Archive
- [**MDPlus.1.15.5.checksums.sha256**](https://github.com/nickf-sudomania/mdplusplus/releases/download/v1.15.5/MDPlus.1.15.5.checksums.sha256) — Notepad++ Compatible Checksum Manifest
- [**SHA256SUMS.txt**](https://github.com/nickf-sudomania/mdplusplus/releases/download/v1.15.5/SHA256SUMS.txt) — Master Cryptographic Checksum Manifest
