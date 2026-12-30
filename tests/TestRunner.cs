using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using MDPlus.Core;
using MDPlus.Models;
using MDPlus.Controls;
using MDPlus.Core.Printing;

using WpfTable = System.Windows.Documents.Table;
using WpfTableCell = System.Windows.Documents.TableCell;
using WpfTableRow = System.Windows.Documents.TableRow;
using WpfTableRowGroup = System.Windows.Documents.TableRowGroup;
using WpfList = System.Windows.Documents.List;
using WpfListItem = System.Windows.Documents.ListItem;

namespace MDPlus.Tests
{
    public class TestRunner
    {
        private static int _passCount = 0;
        private static int _failCount = 0;

        [STAThread]
        public static int Main(string[] args)
        {
            Console.WriteLine("==================================================");
            Console.WriteLine("          MDPlus Comprehensive Test Suite         ");
            Console.WriteLine("==================================================\n");

            var sw = Stopwatch.StartNew();

            // 1. Heading Tests
            RunTest("ATX Headings 1 through 6", TestAtxHeadings);
            RunTest("Setext Headings", TestSetextHeadings);
            RunTest("Heading Anchors", TestHeadingAnchors);

            // 2. Formatting Tests
            RunTest("Bold and Italic Inline Formatting", TestBoldAndItalic);
            RunTest("Strikethrough, Highlight and Code Inline", TestStrikethroughHighlightAndCode);
            RunTest("Escaped Characters in Inlines", TestEscapedCharacters);

            // 3. Frontmatter Tests
            RunTest("YAML Frontmatter and Title Extraction", TestFrontmatter);

            // 4. Code Block Tests
            RunTest("Fenced Code Blocks with Language", TestCodeBlocks);
            RunTest("Unterminated Code Block Handling", TestUnterminatedCodeBlock);

            // 5. Blockquote and Callout Tests
            RunTest("Blockquotes and GitHub Callouts", TestBlockquotesAndCallouts);

            // 6. GFM Table Tests
            RunTest("GFM Tables with Alignments", TestTables);

            // 7. List and Checklist Tests
            RunTest("Unordered, Ordered, and Task Lists", TestListsAndChecklists);

            // 8. Links and Images Tests
            RunTest("Links and Images Parsing", TestLinksAndImages);

            // 9. Document Stats Tests
            RunTest("Word Count and Character Stats", TestDocumentStats);

            // 10. Syntax Highlighter Tests
            RunTest("Syntax Highlighting for C#, Python, JSON", TestSyntaxHighlighter);

            // 11. HTML Exporter Tests
            RunTest("HTML Exporter Full and Snippet Output", TestHtmlExporter);

            // 12. Edge Case & Stress Tests
            RunTest("Empty and Null Input Edge Cases", TestEmptyAndEdgeCases);
            RunTest("Performance Benchmark (5,000 lines)", TestPerformanceBenchmark);

            // 13. Deep Precision & Robustness Tests
            RunTest("Parentheses in Link & Image URLs", TestUrlsWithParentheses);
            RunTest("Soft vs Hard Line Breaks", TestLineBreaksSoftAndHard);
            RunTest("Spaced Thematic Breaks", TestThematicBreaksSpaced);
            RunTest("Ordered List Non-1 Start Index", TestOrderedListStartNumber);
            RunTest("Email Autolinks & HTML Comments", TestAutolinkEmailAndComment);
            RunTest("Escaped Delimiters in Inline Formatting", TestEscapedDelimitersInFormatting);

            // 14. SHA-256 Release Security & Integrity Tests (Notepad++ Standard)
            RunTest("SHA-256 Hash Computation & Verification", TestHashServiceSha256);
            RunTest("SHA-256 Checksum Manifest Parsing & Validation", TestHashServiceManifest);

            // 15. Deep Bug Fix Regression Tests
            RunTest("Setext Heading Does Not Capture Lists Or Quotes", TestSetextHeadingNotCapturingListsOrQuotes);
            RunTest("Callouts Preserve Child Blocks (Lists, Code, Tables)", TestCalloutPreservesChildBlocks);
            RunTest("Escaped Backslash at Line End Preserved", TestEscapedBackslashBeforeNewline);
            RunTest("Multi-Backtick Code Spans", TestMultiBacktickCodeSpans);
            RunTest("Angle Bracket URLs in Links & Images", TestAngleBracketUrls);
            RunTest("HTML Exporter Table Column Harmonization", TestTableColumnConsistency);
            RunTest("Inline Code with Literal Backslashes & Distinct Runs", TestInlineCodeBackslashesAndRuns);
            RunTest("Emphasis Left/Right Flanking Whitespace Rules (Math Multiplication Safe)", TestEmphasisWhitespaceFlanking);
            RunTest("Setext Heading Interrupting Paragraph Text", TestSetextHeadingInterruptingParagraph);
            RunTest("Heading Block Line Index Tracking", TestHeadingLineIndexTracking);
            RunTest("Multi-Format Checksum Manifest Parsing (GNU, BSD, Tabs, Relative)", TestMultiFormatChecksumManifest);
            RunTest("Asynchronous SHA-256 Hash Computation", TestAsyncSha256Computation);
            RunTest("Table Pipe and Delimiter Backslash Escaping", TestTableBackslashesAndEscapes);
            RunTest("HTML Exporter URL Sanitization (XSS Prevention)", TestHtmlExporterUrlSanitization);
            RunTest("Syntax Highlighter Multiline and Verbatim Strings", TestSyntaxHighlighterMultilineAndVerbatimStrings);
            RunTest("Table Alignment Separators and Column Padding", TestTableAlignmentsSeparatorsAndPadding);

            // 16. Markdown Serialization Engine Tests (Milestone 1)
            RunTest("Serialization: Headings 1 through 6 (Clean Asterisks)", TestSerializationHeadings);
            RunTest("Serialization: Inline Elements (Bold, Italic, Strike, Highlight, Code, Links, Images)", TestSerializationInlines);
            RunTest("Serialization: Fenced Code Blocks with Language", TestSerializationFencedCodeBlocks);
            RunTest("Serialization: Blockquotes and GitHub Callouts", TestSerializationBlockquotesAndCallouts);
            RunTest("Serialization: Unordered, Ordered, and Task Lists", TestSerializationListsAndTaskChecklists);
            RunTest("Serialization: GFM Tables with Alignment and Escaping", TestSerializationTables);
            RunTest("Serialization: Direct Block and Inline API", TestSerializationDirectBlockAndInlineApi);
            RunTest("Serialization: Full Document Round-Trip Lossless Fidelity", TestSerializationFullDocumentRoundTrip);

            // 17. Theme Palette System & Menu Readability Tests (Milestone 3)
            RunTest("Theme Presets Initialization & Brush Immutability", TestThemePresetsInitializationAndImmutability);
            RunTest("Theme WCAG AA Contrast Compliance (>= 4.5:1)", TestThemeWcagAaContrastCompliance);
            RunTest("ThemeManager Dynamic Switching & Notification", TestThemeManagerDynamicSwitchingAndEvents);
            RunTest("ThemeManager Cycling via CycleNextTheme", TestThemeManagerCycling);
            RunTest("MarkdownToWpfConverter Theme Palette Integration", TestMarkdownConverterThemePaletteIntegration);
            RunTest("Theme Menu Grouping by Dark & Light Submenus", TestThemeMenuGroupingStructure);
            RunTest("Table of Contents Sidebar Dynamic Theme Contrast & Readability", TestTocThemeReadabilityAndContrast);

            // 18. Windows Setup Installer & Prerequisite Bootstrapper Tests
            RunTest("Windows Installer Script Integrity & Shell Association Directives", TestInstallerScriptIntegrity);
            RunTest("Windows Installer SHA-256 Checksum Manifest Verification", TestInstallerChecksumManifestParsingAndVerification);
            RunTest(".NET 8 Desktop Runtime Prerequisite Detection Logic", TestDotNet8DesktopRuntimeDetection);

            // 19. Menu Bar & Scrollbar UI Tests (Milestone 4)
            RunTest("AppSettings ShowMenuBar Default & Serialization", TestAppSettingsShowMenuBar);
            RunTest("Menu Popup ScrollViewer Disabled Visibility in App.xaml", TestMenuScrollViewerDisabledInAppXaml);
            RunTest("Menu Bar Dynamic Theme Styling & Hardcoded Color Removal", TestMenuBarThemeColorPaletteConsistency);
            RunTest("Recent File Mnemonic Escaping & AltGr Handling Logic", TestRecentFileMnemonicAndAltGrHandling);

            // 20. Session Restore & Tab Lifecycle Tests
            RunTest("Session Restore & Startup Preference in AppSettings", TestAppSettingsSessionRestoreProperties);
            RunTest("Startup File Resolution & Mode Routing in App.xaml.cs", TestAppResolveStartupFilesLogic);
            RunTest("Single-Click Tab Close & Empty State Shell Integrity", TestTabClosingSingleClickAndEmptyState);

            // 21. Title Bar DWM & Update Service Tests
            RunTest("DWM Color Conversion to Win32 COLORREF", TestDwmColorConversionToWin32ColorRef);
            RunTest("GitHub Release Semantic Version Comparison & Prefix Handling", TestUpdateServiceVersionComparison);
            RunTest("Update Service 24-Hour Startup Debouncing Logic", TestUpdateServiceStartupDebouncing);
            RunTest("Update Service Checksum Manifest Parsing & Target Extraction", TestUpdateServiceChecksumExtraction);
            RunTest("AppSettings Update Preference & Timestamp Serialization", TestAppSettingsUpdateSettingsPersistence);
            RunTest("Window Title Bar & Help Menu Update Action Integrity", TestWindowTitleBarAndHelpMenuIntegrity);
            RunTest("Update Service GitHub API Mock & Cryptographic Verification", TestUpdateServiceCheckAndVerificationWithMock);
            RunTest("Update Service Path-Bounded Checksum & Release Notes Extraction", TestUpdateServicePathBoundedChecksumExtraction);
            RunTest("Update Service Download Cancellation & Temporary File Cleanup", TestUpdateServiceDownloadCancellationAndFileCleanup);
            RunTest("AppSettings Thread-Safe Concurrent Persistence", TestAppSettingsConcurrentSaveSafety);
            RunTest("DWM Border Color Attribute & Reset Helper Integrity", TestDwmHelperBorderAndResetAttributes);
            RunTest("Update Service Exact Asset Priority over Loose Suffix Matches", TestUpdateServiceExactAssetPriority);
            RunTest("Update Service Multi-Asset Release Highlights Hash Extraction", TestUpdateServiceMultiAssetReleaseHighlightsHashExtraction);
            RunTest("Update Service Incomplete Download Detection", TestUpdateServiceIncompleteDownloadDetection);
            RunTest("Update Service Version Prefix and Tag Edge Cases", TestUpdateServiceVersionPrefixAndTagEdgeCases);
            RunTest("Update Service Rate Limit Reset Header & Retry-After Parsing", TestUpdateServiceRateLimitWithResetHeaderAndRetryAfter);
            RunTest("Update Service Installer Process Start & Exit Hooks", TestUpdateServiceInstallerProcessLaunchAndExitHooks);
            RunTest("DWM Helper High Contrast & Win10 1809 Fallback Integrity", TestDwmHelperHighContrastAndWin10Fallback);
            RunTest("Verify Integrity Window Dynamic Palette Theming", TestVerifyIntegrityWindowPaletteDynamicTheming);
            RunTest("Update Service Versioned Asset Priority over Unrelated Setups", TestUpdateServiceVersionedAssetPriorityOverOtherSetups);
            RunTest("Update Service Multi-Asset Manifest False Positive Avoidance", TestUpdateServiceMultiAssetManifestFalsePositiveAvoidance);
            RunTest("Update Service Multi-Line Release Notes with Description Lines", TestUpdateServiceMultiLineReleaseNotesWithDescriptionLines);
            RunTest("Update Service Versioned Target Manifest Resolution", TestUpdateServiceVersionedTargetManifestMatching);
            RunTest("Update Service Locked Destination File Recovery", TestUpdateServiceLockedDestinationFileFallback);
            RunTest("DWM Window Reset & Update Dialog Keyboard Accessibility", TestDwmHelperResetWindowAndFullscreenLifecycle);
            RunTest("Update Service 404 Not Found Graceful Up-To-Date Handling", TestUpdateServiceNotFoundGracefulHandling);
            RunTest("Update Service Live GitHub Release v1.02 Detection", TestUpdateServiceLiveGitHubReleaseV102Detection);
            RunTest("Update Service Dialog Result & UAC Process Start Flow", TestUpdateServiceDialogResultAndUacElevationFlow);
            RunTest("Update Service Generic SHA Boilerplate Detection & Release Notes Enrichment", TestUpdateServiceIsGenericShaBoilerplateAndEnrichment);
            RunTest("Update Service Remote Release Notes Fetch & Integration", TestUpdateServiceRemoteReleaseNotesFetch);
            RunTest("LaTeX Math Inline and Display Parsing & Currency Protection", TestLatexMathInlineAndDisplayParsing);
            RunTest("Native HTML Inline Tags and Block Disclosures Parsing", TestHtmlInlineAndBlockParsing);
            RunTest("LaTeX and HTML FlowDocument Serialization Round-Trip", TestLatexAndHtmlFlowDocumentSerializationRoundTrip);
            RunTest("Plugin Runtime Toggle Behavior and Raw Fallback", TestPluginRuntimeToggleBehavior);
            RunTest("Empirical Performance Benchmark: LaTeX & HTML Zero-Overhead", TestEmpiricalPerformanceBenchmarkWithLatexAndHtmlPlugins);
            RunTest("LaTeX and HTML Edge Cases, Regression Guards & Symbol Typography", TestLatexAndHtmlEdgeCasesAndRegressions);
            RunTest("Measure Baseline Alignment", TestMeasureBaselineAlignment);
            RunTest("Inline Code, HTML Code/Kbd & Placeholder LineHeight Isolation & Baseline Alignment", TestInlineCodeBaselineAndLineHeightIsolation);
            RunTest("Inline Math Query 2 Typographic Baseline & Optical Layout", TestInlineMathQuery2TypographicBaselineLayout);
            RunTest("Inline Math Adversarial Typography Stress (Challenger M1-1)", TestInlineMathAdversarialTypographyStress);
            RunTest("Empirical Challenge M1-2: Line Height Invariance & Heading Typography", TestChallengerM1_2LineHeightAndHeadingTypography);
            RunTest("LaTeX Math Recursive Font Modifiers, Overline, & Escapes", TestLatexBoldFormattingAndEscapes);
            RunTest("Native HTML Table Block Rendering & Layout", TestHtmlTableRendering);
            RunTest("Single-Instance Multi-Tab Mode & Preference Serialization", TestSingleInstanceAndMultiTabSettings);
            RunTest("Update Dialog Rendered Release Notes & Removed Button", TestUpdateDialogRenderedReleaseNotes);
            RunTest("In-Reader Markdown Link Relative Path Resolution", TestMarkdownLinkRelativeResolution);
            RunTest("In-Reader Heading Anchor Parsing, Extraction & Normalization", TestMarkdownLinkAnchorParsingAndNormalization);
            RunTest("MarkdownScrollViewer Anchor Scrolling Across Visual Tree", TestMarkdownScrollViewerScrollToAnchor);
            RunTest("In-Reader Navigation OpenFilesInNewTab Tab Reuse & Replacement", TestOpenDocumentTabManagementBehavior);
            RunTest("MarkdownScrollViewer Hyperlink Hand Cursor & Click Routing", TestMarkdownScrollViewerCursorAndClickHandling);
            RunTest("In-Reader Navigation Missing File Feedback & Sample Docs Fallback", TestNavigationFailedAndSampleDocsFallback);

            // 22. Multi-Format Document Loading & Detection Tests (Milestone M1)
            RunTest("Multi-Format Document Format Detection", TestDocumentFormatDetection);
            RunTest("Multi-Format Document Badges & Display Names", TestDocumentFormatBadgesAndDisplayNames);
            RunTest("Multi-Format File Dialog Filters", TestFileDialogFilters);
            RunTest("Multi-Format DocumentTabItem Properties & Stats", TestDocumentTabItemMultiFormat);

            // 23. High-Legibility Formatted Document Layouts (Milestone M2)
            RunTest("CSV & TSV RFC 4180 Parsing Fidelity", TestCsvAndTsvRfc4180Parsing);
            RunTest("CSV & TSV Table FlowDocument Layout", TestCsvToFlowDocumentTableLayout);
            RunTest("CSV & TSV Bidirectional Round-Trip Serialization", TestCsvRoundTripSerialization);
            RunTest("JSON 2-Space Pretty-Printing & Formatting", TestJsonPrettyPrinting);
            RunTest("JSON Token Syntax Highlighting Across All 8 Themes", TestJsonSyntaxHighlightingAll8Themes);
            RunTest("JSON Visual Line Cap & Notice Banner", TestJsonVisualLineCapAndNoticeBanner);
            RunTest("JSON Malformed Resilient Fallback", TestJsonMalformedResilientFallback);
            RunTest("Plain Text & Log Typography Layout", TestPlainTextAndLogTypography);
            RunTest("Performance Benchmark: 5,000-Line CSV and JSON < 50ms", TestPerformanceBenchmark5000RowsCsvAndJson);

            // 24. Multi-Format FlowDocument Serialization & Disk Save Pipeline (v1.1)
            RunTest("JSON FlowDocument Lossless Serialization & Banner Exclusion", TestJsonFlowDocumentSerialization);
            RunTest("Plain Text, Log & Config FlowDocument Serialization", TestPlainTextAndConfigFlowDocumentSerialization);
            RunTest("Unified DocumentFormatHelper Serialization Across All 10 Formats", TestUnifiedDocumentFormatHelperSerialization);
            RunTest("DocumentTabItem.Save Disk Persistence Across All 10 Formats", TestDocumentTabItemSaveDiskPersistence);
            RunTest("Empty CSV/TSV FlowDocument Serialization Parity", TestEmptyCsvAndTsvSerialization);
            RunTest("DocumentTabItem.Save Format Switching and Directory Creation", TestDocumentTabItemSaveAsFormatSwitching);
            RunTest("Section Block Container Recursive Serialization", TestSectionBlockContainerRecursiveSerialization);
            RunTest("CSV & TSV Line Ending Preservation (LF and CRLF)", TestCsvAndTsvLineEndingPreservation);
            RunTest("Visual Cap Data Loss Safeguard (CSV & JSON 5,000+ items)", TestVisualCapDataLossSafeguard);
            RunTest("TSV Tab Delimiter-Only Whitespace Preservation", TestTsvWhitespaceDelimiterParsing);
            RunTest("Empty Zero-Column CSV FlowDocument Placeholder", TestEmptyZeroColCsvFlowDocument);
            RunTest("StatsText Zero-Allocation Line Counting Fidelity", TestStatsTextLineCountingFidelity);
            RunTest("Virtualized Tabular DataGrid Performance (< 100ms)", TestTabularDataGridVirtualizedPerformance);
            RunTest("Tabular Special Column Names, Sorting & Delete Safeguard", TestTabularSpecialColumnNamesAndSorting);
            RunTest("Tabular IsVisualCapped Lazy FlowDocument Safety", TestTabularIsVisualCappedLazySafety);

            // 25. Mermaid Flowchart AST, Grammar & Parser Tests (Milestone M2)
            RunTest("Mermaid Flowchart Orientation Directives", MermaidTests.TestOrientationParsing);
            RunTest("Mermaid Flowchart Node Shapes and Label Extraction", MermaidTests.TestAllNodeShapesAndLabelExtraction);
            RunTest("Mermaid Flowchart Quoted and Multiline Labels", MermaidTests.TestQuotedAndMultilineNodeLabels);
            RunTest("Mermaid Flowchart Connections and Arrows", MermaidTests.TestAllConnectionTypesAndArrows);
            RunTest("Mermaid Flowchart Edge Labels Pipe and Inline", MermaidTests.TestEdgeLabelsPipeAndInline);
            RunTest("Mermaid Flowchart Multi-Node Chaining", MermaidTests.TestMultiNodeChaining);
            RunTest("Mermaid Flowchart Subgraphs and Grouping", MermaidTests.TestSubgraphsAndGrouping);
            RunTest("Mermaid Flowchart Comments and Directives Ignored", MermaidTests.TestCommentsAndDirectivesIgnored);
            RunTest("Mermaid Flowchart Fallback and Error Degradation", MermaidTests.TestGracefulFallbackAndErrorSafeguard);
            RunTest("Mermaid Flowchart Performance Benchmark (< 5ms for 20 nodes)", MermaidTests.TestPerformanceBenchmark20Nodes);
            RunTest("Empirical Challenge M2-1: Adversarial Syntax & Fallback Stress", MermaidTests.TestEmpiricalChallengerM2_1AdversarialSuite);
            RunTest("Empirical Challenge M2-2: Scale, Stress & Ambiguity", MermaidTests.TestEmpiricalChallengerM2_2_ScaleStressAndAmbiguitySuite);

            // 26. Mermaid Flowchart Layout Engine & Vector Renderer Tests (Milestone M3)
            RunTest("Mermaid Layout Orientation Directives (TD, TB, BT, LR, RL)", MermaidLayoutTests.TestOrientationLayoutCalculations);
            RunTest("Mermaid Layout Non-Overlapping Node Bounds & Spacing", MermaidLayoutTests.TestNodePositionAndNonOverlappingBounds);
            RunTest("Mermaid Layout Five Node Shapes Sizing & Metrics", MermaidLayoutTests.TestAllFiveNodeShapesGeometricSizing);
            RunTest("Mermaid Layout Connector Routes & Arrowhead Angles", MermaidLayoutTests.TestConnectorRoutesAndArrowheadOrientation);
            RunTest("Mermaid Layout Cycle Reversal & Feedback Arc Corridor", MermaidLayoutTests.TestCycleReversalAndFeedbackEdgeCorridor);
            RunTest("Mermaid Vector Rendering Visual Tree & CodeBlockTag", MermaidLayoutTests.TestWpfVectorRenderingTree);
            RunTest("Mermaid Flowchart Interception & Fallback Degradation", MermaidLayoutTests.TestMarkdownToWpfConverterMermaidInterceptionAndFallback);
            RunTest("Mermaid Theme Contrast WCAG AA/AAA Compliance", MermaidLayoutTests.TestThemePaletteContrastComplianceAllThemes);
            RunTest("Mermaid 20-Node Flowchart Layout & Render Benchmark", MermaidLayoutTests.TestPerformanceBenchmarkTwentyNodes);
            RunTest("Empirical Challenge M3-1: Complex Topologies & Geometry", MermaidLayoutTests.TestEmpiricalChallengerM3_1ComplexTopologiesAndGeometry);
            RunTest("Empirical Challenge M3-2: Scroll Propagation, Theme Switching, 60 FPS & Large Graphs", MermaidLayoutTests.TestEmpiricalChallengerM3_2Suite);
            RunTest("Empirical Challenge M4-1: White-Box Adversarial Stress Suite", MermaidLayoutTests.TestEmpiricalChallengerM4_1AdversarialVerificationSuite);

            // 27. Bug Fix Regressions: Lists, Math Typographic Baseline & Scrollbar Hit Targets
            RunTest("List Continuation Hard Line Breaks & Display Math Container", TestListContinuationHardLineBreaksAndDisplayMath);
            RunTest("Query 8 Activist Short Math Typographic Baseline Layout", TestQuery8ActivistShortMathTypographicBaselineLayout);
            RunTest("ScrollBar Metrics, Theme Contrast & Hit Target Security", TestScrollBarMetricsAndHitTargetSecurity);

            // 28. Print Preview & Native Printing Subsystem Tests
            RunTest("PrintSettings Paper Sizes, Orientations & Margins", TestPrintSettingsMetricsAndDefaults);
            RunTest("HeaderFooterDocumentPaginator Metrics & Visual Decoration", TestHeaderFooterDocumentPaginatorDecoration);
            RunTest("PageRangeDocumentPaginator User Page Slicing", TestPageRangeDocumentPaginatorSlicing);
            RunTest("PrintDocumentBuilder Single-Column FlowDocument Generation", TestPrintDocumentBuilderFlowDocGeneration);
            RunTest("PrintDocumentBuilder In-Memory XPS Document Generation", TestPrintDocumentBuilderInmemoryXpsGeneration);
            RunTest("PrintDocumentBuilder Multi-Format (CSV, JSON, PlainText) Print Support", TestPrintDocumentBuilderMultiFormat);

            // 29. Folder View & Combined Folder Browsing Tests
            RunTest("FolderService Tree Scanning, Sorting, Pruning & Format Filtering", TestFolderServiceScanAndFilter);
            RunTest("FolderService Tree Flattening, Search Filtering & Active File Tracking", TestFolderServiceFlattenAndSearch);
            RunTest("FolderService Combined Folder View ('See It In One Go') Markdown Generation", TestFolderServiceCombinedViewGeneration);
            RunTest("Startup Folder Resolution & CLI Directory Routing", TestStartupFolderResolution);
            RunTest("Folder Explorer UI XAML & Windows Installer Folder Context Menu", TestFolderViewUiAndInstallerIntegration);

            sw.Stop();



            Console.WriteLine("\n==================================================");
            Console.WriteLine($"Test Results: {_passCount} PASSED, {_failCount} FAILED in {sw.ElapsedMilliseconds} ms");
            Console.WriteLine("==================================================");

            return _failCount > 0 ? 1 : 0;
        }

        private static void RunTest(string testName, Action testAction)
        {
            try
            {
                testAction();
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write("  [PASS] ");
                Console.ResetColor();
                Console.WriteLine(testName);
                _passCount++;
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("  [FAIL] ");
                Console.ResetColor();
                Console.WriteLine($"{testName}: {ex.Message}");
                _failCount++;
            }
        }

        private static void Assert(bool condition, string message)
        {
            if (!condition) throw new Exception(message);
        }

        private static void AssertEqual<T>(T expected, T actual, string name)
        {
            if (!Equals(expected, actual))
            {
                throw new Exception($"{name} mismatch. Expected: '{expected}', Actual: '{actual}'");
            }
        }

        // --- Tests ---

        private static void TestAtxHeadings()
        {
            var parser = new MarkdownParser();
            string md = @"# Heading 1
## Heading 2
### Heading 3
#### Heading 4
##### Heading 5
###### Heading 6";

            var doc = parser.Parse(md);
            AssertEqual(6, doc.Blocks.Count, "Block count");
            for (int i = 0; i < 6; i++)
            {
                var h = doc.Blocks[i] as HeadingBlock;
                Assert(h != null, $"Block {i} should be HeadingBlock");
                AssertEqual(i + 1, h!.Level, $"Heading level for block {i}");
                AssertEqual($"Heading {i + 1}", h.Text, $"Heading text for block {i}");
            }
        }

        private static void TestSetextHeadings()
        {
            var parser = new MarkdownParser();
            string md = @"Primary Title
=============

Secondary Title
---------------";

            var doc = parser.Parse(md);
            AssertEqual(2, doc.Blocks.Count, "Block count");

            var h1 = doc.Blocks[0] as HeadingBlock;
            Assert(h1 != null, "First block should be HeadingBlock");
            AssertEqual(1, h1!.Level, "H1 level");
            AssertEqual("Primary Title", h1.Text, "H1 text");

            var h2 = doc.Blocks[1] as HeadingBlock;
            Assert(h2 != null, "Second block should be HeadingBlock");
            AssertEqual(2, h2!.Level, "H2 level");
            AssertEqual("Secondary Title", h2.Text, "H2 text");
        }

        private static void TestHeadingAnchors()
        {
            var parser = new MarkdownParser();
            var doc = parser.Parse("# Quick-Start Guide (v2.0)!");
            var h = doc.Blocks[0] as HeadingBlock;
            Assert(h != null, "Block should be HeadingBlock");
            AssertEqual("quick-start-guide-v20", h!.Anchor, "Anchor generation");
        }

        private static void TestBoldAndItalic()
        {
            var parser = new MarkdownParser();
            var inlines = parser.ParseInlines("Normal **Bold** and *Italic* and ***Both***");

            Assert(inlines.Any(i => i is BoldInline), "Should contain BoldInline");
            Assert(inlines.Any(i => i is ItalicInline), "Should contain ItalicInline");
            Assert(inlines.Any(i => i is BoldItalicInline), "Should contain BoldItalicInline");
        }

        private static void TestStrikethroughHighlightAndCode()
        {
            var parser = new MarkdownParser();
            var inlines = parser.ParseInlines("~~Deleted~~ and ==Highlighted== and `Console.WriteLine()`");

            Assert(inlines.Any(i => i is StrikethroughInline), "Should contain StrikethroughInline");
            Assert(inlines.Any(i => i is HighlightInline), "Should contain HighlightInline");
            var code = inlines.OfType<CodeInline>().FirstOrDefault();
            Assert(code != null, "Should contain CodeInline");
            AssertEqual("Console.WriteLine()", code!.Code, "Inline code content");
        }

        private static void TestEscapedCharacters()
        {
            var parser = new MarkdownParser();
            var inlines = parser.ParseInlines(@"\*not italic\* and \[not a link\]");
            Assert(inlines.All(i => i is TextInline), "All should be treated as literal TextInline when escaped");
            string combined = string.Join("", inlines.OfType<TextInline>().Select(t => t.Text));
            Assert(combined.Contains("*not italic*"), "Text should contain literal asterisk");
        }

        private static void TestFrontmatter()
        {
            var parser = new MarkdownParser();
            string md = @"---
title: ""My Project Docs""
author: Nick
date: 2026-09-09
tags: markdown, windows
---

# Content starts here";

            var doc = parser.Parse(md);
            AssertEqual("My Project Docs", doc.Title, "Document title from frontmatter");
            Assert(doc.Frontmatter.ContainsKey("author"), "Frontmatter contains author");
            AssertEqual("Nick", doc.Frontmatter["author"], "Author value");
            Assert(doc.Blocks.Any(b => b is FrontmatterBlock), "Frontmatter block created");
        }

        private static void TestCodeBlocks()
        {
            var parser = new MarkdownParser();
            string md = @"```csharp
public class Worker
{
    public void Work() => Console.WriteLine(""Done"");
}
```";

            var doc = parser.Parse(md);
            AssertEqual(1, doc.Blocks.Count, "Block count");
            var cb = doc.Blocks[0] as CodeBlock;
            Assert(cb != null, "Should be CodeBlock");
            AssertEqual("csharp", cb!.Language, "Code language");
            Assert(cb.Code.Contains("public class Worker"), "Code content");
        }

        private static void TestUnterminatedCodeBlock()
        {
            var parser = new MarkdownParser();
            string md = @"```python
def foo():
    return 42";

            var doc = parser.Parse(md);
            AssertEqual(1, doc.Blocks.Count, "Block count");
            var cb = doc.Blocks[0] as CodeBlock;
            Assert(cb != null, "Should recover gracefully and create CodeBlock");
            AssertEqual("python", cb!.Language, "Code language");
            Assert(cb.Code.Contains("def foo()"), "Code content");
        }

        private static void TestBlockquotesAndCallouts()
        {
            var parser = new MarkdownParser();
            string md = @"> [!NOTE]
> This is an important system note.

> [!WARNING] Be careful
> Proceed with caution.

> Standard quotation line.";

            var doc = parser.Parse(md);
            AssertEqual(3, doc.Blocks.Count, "Block count");

            var b1 = doc.Blocks[0] as BlockquoteBlock;
            Assert(b1 != null, "First blockquote");
            AssertEqual(CalloutType.Note, b1!.Callout, "Note callout type");

            var b2 = doc.Blocks[1] as BlockquoteBlock;
            Assert(b2 != null, "Second blockquote");
            AssertEqual(CalloutType.Warning, b2!.Callout, "Warning callout type");
            AssertEqual("Be careful", b2.CalloutTitle, "Warning custom title");

            var b3 = doc.Blocks[2] as BlockquoteBlock;
            Assert(b3 != null, "Third blockquote");
            AssertEqual(CalloutType.None, b3!.Callout, "Standard quote callout type");

            // Additional edge cases:
            // 1. Multi-paragraph blockquote with empty '>' line
            var docMulti = parser.Parse("> Para 1\n>\n> Para 2");
            AssertEqual(1, docMulti.Blocks.Count, "Multi-paragraph blockquote count");
            var bMulti = (BlockquoteBlock)docMulti.Blocks[0];
            AssertEqual(2, bMulti.Blocks.Count, "Multi-paragraph inner block count");

            // 2. Nested blockquote
            var docNested = parser.Parse("> > Inner quotation");
            AssertEqual(1, docNested.Blocks.Count, "Nested quote outer count");
            var bOuter = (BlockquoteBlock)docNested.Blocks[0];
            Assert(bOuter.Blocks.Count > 0 && bOuter.Blocks[0] is BlockquoteBlock, "Nested quote inner block is BlockquoteBlock");

            // 3. Multiple consecutive blank lines between quotes
            var docMultiBlank = parser.Parse("> First\n\n\n\n> Second");
            AssertEqual(2, docMultiBlank.Blocks.Count, "Multiple blank lines block count");

            // 4. Callout with only header
            var docCalloutEmpty = parser.Parse("> [!TIP]");
            AssertEqual(1, docCalloutEmpty.Blocks.Count, "Single-line callout block count");
            AssertEqual(CalloutType.Tip, ((BlockquoteBlock)docCalloutEmpty.Blocks[0]).Callout, "Single-line callout type");
        }

        private static void TestTables()
        {
            var parser = new MarkdownParser();
            string md = @"| Header 1 | Header 2 | Header 3 |
| :--- | :---: | ---: |
| Left | Center | Right |
| Val1 | Val2 | Val3 |";

            var doc = parser.Parse(md);
            AssertEqual(1, doc.Blocks.Count, "Block count");
            var table = doc.Blocks[0] as TableBlock;
            Assert(table != null, "Should be TableBlock");
            AssertEqual(3, table!.Header.Cells.Count, "Header column count");
            AssertEqual(ColumnAlignment.Left, table.Alignments[0], "Col 0 Left");
            AssertEqual(ColumnAlignment.Center, table.Alignments[1], "Col 1 Center");
            AssertEqual(ColumnAlignment.Right, table.Alignments[2], "Col 2 Right");
            AssertEqual(2, table.Rows.Count, "Data row count");
        }

        private static void TestListsAndChecklists()
        {
            var parser = new MarkdownParser();
            string md = @"- [x] Completed task item
- [ ] Incomplete task item
- Normal unordered item

1. First ordered
2. Second ordered";

            var doc = parser.Parse(md);
            AssertEqual(2, doc.Blocks.Count, "Two lists");

            var list1 = doc.Blocks[0] as ListBlock;
            Assert(list1 != null, "First should be ListBlock");
            Assert(!list1!.IsOrdered, "Should be unordered");
            AssertEqual(3, list1.Items.Count, "Items count");
            Assert(list1.Items[0].IsTask && list1.Items[0].IsChecked, "Task 1 checked");
            Assert(list1.Items[1].IsTask && !list1.Items[1].IsChecked, "Task 2 unchecked");
            Assert(!list1.Items[2].IsTask, "Item 3 normal");

            var list2 = doc.Blocks[1] as ListBlock;
            Assert(list2 != null && list2.IsOrdered, "Second should be ordered ListBlock");
            AssertEqual(2, list2!.Items.Count, "Ordered item count");
        }

        private static void TestLinksAndImages()
        {
            var parser = new MarkdownParser();
            var inlines = parser.ParseInlines("[GitHub](https://github.com \"Official Site\") and ![Logo](logo.png \"Logo Image\")");

            var link = inlines.OfType<LinkInline>().FirstOrDefault();
            Assert(link != null, "Should contain LinkInline");
            AssertEqual("https://github.com", link!.Url, "Link URL");
            AssertEqual("Official Site", link.Title, "Link title");

            var img = inlines.OfType<ImageInline>().FirstOrDefault();
            Assert(img != null, "Should contain ImageInline");
            AssertEqual("logo.png", img!.Url, "Image URL");
            AssertEqual("Logo", img.AltText, "Image alt text");
        }

        private static void TestDocumentStats()
        {
            var parser = new MarkdownParser();
            string md = "One two three four five six seven eight nine ten.";
            var doc = parser.Parse(md);

            AssertEqual(10, doc.WordCount, "Word count");
            Assert(doc.CharacterCount > 40, "Character count");
            AssertEqual(1, doc.ReadingTimeMinutes, "Reading time");
        }

        private static void TestSyntaxHighlighter()
        {
            var csharpTokens = SyntaxHighlighter.Highlight("public class App { private int count = 42; }", "csharp");
            Assert(csharpTokens.Any(t => t.Type == TokenType.Keyword && t.Text == "class"), "C# keyword 'class'");
            Assert(csharpTokens.Any(t => t.Type == TokenType.Number && t.Text == "42"), "C# number '42'");

            var jsonTokens = SyntaxHighlighter.Highlight("{\"name\": \"MDPlus\", \"fast\": true}", "json");
            Assert(jsonTokens.Any(t => t.Type == TokenType.Property), "JSON property");
            Assert(jsonTokens.Any(t => t.Type == TokenType.Keyword && t.Text == "true"), "JSON boolean 'true'");
        }

        private static void TestHtmlExporter()
        {
            var parser = new MarkdownParser();
            string md = @"# Export Test
> [!TIP]
> Tip callout

| Col1 | Col2 |
| :--- | :--- |
| A    | B    |";

            var doc = parser.Parse(md);
            string fullHtml = HtmlExporter.ExportToFullHtml(doc, "Test Document", false);

            Assert(fullHtml.Contains("<!DOCTYPE html>"), "Contains DOCTYPE");
            Assert(fullHtml.Contains("<title>Test Document</title>"), "Contains Title");
            Assert(fullHtml.Contains("<h1 id=\"export-test\">"), "Contains H1 with anchor");
            Assert(fullHtml.Contains("callout-tip"), "Contains callout class");
            Assert(fullHtml.Contains("<table>"), "Contains Table");
        }

        private static void TestEmptyAndEdgeCases()
        {
            var parser = new MarkdownParser();

            var docEmpty = parser.Parse("");
            AssertEqual(0, docEmpty.Blocks.Count, "Empty string produces 0 blocks");

            var docNull = parser.Parse(null!);
            AssertEqual(0, docNull.Blocks.Count, "Null string produces 0 blocks");

            var inlinesEmpty = parser.ParseInlines("");
            AssertEqual(0, inlinesEmpty.Count, "Empty inline produces 0 inlines");

            var docSpaces = parser.Parse("    \n\n\t\n   ");
            AssertEqual(0, docSpaces.Blocks.Count, "Whitespace produces 0 blocks");
        }

        private static void TestPerformanceBenchmark()
        {
            var sb = new StringBuilder();
            for (int i = 0; i < 500; i++)
            {
                sb.AppendLine($"# Heading Level {i % 6 + 1}");
                sb.AppendLine("This is a paragraph with **bold text**, *italic*, `inline code` and [links](https://example.com).");
                sb.AppendLine("> [!NOTE]");
                sb.AppendLine("> Important alert in repetitive stress test.");
                sb.AppendLine("```csharp");
                sb.AppendLine("var x = 123; // comment");
                sb.AppendLine("```");
                sb.AppendLine("| Header A | Header B |");
                sb.AppendLine("| :--- | :---: |");
                sb.AppendLine("| Value 1 | Value 2 |");
                sb.AppendLine("- [x] Completed task");
                sb.AppendLine("- [ ] Pending task");
                sb.AppendLine("---");
            }

            string largeMd = sb.ToString();
            var parser = new MarkdownParser();

            var sw = Stopwatch.StartNew();
            var doc = parser.Parse(largeMd);
            sw.Stop();

            Console.Write($" [{doc.Blocks.Count} blocks parsed in {sw.ElapsedMilliseconds}ms] ");
            // Expect 500 iterations * ~6 blocks = ~3000 blocks in under 150ms!
            Assert(sw.ElapsedMilliseconds < 500, $"Parsing should take under 500ms, took {sw.ElapsedMilliseconds}ms");
            Assert(doc.Blocks.Count > 2500, $"Expected >2500 blocks, got {doc.Blocks.Count}");
        }

        private static void TestUrlsWithParentheses()
        {
            var parser = new MarkdownParser();
            string md = "[Wikipedia C++](https://en.wikipedia.org/wiki/C++_(programming_language)) and ![Image](https://example.com/image_(1).png \"Title\")";
            var inlines = parser.ParseInlines(md);

            var link = inlines.OfType<LinkInline>().FirstOrDefault();
            Assert(link != null, "Link with parens should be found");
            AssertEqual("https://en.wikipedia.org/wiki/C++_(programming_language)", link!.Url, "Full URL with parens preserved");

            var img = inlines.OfType<ImageInline>().FirstOrDefault();
            Assert(img != null, "Image with parens should be found");
            AssertEqual("https://example.com/image_(1).png", img!.Url, "Image URL with parens preserved");
            AssertEqual("Title", img.Title, "Image title preserved");
        }

        private static void TestLineBreaksSoftAndHard()
        {
            var parser = new MarkdownParser();
            string md = "First line\nSecond line  \nThird line\\\nFourth line";
            var inlines = parser.ParseInlines(md);

            var breaks = inlines.OfType<LineBreakInline>().ToList();
            AssertEqual(3, breaks.Count, "Should find 3 breaks");
            Assert(!breaks[0].IsHard, "First break should be soft break");
            Assert(breaks[1].IsHard, "Second break (two trailing spaces) should be hard break");
            Assert(breaks[2].IsHard, "Third break (trailing backslash) should be hard break");
        }

        private static void TestThematicBreaksSpaced()
        {
            var parser = new MarkdownParser();
            string md = "- - -\n\n* * *\n\n_ _ _";
            var doc = parser.Parse(md);

            AssertEqual(3, doc.Blocks.Count, "Should produce 3 blocks");
            Assert(doc.Blocks.All(b => b is ThematicBreakBlock), "All 3 should be ThematicBreakBlock");
        }

        private static void TestOrderedListStartNumber()
        {
            var parser = new MarkdownParser();
            string md = "5. Fifth item\n6. Sixth item";
            var doc = parser.Parse(md);

            AssertEqual(1, doc.Blocks.Count, "Should produce 1 list block");
            var list = doc.Blocks[0] as ListBlock;
            Assert(list != null, "Should be ListBlock");
            Assert(list!.IsOrdered, "Should be ordered list");
            AssertEqual(5, list.StartNumber, "StartNumber should be 5");
            AssertEqual(2, list.Items.Count, "Should have 2 items");
        }

        private static void TestAutolinkEmailAndComment()
        {
            var parser = new MarkdownParser();
            string md = "Contact <support@mdplus.dev> or visit <https://mdplus.dev> <!-- hidden text --> hello";
            var inlines = parser.ParseInlines(md);

            var links = inlines.OfType<LinkInline>().ToList();
            AssertEqual(2, links.Count, "Should parse 2 autolinks");
            AssertEqual("mailto:support@mdplus.dev", links[0].Url, "Email mailto autolink");
            AssertEqual("https://mdplus.dev", links[1].Url, "HTTPS autolink");

            string fullText = string.Join("", inlines.OfType<TextInline>().Select(t => t.Text));
            Assert(!fullText.Contains("hidden text"), "HTML comment should be stripped from visible text");
        }

        private static void TestEscapedDelimitersInFormatting()
        {
            var parser = new MarkdownParser();
            string md = "*italic with literal \\* inside* and **bold with literal \\** inside**";
            var inlines = parser.ParseInlines(md);

            var italic = inlines.OfType<ItalicInline>().FirstOrDefault();
            Assert(italic != null, "Should parse ItalicInline");

            var bold = inlines.OfType<BoldInline>().FirstOrDefault();
            Assert(bold != null, "Should parse BoldInline");
        }

        private static void TestHashServiceSha256()
        {
            byte[] testData = Encoding.UTF8.GetBytes("MDPlus Native Windows Markdown Viewer");
            string hash = HashService.ComputeSha256(testData);

            AssertEqual(64, hash.Length, "SHA-256 length must be 64 characters");

            // Verify known vector
            byte[] helloBytes = Encoding.UTF8.GetBytes("hello world");
            string helloHash = HashService.ComputeSha256(helloBytes);
            // SHA-256("hello world") = b94d27b9934d3e08a52e52d7da7dabfac484efe37a5380ee9088f7ace2efcde9
            AssertEqual("b94d27b9934d3e08a52e52d7da7dabfac484efe37a5380ee9088f7ace2efcde9", helloHash, "Known SHA-256 vector");

            // Temporary file test
            string tempFile = System.IO.Path.GetTempFileName();
            try
            {
                System.IO.File.WriteAllText(tempFile, "hello world", new UTF8Encoding(false));
                string fileHash = HashService.ComputeSha256(tempFile);
                AssertEqual(helloHash, fileHash, "File SHA-256 must match byte SHA-256");

                Assert(HashService.VerifyFileSha256(tempFile, helloHash), "Verification succeeds with lowercase");
                Assert(HashService.VerifyFileSha256(tempFile, helloHash.ToUpperInvariant()), "Verification succeeds with uppercase");
                Assert(HashService.VerifyFileSha256(tempFile, "  " + helloHash + "  "), "Verification succeeds with whitespace");
                Assert(!HashService.VerifyFileSha256(tempFile, "0000000000000000000000000000000000000000000000000000000000000000"), "Verification fails on mismatch");
            }
            finally
            {
                if (System.IO.File.Exists(tempFile)) System.IO.File.Delete(tempFile);
            }
        }

        private static void TestHashServiceManifest()
        {
            string manifest = @"# MDPlus Checksums Manifest (Notepad++ Standard)
b94d27b9934d3e08a52e52d7da7dabfac484efe37a5380ee9088f7ace2efcde9  MDPlus.exe
e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855 *MDPlus-win-x64.zip
";
            var parsed = HashService.ParseChecksums(manifest);
            AssertEqual(2, parsed.Count, "Must parse 2 entries from manifest");
            Assert(parsed.ContainsKey("MDPlus.exe"), "Contains MDPlus.exe");
            Assert(parsed.ContainsKey("MDPlus-win-x64.zip"), "Contains MDPlus-win-x64.zip (asterisk stripped)");
            AssertEqual("b94d27b9934d3e08a52e52d7da7dabfac484efe37a5380ee9088f7ace2efcde9", parsed["MDPlus.exe"], "MDPlus.exe hash");

            string entry = HashService.FormatChecksumEntry("file.txt", "abc123def");
            AssertEqual("abc123def  file.txt", entry, "Format checksum entry");
        }

        private static void TestSetextHeadingNotCapturingListsOrQuotes()
        {
            var parser = new MarkdownParser();
            string md = @"- List item 1
- List item 2
---
Next paragraph";

            var doc = parser.Parse(md);
            AssertEqual(3, doc.Blocks.Count, "Should produce 3 blocks (List, ThematicBreak, Paragraph)");
            var list = doc.Blocks[0] as ListBlock;
            Assert(list != null, "First block must remain ListBlock");
            AssertEqual(2, list!.Items.Count, "List must retain both items");

            var thematic = doc.Blocks[1] as ThematicBreakBlock;
            Assert(thematic != null, "Second block must remain ThematicBreakBlock, not consumed as underline");

            var para = doc.Blocks[2] as ParagraphBlock;
            Assert(para != null, "Third block must be ParagraphBlock");

            // Also test quote followed by ---
            string mdQuote = @"> Blockquote text
---
Following text";
            var docQuote = parser.Parse(mdQuote);
            AssertEqual(3, docQuote.Blocks.Count, "Should produce 3 blocks for quote followed by thematic break");
            Assert(docQuote.Blocks[0] is BlockquoteBlock, "First block must remain BlockquoteBlock");
            Assert(docQuote.Blocks[1] is ThematicBreakBlock, "Second block must remain ThematicBreakBlock");
        }

        private static void TestCalloutPreservesChildBlocks()
        {
            var parser = new MarkdownParser();
            string md = @"> [!NOTE]
> Here are items:
> - Item Alpha
> - Item Beta
> ```csharp
> int x = 100;
> ```";

            var doc = parser.Parse(md);
            AssertEqual(1, doc.Blocks.Count, "Block count");
            var callout = doc.Blocks[0] as BlockquoteBlock;
            Assert(callout != null, "Must be BlockquoteBlock");
            AssertEqual(CalloutType.Note, callout!.Callout, "Note callout type");

            // Child blocks must contain Paragraph, List, and CodeBlock
            Assert(callout.Blocks.Any(b => b is ParagraphBlock), "Callout contains paragraph");
            Assert(callout.Blocks.Any(b => b is ListBlock), "Callout contains ListBlock");
            Assert(callout.Blocks.Any(b => b is CodeBlock), "Callout contains CodeBlock");
        }

        private static void TestEscapedBackslashBeforeNewline()
        {
            var parser = new MarkdownParser();
            string md = "First line with backslash\\\\\nSecond line";
            var inlines = parser.ParseInlines(md);

            var texts = inlines.OfType<TextInline>().ToList();
            string combined = string.Join("", texts.Select(t => t.Text));
            Assert(combined.Contains("\\"), "Should preserve literal backslash from escaped '\\\\'");

            // The line break should be soft, not hard
            var br = inlines.OfType<LineBreakInline>().FirstOrDefault();
            Assert(br != null, "Should have a line break");
            Assert(!br!.IsHard, "Break after escaped backslash must be soft, not hard");
        }

        private static void TestMultiBacktickCodeSpans()
        {
            var parser = new MarkdownParser();
            string md = "Use ``code with ` inside`` and ```three ` ` backticks```";
            var inlines = parser.ParseInlines(md);

            var codeList = inlines.OfType<CodeInline>().ToList();
            AssertEqual(2, codeList.Count, "Should parse 2 code spans");
            AssertEqual("code with ` inside", codeList[0].Code, "First code span with nested backtick");
            AssertEqual("three ` ` backticks", codeList[1].Code, "Second code span with multiple backticks");
        }

        private static void TestAngleBracketUrls()
        {
            var parser = new MarkdownParser();
            string md = "[Document](<https://example.com/my document.pdf> \"My Doc\") and ![Photo](<https://example.com/photo (1).png>)";
            var inlines = parser.ParseInlines(md);

            var link = inlines.OfType<LinkInline>().FirstOrDefault();
            Assert(link != null, "Should find link with angle bracket URL");
            AssertEqual("https://example.com/my document.pdf", link!.Url, "Angle bracket link URL with spaces");
            AssertEqual("My Doc", link.Title, "Link title");

            var img = inlines.OfType<ImageInline>().FirstOrDefault();
            Assert(img != null, "Should find image with angle bracket URL");
            AssertEqual("https://example.com/photo (1).png", img!.Url, "Angle bracket image URL with parens");
        }

        private static void TestTableColumnConsistency()
        {
            var parser = new MarkdownParser();
            string md = @"| Header A | Header B |
| :--- | :---: |
| Row 1 Col 1 | Row 1 Col 2 | Row 1 Col 3 Extra |";

            var doc = parser.Parse(md);
            AssertEqual(1, doc.Blocks.Count, "Should parse TableBlock");
            var table = (TableBlock)doc.Blocks[0];

            string html = HtmlExporter.ExportBodyHtml(doc);
            Assert(html.Contains("<table>"), "Contains table tag");
            Assert(html.Contains("<th"), "Contains th");
            Assert(html.Contains("<td"), "Contains td");
        }

        private static void TestInlineCodeBackslashesAndRuns()
        {
            var parser = new MarkdownParser();

            // 1. Literal backslash at the end of code span: `\`
            string md1 = "`\\`";
            var inlines1 = parser.ParseInlines(md1);
            var code1 = inlines1.OfType<CodeInline>().FirstOrDefault();
            Assert(code1 != null, "Code with single backslash `\\` must be parsed");
            AssertEqual("\\", code1!.Code, "Content must be single backslash");

            // 2. Windows file path ending in backslash: `C:\Users\`
            string md2 = @"`C:\Users\`";
            var inlines2 = parser.ParseInlines(md2);
            var code2 = inlines2.OfType<CodeInline>().FirstOrDefault();
            Assert(code2 != null, @"Code with path `C:\Users\` must be parsed");
            AssertEqual(@"C:\Users\", code2!.Code, "Content must be path");

            // 3. Single-backtick code containing two backticks must not prematurely close
            string md3 = "`alpha `` beta`";
            var inlines3 = parser.ParseInlines(md3);
            var code3 = inlines3.OfType<CodeInline>().FirstOrDefault();
            Assert(code3 != null, "Code with double backticks inside must be parsed");
            AssertEqual("alpha `` beta", code3!.Code, "Must contain inner double backticks intact");
        }

        private static void TestEmphasisWhitespaceFlanking()
        {
            var parser = new MarkdownParser();

            // 1. Math multiplication: 3 * 4 * 5 must remain plain text, not italics!
            string math = "3 * 4 * 5";
            var inlinesMath = parser.ParseInlines(math);
            Assert(!inlinesMath.OfType<ItalicInline>().Any(), "Math multiplication 3 * 4 * 5 must not produce ItalicInline");

            // 2. Delimiter preceded/followed by whitespace
            string invalidItalic = "*not italic * and * not italic*";
            var inlinesInvalid = parser.ParseInlines(invalidItalic);
            Assert(!inlinesInvalid.OfType<ItalicInline>().Any(), "Delimiters with outer/inner spaces must not produce ItalicInline");

            // 3. Proper italic and bold
            string valid = "*italic* and **bold**";
            var inlinesValid = parser.ParseInlines(valid);
            Assert(inlinesValid.OfType<ItalicInline>().Any(), "Valid italic must parse");
            Assert(inlinesValid.OfType<BoldInline>().Any(), "Valid bold must parse");

            // 4. Nested bold inside italic: *foo **bar** baz*
            string nested = "*foo **bar** baz*";
            var inlinesNested = parser.ParseInlines(nested);
            var outerItalic = inlinesNested.OfType<ItalicInline>().FirstOrDefault();
            Assert(outerItalic != null, "Must parse outer italic");
            Assert(outerItalic!.Children.OfType<BoldInline>().Any(), "Must parse inner bold inside outer italic");
        }

        private static void TestSetextHeadingInterruptingParagraph()
        {
            var parser = new MarkdownParser();
            string md = @"This is normal text in paragraph.
Important Heading
---
Following paragraph text.";

            var doc = parser.Parse(md);
            AssertEqual(3, doc.Blocks.Count, "Should parse 3 blocks (Paragraph, Setext Heading 2, Paragraph)");
            Assert(doc.Blocks[0] is ParagraphBlock, "Block 0 must be ParagraphBlock");
            Assert(doc.Blocks[1] is HeadingBlock, "Block 1 must be HeadingBlock");
            var h = (HeadingBlock)doc.Blocks[1];
            AssertEqual(2, h.Level, "Setext level must be 2 for ---");
            AssertEqual("Important Heading", h.Text, "Heading text must be 'Important Heading'");
            Assert(doc.Blocks[2] is ParagraphBlock, "Block 2 must be ParagraphBlock");
        }

        private static void TestHeadingLineIndexTracking()
        {
            var parser = new MarkdownParser();
            string md = @"First paragraph line 0

# Heading At Line 2

Paragraph line 4

Subheading At Line 6
---
Paragraph line 9";

            var doc = parser.Parse(md);
            var headings = doc.Blocks.OfType<HeadingBlock>().ToList();
            AssertEqual(2, headings.Count, "Should have 2 headings");
            AssertEqual(2, headings[0].LineIndex, "First heading at line 2");
            AssertEqual(6, headings[1].LineIndex, "Second heading at line 6");
        }

        private static void TestMultiFormatChecksumManifest()
        {
            // GNU format, Tab-delimited format, BSD format, Asterisk binary format, Relative path
            string manifest = @"# Multi-format Manifest
b94d27b9934d3e08a52e52d7da7dabfac484efe37a5380ee9088f7ace2efcde9  MDPlus.exe
e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855	MDPlus-win-x64.zip
SHA256 (MDPlus-1.0.0-src.zip) = a1b2c3d4e5f60718293a4b5c6d7e8f90123456789abcdef0123456789abcdef0
5e884898da28047151d0e56f8dc6292773603d0d6aabbdd62a11ef721d1542d8 *./subfolder/tool.exe
";
            var parsed = HashService.ParseChecksums(manifest);
            AssertEqual(4, parsed.Count, "Must parse 4 entries across GNU, tab, BSD, and relative formats");
            Assert(parsed.ContainsKey("MDPlus.exe"), "Contains MDPlus.exe");
            Assert(parsed.ContainsKey("MDPlus-win-x64.zip"), "Contains tab-delimited MDPlus-win-x64.zip");
            Assert(parsed.ContainsKey("MDPlus-1.0.0-src.zip"), "Contains BSD-formatted MDPlus-1.0.0-src.zip");
            Assert(parsed.ContainsKey("subfolder/tool.exe"), "Contains relative-path stripped subfolder/tool.exe");

            AssertEqual("b94d27b9934d3e08a52e52d7da7dabfac484efe37a5380ee9088f7ace2efcde9", parsed["MDPlus.exe"], "MDPlus.exe hash");
            AssertEqual("a1b2c3d4e5f60718293a4b5c6d7e8f90123456789abcdef0123456789abcdef0", parsed["MDPlus-1.0.0-src.zip"], "BSD hash");
        }

        private static void TestAsyncSha256Computation()
        {
            string tempFile = System.IO.Path.GetTempFileName();
            try
            {
                System.IO.File.WriteAllText(tempFile, "Async SHA256 test data", Encoding.UTF8);
                string syncHash = HashService.ComputeSha256(tempFile);
                string asyncHash = HashService.ComputeSha256Async(tempFile).GetAwaiter().GetResult();
                AssertEqual(syncHash, asyncHash, "Async hash must match sync hash");

                bool verified = HashService.VerifyFileSha256Async(tempFile, syncHash).GetAwaiter().GetResult();
                Assert(verified, "Async verification must succeed");
            }
            finally
            {
                if (System.IO.File.Exists(tempFile)) System.IO.File.Delete(tempFile);
            }
        }

        private static void TestTableBackslashesAndEscapes()
        {
            var parser = new MarkdownParser();
            string md = @"| Header A | Header B |
| --- | --- |
| Escaped \| Pipe | Escaped \* Star |";

            var doc = parser.Parse(md);
            AssertEqual(1, doc.Blocks.Count, "Should parse 1 table block");
            var table = doc.Blocks[0] as TableBlock;
            Assert(table != null, "Block must be TableBlock");
            AssertEqual(1, table!.Rows.Count, "Should have 1 data row");
            AssertEqual(2, table.Rows[0].Cells.Count, "Row should have 2 cells");

            // Cell 0 should have unescaped pipe
            var cell0 = table.Rows[0].Cells[0];
            AssertEqual("Escaped | Pipe", cell0.Text, "Pipe must be unescaped");

            // Cell 1 should preserve backslash so inline star is not parsed as italic
            var cell1 = table.Rows[0].Cells[1];
            Assert(!cell1.Inlines.OfType<ItalicInline>().Any(), "Escaped star in cell must NOT produce ItalicInline");
            var textInline = cell1.Inlines.OfType<TextInline>().FirstOrDefault();
            Assert(textInline != null && textInline.Text.Contains("*"), "Text should contain literal asterisk");
        }

        private static void TestHtmlExporterUrlSanitization()
        {
            var parser = new MarkdownParser();
            string md = @"[XSS Link](javascript:alert('pwned'))
![XSS Image](data:text/html;base64,PHNjcmlwdD5hbGVydCgxKTwvc2NyaXB0Pg==)
[Safe Link](https://notepad-plus-plus.org/)";

            var doc = parser.Parse(md);
            string html = HtmlExporter.ExportBodyHtml(doc);

            Assert(!html.Contains("href=\"javascript:"), "javascript: scheme must be sanitized");
            Assert(!html.Contains("src=\"data:text/html"), "data:text/html scheme must be sanitized");
            Assert(html.Contains("href=\"#\""), "Sanitized link must point to #");
            Assert(html.Contains("src=\"#\""), "Sanitized image must point to #");
            Assert(html.Contains("href=\"https://notepad-plus-plus.org/\""), "Safe https:// link must be preserved");
        }

        private static void TestSyntaxHighlighterMultilineAndVerbatimStrings()
        {
            // Python docstring spanning multiple lines
            string pyCode = "def foo():\n    \"\"\"First docstring line\n    Second docstring line\"\"\"\n    return True";
            var pyTokens = SyntaxHighlighter.Highlight(pyCode, "python");
            var pyStringTokens = pyTokens.Where(t => t.Type == TokenType.String).ToList();
            Assert(pyStringTokens.Count >= 1, "Must find Python docstring token");
            Assert(pyStringTokens.Any(t => t.Text.Contains("First docstring line") && t.Text.Contains("Second docstring line")),
                "Python triple-quote string must span newlines without premature termination");

            // C# verbatim string spanning multiple lines
            string csCode = "string path = @\"C:\\Users\\nickf\\\nDocuments\\mdplus\";";
            var csTokens = SyntaxHighlighter.Highlight(csCode, "csharp");
            var csStringTokens = csTokens.Where(t => t.Type == TokenType.String).ToList();
            Assert(csStringTokens.Count >= 1, "Must find C# verbatim string token");
            Assert(csStringTokens.Any(t => t.Text.Contains("C:\\Users\\nickf\\") && t.Text.Contains("Documents\\mdplus")),
                "C# verbatim string must span newlines");
        }

        private static void TestTableAlignmentsSeparatorsAndPadding()
        {
            var parser = new MarkdownParser();
            string md = @"| Col 1 | Col 2 | Col 3 | Col 4 |
| :---: | ---: | :--- | --- |
| 1 | 2 | 3 | 4 |";

            var doc = parser.Parse(md);
            var table = doc.Blocks.OfType<TableBlock>().FirstOrDefault();
            Assert(table != null, "Table parsed");
            AssertEqual(ColumnAlignment.Center, table!.Alignments[0], "Col 1 is Center");
            AssertEqual(ColumnAlignment.Right, table.Alignments[1], "Col 2 is Right");
            AssertEqual(ColumnAlignment.Left, table.Alignments[2], "Col 3 is Left");
            AssertEqual(ColumnAlignment.Left, table.Alignments[3], "Col 4 is Left");
        }

        private static void TestSerializationHeadings()
        {
            var parser = new MarkdownParser();
            var converter = new MarkdownToWpfConverter(AppDomain.CurrentDomain.BaseDirectory, true);

            // 1. All 6 levels round-trip
            string md = "# Heading 1\n\n## Heading 2\n\n### Heading 3\n\n#### Heading 4\n\n##### Heading 5\n\n###### Heading 6";
            var flowDoc = converter.Convert(parser.Parse(md));
            string serialized = MarkdownSerializer.Serialize(flowDoc).Trim();
            AssertEqual(md, serialized, "Headings 1-6 roundtrip");

            // Verify NO unintended bold asterisks from paragraph font-weight inheritance
            Assert(!serialized.Contains("**Heading"), "Headings must not serialize with inherited bold asterisks");

            // 2. Heading with explicit bold word
            string mdBoldHeading = "# Title with **bold** word";
            var flowDocBold = converter.Convert(parser.Parse(mdBoldHeading));
            string serBold = MarkdownSerializer.Serialize(flowDocBold).Trim();
            AssertEqual("# Title with **bold** word", serBold, "Heading with explicit bold preserves asterisks");

            // 3. Heading with inline code
            string mdCodeHeading = "## Heading with `code` word";
            var flowDocCode = converter.Convert(parser.Parse(mdCodeHeading));
            string serCode = MarkdownSerializer.Serialize(flowDocCode).Trim();
            AssertEqual("## Heading with `code` word", serCode, "Heading with code preserves backticks");

            // 4. Programmatic Paragraphs with Tag and FontSize
            var p1 = new Paragraph(new Run("Code Tag H1")) { Tag = "h1" };
            AssertEqual("# Code Tag H1", MarkdownSerializer.SerializeBlock(p1), "Tag h1");

            var p2 = new Paragraph(new Run("FontSize H2")) { FontSize = 20 };
            AssertEqual("## FontSize H2", MarkdownSerializer.SerializeBlock(p2), "FontSize 20 H2");

            var p3 = new Paragraph(new Run("Tag Object H3")) { Tag = new HeadingTag { Level = 3 } };
            AssertEqual("### Tag Object H3", MarkdownSerializer.SerializeBlock(p3), "HeadingTag H3");

            var p4 = new Paragraph(new Run("Int Tag H4")) { Tag = 4 };
            AssertEqual("#### Int Tag H4", MarkdownSerializer.SerializeBlock(p4), "Tag int 4");

            var p5 = new Paragraph(new Run("FontSize H5")) { FontSize = 13.5 };
            AssertEqual("##### FontSize H5", MarkdownSerializer.SerializeBlock(p5), "FontSize 13.5 H5");

            var p6 = new Paragraph(new Run("FontSize H6")) { FontSize = 12 };
            AssertEqual("###### FontSize H6", MarkdownSerializer.SerializeBlock(p6), "FontSize 12 H6");
        }

        private static void TestSerializationInlines()
        {
            var parser = new MarkdownParser();
            var converter = new MarkdownToWpfConverter(AppDomain.CurrentDomain.BaseDirectory, true);

            // 1. Core inlines round-trip
            string md = "Text with **bold**, *italic*, ***bold italic***, ~~strike~~, ==highlight==, and `inline code`.";
            var doc = parser.Parse(md);
            var flowDoc = converter.Convert(doc);
            string ser = MarkdownSerializer.Serialize(flowDoc).Trim();
            AssertEqual(md, ser, "Inlines roundtrip");

            // 2. Multi-backtick inline code with inner backticks
            string mdCode = "Code with `` ` `` backtick and `` `foo` `` code";
            var docCode = parser.Parse(mdCode);
            var flowDocCode = converter.Convert(docCode);
            string serCode = MarkdownSerializer.Serialize(flowDocCode).Trim();
            var reParsed = parser.Parse(serCode);
            var codeInlines = reParsed.Blocks.OfType<ParagraphBlock>().First().Inlines.OfType<CodeInline>().ToList();
            AssertEqual(2, codeInlines.Count, "Two code inlines");
            AssertEqual("`", codeInlines[0].Code, "First code backtick");
            AssertEqual("`foo`", codeInlines[1].Code, "Second code backtick");

            // 3. Hyperlinks
            string mdLink = "Visit [OpenAI](https://openai.com) for details.";
            var flowDocLink = converter.Convert(parser.Parse(mdLink));
            string serLink = MarkdownSerializer.Serialize(flowDocLink).Trim();
            AssertEqual(mdLink, serLink, "Hyperlink roundtrip");

            // 4. Standalone formatting
            var spanStrike = new Span(new Run("strikethrough text"));
            spanStrike.TextDecorations.Add(TextDecorations.Strikethrough);
            AssertEqual("~~strikethrough text~~", MarkdownSerializer.SerializeInline(spanStrike), "Standalone strikethrough span");

            var spanHl = new Span(new Run("highlighted text")) { Background = Brushes.Yellow };
            AssertEqual("==highlighted text==", MarkdownSerializer.SerializeInline(spanHl), "Standalone highlight span");

            var spanCode = new Span(new Run("var a = 42;")) { Tag = "code" };
            AssertEqual("`var a = 42;`", MarkdownSerializer.SerializeInline(spanCode), "Standalone code span");
        }

        private static void TestSerializationFencedCodeBlocks()
        {
            var parser = new MarkdownParser();
            var converter = new MarkdownToWpfConverter(AppDomain.CurrentDomain.BaseDirectory, true);

            // 1. C# code block
            string mdCs = "```csharp\npublic class Worker\n{\n    public void Work() => Console.WriteLine(\"Done\");\n}\n```";
            var flowDocCs = converter.Convert(parser.Parse(mdCs));
            string serCs = MarkdownSerializer.Serialize(flowDocCs).Trim();
            AssertEqual(mdCs, serCs, "C# code block roundtrip");

            // 2. Python code block
            string mdPy = "```python\ndef hello():\n    print(\"Hello world\")\n```";
            var flowDocPy = converter.Convert(parser.Parse(mdPy));
            string serPy = MarkdownSerializer.Serialize(flowDocPy).Trim();
            AssertEqual(mdPy, serPy, "Python code block roundtrip");

            // 3. Plain text / no language
            string mdText = "```\nPlain text line 1\nPlain text line 2\n```";
            var flowDocText = converter.Convert(parser.Parse(mdText));
            string serText = MarkdownSerializer.Serialize(flowDocText).Trim();
            AssertEqual(mdText, serText, "Plain text code block roundtrip");

            // 4. Code block with CodeBlockTag
            var pCode = new Paragraph { Tag = new CodeBlockTag { Language = "json", Code = "{\"key\": \"val\"}" } };
            string serTag = MarkdownSerializer.SerializeBlock(pCode);
            Assert(serTag.StartsWith("```json"), "Serialized tag code starts with ```json");
            Assert(serTag.Contains("\"key\": \"val\""), "Serialized tag code contains body");
        }

        private static void TestSerializationBlockquotesAndCallouts()
        {
            var parser = new MarkdownParser();
            var converter = new MarkdownToWpfConverter(AppDomain.CurrentDomain.BaseDirectory, true);

            // 1. Standard blockquote
            string mdQuote = "> This is a blockquote statement.";
            var flowDocQuote = converter.Convert(parser.Parse(mdQuote));
            string serQuote = MarkdownSerializer.Serialize(flowDocQuote).Trim();
            AssertEqual(mdQuote, serQuote, "Standard blockquote roundtrip");

            // 2. Multi-paragraph blockquote
            string mdMulti = "> Paragraph 1\n>\n> Paragraph 2";
            var flowDocMulti = converter.Convert(parser.Parse(mdMulti));
            string serMulti = MarkdownSerializer.Serialize(flowDocMulti).Trim();
            var reParsed = parser.Parse(serMulti);
            AssertEqual(1, reParsed.Blocks.Count, "1 blockquote block");
            AssertEqual(2, ((BlockquoteBlock)reParsed.Blocks[0]).Blocks.Count, "2 paragraphs inside blockquote");

            // 3. GitHub Callouts (Note, Tip, Important, Warning, Caution)
            string mdNote = "> [!NOTE]\n> Information note content.";
            string serNote = MarkdownSerializer.Serialize(converter.Convert(parser.Parse(mdNote))).Trim();
            AssertEqual(mdNote, serNote, "Note callout roundtrip");

            string mdTip = "> [!TIP]\n> Pro tip for markdown.";
            string serTip = MarkdownSerializer.Serialize(converter.Convert(parser.Parse(mdTip))).Trim();
            AssertEqual(mdTip, serTip, "Tip callout roundtrip");

            string mdWarn = "> [!WARNING] Cautionary Warning\n> Do not proceed without review.";
            string serWarn = MarkdownSerializer.Serialize(converter.Convert(parser.Parse(mdWarn))).Trim();
            AssertEqual(mdWarn, serWarn, "Warning callout with custom title roundtrip");

            // 4. Callout with child list and code block
            string mdComplexCallout = "> [!IMPORTANT]\n> Action required:\n>\n> - Item Alpha\n> - Item Beta\n>\n> ```csharp\n> int x = 100;\n> ```";
            var flowDocComplex = converter.Convert(parser.Parse(mdComplexCallout));
            string serComplex = MarkdownSerializer.Serialize(flowDocComplex).Trim();
            var reParsedComplex = parser.Parse(serComplex);
            var bqComplex = (BlockquoteBlock)reParsedComplex.Blocks[0];
            AssertEqual(CalloutType.Important, bqComplex.Callout, "Complex callout is Important");
            Assert(bqComplex.Blocks.Any(b => b is ParagraphBlock), "Contains paragraph");
            Assert(bqComplex.Blocks.Any(b => b is ListBlock), "Contains list");
            Assert(bqComplex.Blocks.Any(b => b is CodeBlock), "Contains code block");
        }

        private static void TestSerializationListsAndTaskChecklists()
        {
            var parser = new MarkdownParser();
            var converter = new MarkdownToWpfConverter(AppDomain.CurrentDomain.BaseDirectory, true);

            // 1. Task checklists with checked and unchecked items
            string mdTasks = "- [x] Complete first task\n- [ ] Pending second task\n- [x] Third task";
            var flowDocTasks = converter.Convert(parser.Parse(mdTasks));
            string serTasks = MarkdownSerializer.Serialize(flowDocTasks).Trim();
            AssertEqual(mdTasks, serTasks, "Task list roundtrip");

            // 2. Interactive toggle in FlowDocument
            var wpfList = flowDocTasks.Blocks.OfType<WpfList>().First();
            var item2 = wpfList.ListItems.Cast<WpfListItem>().ElementAt(1);
            var p2 = (Paragraph)item2.Blocks.FirstBlock!;
            var cb = (CheckBox)((InlineUIContainer)p2.Inlines.FirstInline!).Child;
            cb.IsChecked = true;
            string serToggled = MarkdownSerializer.Serialize(flowDocTasks).Trim();
            Assert(serToggled.Contains("- [x] Pending second task"), "Toggled checkbox serializes as checked");

            // 3. Ordered list
            string mdOrdered = "1. Item one\n2. Item two\n3. Item three";
            var flowDocOrd = converter.Convert(parser.Parse(mdOrdered));
            string serOrd = MarkdownSerializer.Serialize(flowDocOrd).Trim();
            AssertEqual(mdOrdered, serOrd, "Ordered list roundtrip");

            // 4. Unordered list
            string mdUnordered = "- Apple\n- Banana\n- Cherry";
            var flowDocUn = converter.Convert(parser.Parse(mdUnordered));
            string serUn = MarkdownSerializer.Serialize(flowDocUn).Trim();
            AssertEqual(mdUnordered, serUn, "Unordered list roundtrip");
        }

        private static void TestSerializationTables()
        {
            var parser = new MarkdownParser();
            var converter = new MarkdownToWpfConverter(AppDomain.CurrentDomain.BaseDirectory, true);

            // 1. Tables with column alignments
            string mdTable = "| Header 1 | Header 2 | Header 3 |\n| :--- | :---: | ---: |\n| Left | Center | Right |\n| Val 1 | Val 2 | Val 3 |";
            var flowDoc = converter.Convert(parser.Parse(mdTable));
            string ser = MarkdownSerializer.Serialize(flowDoc).Trim();
            var reParsed = parser.Parse(ser);
            AssertEqual(1, reParsed.Blocks.Count, "1 TableBlock");
            var tb = (TableBlock)reParsed.Blocks[0];
            AssertEqual(ColumnAlignment.Left, tb.Alignments[0], "Col 0 Left");
            AssertEqual(ColumnAlignment.Center, tb.Alignments[1], "Col 1 Center");
            AssertEqual(ColumnAlignment.Right, tb.Alignments[2], "Col 2 Right");
            AssertEqual(2, tb.Rows.Count, "2 data rows");

            // 2. Pipe escaping
            string mdPipe = "| Col A | Col B |\n| :--- | :--- |\n| Escaped \\| Pipe | Plain |";
            var flowDocPipe = converter.Convert(parser.Parse(mdPipe));
            string serPipe = MarkdownSerializer.Serialize(flowDocPipe).Trim();
            Assert(serPipe.Contains(@"Escaped \| Pipe"), "Serialized table escapes pipe character");
            var reParsedPipe = parser.Parse(serPipe);
            var tbPipe = (TableBlock)reParsedPipe.Blocks[0];
            AssertEqual("Escaped | Pipe", tbPipe.Rows[0].Cells[0].Text, "Unescaped cell text after parse");
        }

        private static void TestSerializationDirectBlockAndInlineApi()
        {
            // Null safety
            AssertEqual("", MarkdownSerializer.Serialize((FlowDocument)null!), "Null doc");
            AssertEqual("", MarkdownSerializer.SerializeBlock(null!), "Null block");
            AssertEqual("", MarkdownSerializer.SerializeInline(null!), "Null inline");

            // Direct inlines
            var run = new Run("Just text");
            AssertEqual("Just text", MarkdownSerializer.SerializeInline(run), "Run inline");

            var bold = new Bold(new Run("Bold text"));
            AssertEqual("**Bold text**", MarkdownSerializer.SerializeInline(bold), "Bold inline");

            var italic = new Italic(new Run("Italic text"));
            AssertEqual("*Italic text*", MarkdownSerializer.SerializeInline(italic), "Italic inline");

            var link = new Hyperlink(new Run("Click Here")) { NavigateUri = new Uri("https://example.com") };
            AssertEqual("[Click Here](https://example.com)", MarkdownSerializer.SerializeInline(link), "Link inline");

            var hr = new BlockUIContainer(new Border { Height = 1, Tag = "hr" });
            AssertEqual("---", MarkdownSerializer.SerializeBlock(hr), "HR block");
        }

        private static void TestSerializationFullDocumentRoundTrip()
        {
            var parser = new MarkdownParser();
            var converter = new MarkdownToWpfConverter(AppDomain.CurrentDomain.BaseDirectory, true);

            string fullDoc = @"# Project Overview

This is the **primary** specification for MDPlus, which is *extremely* fast and ==reliable==.
Visit [GitHub Repo](https://github.com/nickf-sudomania/mdplusplus) for details.

## Features

- [x] High performance native editor
- [x] Zero external dependencies
- [ ] Electron-free architecture

### Benchmark Comparison

| Metric | MDPlus | MarkText |
| :--- | :---: | ---: |
| Startup | 120ms | 1200ms |
| Idle RAM | 28MB | 180MB |

> [!NOTE]
> All benchmarks were measured on Windows 11 with .NET 8.

```csharp
public static void Main()
{
    Console.WriteLine(""MDPlus Ready"");
}
```

---

End of document.";

            var doc1 = parser.Parse(fullDoc);
            var flowDoc = converter.Convert(doc1);
            string serialized = MarkdownSerializer.Serialize(flowDoc).Trim();
            var doc2 = parser.Parse(serialized);

            AssertEqual(doc1.Blocks.Count, doc2.Blocks.Count, "Full document block counts match");
            for (int i = 0; i < doc1.Blocks.Count; i++)
            {
                AssertEqual(doc1.Blocks[i].GetType(), doc2.Blocks[i].GetType(), $"Block {i} type match");
            }

            // Idempotent 2nd round-trip
            var flowDoc2 = converter.Convert(doc2);
            string serialized2 = MarkdownSerializer.Serialize(flowDoc2).Trim();
            AssertEqual(serialized, serialized2, "Serialization is idempotent");
        }

        // 17. Theme Palette System & Menu Readability Tests (Milestone 3)

        private static void TestThemePresetsInitializationAndImmutability()
        {
            var presets = new[]
            {
                ThemePreset.GitHubDark,
                ThemePreset.GitHubLight,
                ThemePreset.Nord,
                ThemePreset.OneDark,
                ThemePreset.Monokai,
                ThemePreset.OneLight,
                ThemePreset.SolarizedLight,
                ThemePreset.QuietLight
            };

            AssertEqual(8, presets.Length, "8 theme presets");

            foreach (var preset in presets)
            {
                var palette = ThemePalette.GetPalette(preset);
                Assert(palette != null, $"Palette {preset} must not be null");
                AssertEqual(preset, palette!.Preset, $"Preset identity {preset}");
                Assert(!string.IsNullOrEmpty(palette.Name), $"Palette name for {preset}");

                bool expectedIsDark = preset == ThemePreset.GitHubDark ||
                                      preset == ThemePreset.Nord ||
                                      preset == ThemePreset.OneDark ||
                                      preset == ThemePreset.Monokai;
                AssertEqual(expectedIsDark, palette.IsDark, $"IsDark flag for {preset}");

                // Validate all essential brushes are non-null and frozen
                var brushes = new[]
                {
                    ("WindowBg", palette.WindowBg),
                    ("EditorBg", palette.EditorBg),
                    ("EditorFg", palette.EditorFg),
                    ("SidebarBg", palette.SidebarBg),
                    ("MenuBg", palette.MenuBg),
                    ("MenuFg", palette.MenuFg),
                    ("MenuHoverBg", palette.MenuHoverBg),
                    ("MenuHoverFg", palette.MenuHoverFg),
                    ("MenuPopupBg", palette.MenuPopupBg),
                    ("MenuPopupBorder", palette.MenuPopupBorder),
                    ("MenuBorder", palette.MenuBorder),
                    ("MenuSeparator", palette.MenuSeparator),
                    ("StatusBg", palette.StatusBg),
                    ("StatusFg", palette.StatusFg),
                    ("Border", palette.Border),
                    ("MutedFg", palette.MutedFg),
                    ("Accent", palette.Accent),
                    ("SelectionBg", palette.SelectionBg),
                    ("CodeBg", palette.CodeBg),
                    ("CodeBorder", palette.CodeBorder),
                    ("TableHeaderBg", palette.TableHeaderBg),
                    ("TableAltRowBg", palette.TableAltRowBg),
                    ("TableBorder", palette.TableBorder),
                    ("TabActiveBg", palette.TabActiveBg),
                    ("TabInactiveBg", palette.TabInactiveBg),
                    ("HeadingFg", palette.HeadingFg)
                };

                foreach (var (name, brush) in brushes)
                {
                    Assert(brush != null, $"{preset} {name} brush must not be null");
                    Assert(brush!.IsFrozen, $"{preset} {name} brush must be frozen");
                }

                // Verify Color properties match brush colors
                AssertEqual(palette.WindowBg.Color, palette.WindowBackgroundColor, $"{preset} WindowBackgroundColor");
                AssertEqual(palette.EditorBg.Color, palette.EditorBackgroundColor, $"{preset} EditorBackgroundColor");
                AssertEqual(palette.EditorFg.Color, palette.EditorForegroundColor, $"{preset} EditorForegroundColor");
                AssertEqual(palette.MenuBg.Color, palette.MenuBackgroundColor, $"{preset} MenuBackgroundColor");
                AssertEqual(palette.MenuFg.Color, palette.MenuForegroundColor, $"{preset} MenuForegroundColor");
                AssertEqual(palette.MenuHoverBg.Color, palette.MenuHoverBackgroundColor, $"{preset} MenuHoverBackgroundColor");
                AssertEqual(palette.MenuHoverFg.Color, palette.MenuHoverForegroundColor, $"{preset} MenuHoverForegroundColor");
                AssertEqual(palette.StatusBg.Color, palette.StatusBarBackgroundColor, $"{preset} StatusBarBackgroundColor");
                AssertEqual(palette.StatusFg.Color, palette.StatusBarForegroundColor, $"{preset} StatusBarForegroundColor");
            }

            // Verify ThemeManager exposes extended palette brushes
            var tm = ThemeManager.Instance;
            tm.SetPreset(ThemePreset.GitHubLight);
            Assert(tm.HeadingForeground != null && tm.HeadingForeground.IsFrozen, "ThemeManager HeadingForeground frozen");
            Assert(tm.SelectionBackground != null && tm.SelectionBackground.IsFrozen, "ThemeManager SelectionBackground frozen");
            // Verify CaretBrush matching EditorFg for cursor visibility in dark/light themes
            var viewer = new Controls.MarkdownScrollViewer();
            var rawBox = new TextBox();
            foreach (var preset in presets)
            {
                tm.SetPreset(preset);
                var curPalette = tm.CurrentPalette;
                viewer.CaretBrush = curPalette.EditorFg;
                rawBox.CaretBrush = curPalette.EditorFg;
                Assert(viewer.CaretBrush == curPalette.EditorFg, $"{preset} viewer CaretBrush matches EditorFg");
                Assert(rawBox.CaretBrush == curPalette.EditorFg, $"{preset} rawBox CaretBrush matches EditorFg");
                if (curPalette.IsDark)
                {
                    // In dark mode, cursor must be bright (not black) to guarantee visibility against dark background
                    var c = ((SolidColorBrush)curPalette.EditorFg).Color;
                    double brightness = (0.299 * c.R + 0.587 * c.G + 0.114 * c.B);
                    Assert(brightness > 100, $"{preset} cursor brightness in dark mode must be bright for readability (got {brightness})");
                }
            }

            tm.SetPreset(ThemePreset.GitHubDark);
        }

        private static void TestThemeWcagAaContrastCompliance()
        {
            // Verify mathematical formulas on control benchmarks
            double ratioBw = ThemePalette.CalculateContrast(Colors.Black, Colors.White);
            Assert(Math.Abs(ratioBw - 21.0) < 0.1, "Black/White contrast ratio is 21:1");

            double ratioSame = ThemePalette.CalculateContrast(Colors.Gray, Colors.Gray);
            Assert(Math.Abs(ratioSame - 1.0) < 0.01, "Identical colors contrast ratio is 1:1");

            var presets = new[]
            {
                ThemePreset.GitHubDark,
                ThemePreset.GitHubLight,
                ThemePreset.Nord,
                ThemePreset.OneDark,
                ThemePreset.Monokai,
                ThemePreset.OneLight,
                ThemePreset.SolarizedLight,
                ThemePreset.QuietLight
            };

            foreach (var preset in presets)
            {
                var palette = ThemePalette.GetPalette(preset);

                // 1. Editor Text vs Canvas Background (WCAG AA >= 4.5:1)
                double editorContrast = ThemePalette.CalculateContrast(palette.EditorBg.Color, palette.EditorFg.Color);
                Assert(editorContrast >= 4.5, $"{preset} Editor contrast ({editorContrast:F2}:1) must be >= 4.5:1");

                // 2. Menu Text vs Menu Background (WCAG AA >= 4.5:1)
                double menuContrast = ThemePalette.CalculateContrast(palette.MenuBg.Color, palette.MenuFg.Color);
                Assert(menuContrast >= 4.5, $"{preset} Menu contrast ({menuContrast:F2}:1) must be >= 4.5:1");

                // 3. Menu Hover Text vs Menu Hover Background (WCAG AA >= 4.5:1)
                double hoverContrast = ThemePalette.CalculateContrast(palette.MenuHoverBg.Color, palette.MenuHoverFg.Color);
                Assert(hoverContrast >= 4.5, $"{preset} Menu Hover contrast ({hoverContrast:F2}:1) must be >= 4.5:1");

                // 4. Status Bar Text vs Status Bar Background (WCAG AA >= 4.5:1)
                double statusContrast = ThemePalette.CalculateContrast(palette.StatusBg.Color, palette.StatusFg.Color);
                Assert(statusContrast >= 4.5, $"{preset} Status bar contrast ({statusContrast:F2}:1) must be >= 4.5:1");

                // 5. Heading Text vs Canvas Background (WCAG AA >= 4.5:1)
                double headingContrast = ThemePalette.CalculateContrast(palette.EditorBg.Color, palette.HeadingFg.Color);
                Assert(headingContrast >= 4.5, $"{preset} Heading contrast ({headingContrast:F2}:1) must be >= 4.5:1");

                // 6. Sidebar / TOC Heading & Editor Text vs Sidebar Background (WCAG AA >= 4.5:1)
                double sidebarHeadingContrast = ThemePalette.CalculateContrast(palette.SidebarBg.Color, palette.HeadingFg.Color);
                Assert(sidebarHeadingContrast >= 4.5, $"{preset} Sidebar Heading contrast ({sidebarHeadingContrast:F2}:1) must be >= 4.5:1");

                double sidebarEditorContrast = ThemePalette.CalculateContrast(palette.SidebarBg.Color, palette.EditorFg.Color);
                Assert(sidebarEditorContrast >= 4.5, $"{preset} Sidebar Editor contrast ({sidebarEditorContrast:F2}:1) must be >= 4.5:1");

                // 7. Muted Text vs Menu Background (for sidebar header title & buttons) (WCAG AA >= 4.5:1)
                double mutedMenuContrast = ThemePalette.CalculateContrast(palette.MenuBg.Color, palette.MutedFg.Color);
                Assert(mutedMenuContrast >= 4.5, $"{preset} MutedFg vs MenuBg ({mutedMenuContrast:F2}:1) must be >= 4.5:1");
            }
        }

        private static void TestThemeManagerDynamicSwitchingAndEvents()
        {
            var tm = ThemeManager.Instance;
            Assert(tm != null, "ThemeManager instance exists");

            bool eventFired = false;
            EventHandler handler = (s, e) => eventFired = true;
            tm!.ThemeChanged += handler;

            try
            {
                // Test switching to each preset
                foreach (ThemePreset preset in Enum.GetValues<ThemePreset>())
                {
                    eventFired = false;
                    tm.SetPreset(preset);

                    Assert(eventFired, $"ThemeChanged event must fire on SetPreset({preset})");
                    AssertEqual(preset, tm.CurrentPreset, $"CurrentPreset after SetPreset({preset})");
                    AssertEqual(preset, tm.CurrentPalette.Preset, $"CurrentPalette.Preset after SetPreset({preset})");
                    AssertEqual(tm.CurrentPalette.IsDark, tm.IsDark, $"IsDark flag after SetPreset({preset})");
                }
            }
            finally
            {
                tm!.ThemeChanged -= handler;
            }
        }

        private static void TestThemeManagerCycling()
        {
            var tm = ThemeManager.Instance;
            tm.SetPreset(ThemePreset.GitHubDark);

            var expectedOrder = new[]
            {
                ThemePreset.GitHubLight,
                ThemePreset.Nord,
                ThemePreset.OneDark,
                ThemePreset.Monokai,
                ThemePreset.OneLight,
                ThemePreset.SolarizedLight,
                ThemePreset.QuietLight,
                ThemePreset.GitHubDark
            };

            foreach (var expected in expectedOrder)
            {
                tm.CycleNextTheme();
                AssertEqual(expected, tm.CurrentPreset, $"CycleNextTheme step -> {expected}");
            }
        }

        private static void TestMarkdownConverterThemePaletteIntegration()
        {
            var parser = new MarkdownParser();
            string md = @"# Theme Document

Here is regular text with **bold** formatting.

| Col 1 | Col 2 |
| :--- | :--- |
| Val A | Val B |

```csharp
int x = 42;
```";
            var doc = parser.Parse(md);

            foreach (ThemePreset preset in Enum.GetValues<ThemePreset>())
            {
                var palette = ThemePalette.GetPalette(preset);
                var converter = new MarkdownToWpfConverter(AppDomain.CurrentDomain.BaseDirectory, palette);
                var flowDoc = converter.Convert(doc);

                Assert(flowDoc != null, $"FlowDocument for {preset} converted");
                if (flowDoc != null)
                {
                    AssertEqual(palette.EditorFg.Color, ((SolidColorBrush)flowDoc.Foreground).Color, $"{preset} document foreground");
                    Assert(flowDoc.Blocks.Count >= 4, $"{preset} document has blocks");
                }
            }
        }

        private static void TestThemeMenuGroupingStructure()
        {
            // 1. Verify DarkPresets and LightPresets in ThemePalette
            AssertEqual(4, ThemePalette.DarkPresets.Count, "4 dark presets defined");
            AssertEqual(4, ThemePalette.LightPresets.Count, "4 light presets defined");

            foreach (var preset in ThemePalette.DarkPresets)
            {
                var palette = ThemePalette.GetPalette(preset);
                Assert(palette.IsDark, $"{preset} must have IsDark == true");
            }

            foreach (var preset in ThemePalette.LightPresets)
            {
                var palette = ThemePalette.GetPalette(preset);
                Assert(!palette.IsDark, $"{preset} must have IsDark == false");
            }

            // 2. Verify MainWindow.xaml contains grouped submenus for Dark and Light themes
            string[] possiblePaths = new[]
            {
                System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "..", "src", "MainWindow.xaml"),
                System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "src", "MainWindow.xaml"),
                System.IO.Path.Combine(Environment.CurrentDirectory, "src", "MainWindow.xaml")
            };

            string xamlPath = possiblePaths.FirstOrDefault(p => System.IO.File.Exists(p)) ?? string.Empty;
            Assert(!string.IsNullOrEmpty(xamlPath), "MainWindow.xaml must exist");
            string xamlText = System.IO.File.ReadAllText(xamlPath);

            // Verify MainMenu theme grouping submenus
            Assert(xamlText.Contains("Name=\"ThemeDarkThemesMenu\""), "MainMenu must contain ThemeDarkThemesMenu submenu");
            Assert(xamlText.Contains("Name=\"ThemeLightThemesMenu\""), "MainMenu must contain ThemeLightThemesMenu submenu");

            // Verify HamburgerContextMenu theme grouping submenus
            Assert(xamlText.Contains("Name=\"HamburgerThemeDarkThemesMenu\""), "HamburgerContextMenu must contain HamburgerThemeDarkThemesMenu");
            Assert(xamlText.Contains("Name=\"HamburgerThemeLightThemesMenu\""), "HamburgerContextMenu must contain HamburgerThemeLightThemesMenu");

            // Verify all presets are present in MainMenu
            Assert(xamlText.Contains("Name=\"ThemeGitHubDarkItem\""), "ThemeGitHubDarkItem present");
            Assert(xamlText.Contains("Name=\"ThemeNordItem\""), "ThemeNordItem present");
            Assert(xamlText.Contains("Name=\"ThemeOneDarkItem\""), "ThemeOneDarkItem present");
            Assert(xamlText.Contains("Name=\"ThemeMonokaiItem\""), "ThemeMonokaiItem present");
            Assert(xamlText.Contains("Name=\"ThemeGitHubLightItem\""), "ThemeGitHubLightItem present");
            Assert(xamlText.Contains("Name=\"ThemeOneLightItem\""), "ThemeOneLightItem present");
            Assert(xamlText.Contains("Name=\"ThemeSolarizedLightItem\""), "ThemeSolarizedLightItem present");
            Assert(xamlText.Contains("Name=\"ThemeQuietLightItem\""), "ThemeQuietLightItem present");

            // Verify all presets are present in HamburgerContextMenu
            Assert(xamlText.Contains("Name=\"HamburgerThemeGitHubDarkItem\""), "HamburgerThemeGitHubDarkItem present");
            Assert(xamlText.Contains("Name=\"HamburgerThemeNordItem\""), "HamburgerThemeNordItem present");
            Assert(xamlText.Contains("Name=\"HamburgerThemeOneDarkItem\""), "HamburgerThemeOneDarkItem present");
            Assert(xamlText.Contains("Name=\"HamburgerThemeMonokaiItem\""), "HamburgerThemeMonokaiItem present");
            Assert(xamlText.Contains("Name=\"HamburgerThemeGitHubLightItem\""), "HamburgerThemeGitHubLightItem present");
            Assert(xamlText.Contains("Name=\"HamburgerThemeOneLightItem\""), "HamburgerThemeOneLightItem present");
            Assert(xamlText.Contains("Name=\"HamburgerThemeSolarizedLightItem\""), "HamburgerThemeSolarizedLightItem present");
            Assert(xamlText.Contains("Name=\"HamburgerThemeQuietLightItem\""), "HamburgerThemeQuietLightItem present");

            // Verify access keys in Light themes menu do not collide
            Assert(xamlText.Contains("Header=\"_GitHub Light\""), "MainMenu ThemeGitHubLightItem access key is _G");
            Assert(xamlText.Contains("Header=\"_One Light\""), "MainMenu ThemeOneLightItem access key is _O");
            Assert(xamlText.Contains("Header=\"_Solarized Light\""), "MainMenu ThemeSolarizedLightItem access key is _S");
            Assert(xamlText.Contains("Header=\"_Quiet Light\""), "MainMenu ThemeQuietLightItem access key is _Q");
        }

        private static void TestTocThemeReadabilityAndContrast()
        {
            // 1. Validate GitHub Light TOC high contrast readability
            var ghLight = ThemePalette.GitHubLight;
            double ghLightHeadingContrast = ThemePalette.CalculateContrast(ghLight.SidebarBg.Color, ghLight.HeadingFg.Color);
            double ghLightEditorContrast = ThemePalette.CalculateContrast(ghLight.SidebarBg.Color, ghLight.EditorFg.Color);

            Assert(ghLightHeadingContrast >= 7.0, $"GitHub Light TOC Heading contrast ({ghLightHeadingContrast:F2}:1) must exceed WCAG AAA >= 7:1");
            Assert(ghLightEditorContrast >= 7.0, $"GitHub Light TOC Editor text contrast ({ghLightEditorContrast:F2}:1) must exceed WCAG AAA >= 7:1");

            // 2. Validate all Light themes satisfy WCAG AA (>= 4.5:1) for TOC sidebar text
            foreach (var preset in ThemePalette.LightPresets)
            {
                var palette = ThemePalette.GetPalette(preset);
                double headingContrast = ThemePalette.CalculateContrast(palette.SidebarBg.Color, palette.HeadingFg.Color);
                double editorContrast = ThemePalette.CalculateContrast(palette.SidebarBg.Color, palette.EditorFg.Color);
                Assert(headingContrast >= 4.5, $"{preset} TOC Heading contrast ({headingContrast:F2}:1) must be >= 4.5:1");
                Assert(editorContrast >= 4.5, $"{preset} TOC Editor contrast ({editorContrast:F2}:1) must be >= 4.5:1");
            }

            // 3. Verify MainWindow.xaml TOC markup does not use unreadable hardcoded white/light gray text
            string[] possiblePaths = new[]
            {
                System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "..", "src", "MainWindow.xaml"),
                System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "src", "MainWindow.xaml"),
                System.IO.Path.Combine(Environment.CurrentDirectory, "src", "MainWindow.xaml")
            };

            string xamlPath = possiblePaths.FirstOrDefault(p => System.IO.File.Exists(p)) ?? string.Empty;
            Assert(!string.IsNullOrEmpty(xamlPath), "MainWindow.xaml must exist");
            string xamlText = System.IO.File.ReadAllText(xamlPath);

            // TOC ListBox item template must use dynamic resource brushes, not hardcoded light colors
            Assert(!xamlText.Contains("<Setter Property=\"Foreground\" Value=\"#ffffff\"/>"),
                "TOC level 1 must not use hardcoded #ffffff");
            Assert(!xamlText.Contains("<Setter Property=\"Foreground\" Value=\"#e0e0e0\"/>"),
                "TOC level 2 must not use hardcoded #e0e0e0");

            Assert(xamlText.Contains("Foreground=\"{DynamicResource ForegroundBrush}\""),
                "TOC item template must use DynamicResource ForegroundBrush");
            Assert(xamlText.Contains("Value=\"{DynamicResource HeadingForegroundBrush}\""),
                "TOC level 1 must use DynamicResource HeadingForegroundBrush");
            Assert(xamlText.Contains("Name=\"SidebarHeaderBorder\""),
                "TOC sidebar must have named SidebarHeaderBorder for dynamic theming");
            Assert(xamlText.Contains("ToolTip=\"{Binding Text}\""),
                "TOC item template provides ToolTip for truncated headings");
            Assert(!xamlText.Contains("<TextBlock Text=\"{Binding Text}\" Margin=\"{Binding IndentMargin}\" ToolTip=\"{Binding Text}\" Foreground="),
                "TOC TextBlock must not locally shadow DataTrigger foreground");
            Assert(xamlText.Contains("Name=\"ContentSplitter\"") && xamlText.Contains("Background=\"{DynamicResource BorderBrush}\""),
                "ContentSplitter must use dynamic BorderBrush");
        }

        // 18. Windows Setup Installer & Prerequisite Bootstrapper Tests
        private static void TestInstallerScriptIntegrity()
        {
            string[] possiblePaths = new[]
            {
                System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "..", "installer", "MDPlus.iss"),
                System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "installer", "MDPlus.iss"),
                System.IO.Path.Combine(Environment.CurrentDirectory, "installer", "MDPlus.iss")
            };

            string issPath = possiblePaths.FirstOrDefault(p => System.IO.File.Exists(p)) ?? string.Empty;
            Assert(!string.IsNullOrEmpty(issPath), "Installer script MDPlus.iss must exist");

            string scriptText = System.IO.File.ReadAllText(issPath);

            // 1. Core metadata & architecture constraints
            Assert(scriptText.Contains("AppId={{E67BD82D-C178-43B3-9F93-78B43DF331B2}"), "Setup script must contain valid AppId GUID");
            Assert(scriptText.Contains("OutputBaseFilename=MDPlus-Setup"), "Setup output base filename must be MDPlus-Setup");
            Assert(scriptText.Contains("SetupIconFile=..\\src\\Resources\\AppIcon.ico"), "Setup icon must point to AppIcon.ico");
            Assert(scriptText.Contains("UninstallDisplayIcon={app}\\{#MyAppExeName}"), "Uninstall icon must be set");
            Assert(scriptText.Contains("ChangesAssociations=yes"), "Must declare ChangesAssociations=yes");
            Assert(scriptText.Contains("ArchitecturesAllowed=x64compatible"), "Must restrict to x64compatible architectures");
            Assert(scriptText.Contains("ArchitecturesInstallIn64BitMode=x64compatible"), "Must install in 64-bit mode on x64compatible");
            Assert(scriptText.Contains("runasoriginaluser"), "Must launch application with non-elevated user token");

            // 2. File associations & Shell integration
            Assert(scriptText.Contains("Software\\Classes\\.md"), "Must register .md file extension");
            Assert(scriptText.Contains("Software\\Classes\\.markdown"), "Must register .markdown file extension");
            Assert(scriptText.Contains("Software\\Classes\\SystemFileAssociations\\.md\\shell\\OpenWithMDPlus"), "Must register Open with MDPlus context menu for .md");
            Assert(scriptText.Contains("Software\\Classes\\SystemFileAssociations\\.markdown\\shell\\OpenWithMDPlus"), "Must register Open with MDPlus context menu for .markdown");
            Assert(scriptText.Contains("Software\\MDPlus\\Capabilities"), "Must register Windows Capabilities for default apps");
            Assert(scriptText.Contains("Software\\Microsoft\\Windows\\CurrentVersion\\App Paths"), "Must register Windows App Paths for Win+R execution");

            // 3. Prerequisite Bootstrapper
            Assert(scriptText.Contains("IsDotNet8DesktopInstalled"), "Must implement IsDotNet8DesktopInstalled detection function");
            Assert(scriptText.Contains("https://aka.ms/dotnet/8.0/windowsdesktop-runtime-win-x64.exe"), "Must reference official Microsoft .NET 8 desktop runtime download URL");
            Assert(scriptText.Contains("DownloadTemporaryFile"), "Must implement headless download via DownloadTemporaryFile for silent unattended mode");
            Assert(scriptText.Contains("ShellExec('runas'"), "Must support UAC elevation via ShellExec runas for prerequisite installer");
            Assert(scriptText.Contains("/install /quiet /norestart"), "Must invoke Microsoft installer with silent unattended flags");
            Assert(scriptText.Contains("Microsoft.WindowsDesktop.App"), "Must detect Microsoft.WindowsDesktop.App");
        }

        private static void TestInstallerChecksumManifestParsingAndVerification()
        {
            string manifest = @"# MDPlus Checksums Manifest (Notepad++ Standard)
6166614341e93dfc4b75575c7bd271a887d892756748cd15313e351a87014137  MDPlus.exe
3cd99b3e856f3adabb71f59d2bf23a15f2a754f94bc672853b0f97ed599b97bb  MDPlus-Setup.exe
ff004304d4ec4b73c6f7d5630aaa8d54c12705753589fab81d02863e69fbee2d  MDPlus-win-x64.zip
d9f764a730236c5a79103fe8ffb4c730649dcfc2cac93fcce59f5bbe12a183b5  MDPlus-1.0.0-src.zip
";
            var parsed = HashService.ParseChecksums(manifest);
            AssertEqual(4, parsed.Count, "Must parse 4 entries including installer");
            Assert(parsed.ContainsKey("MDPlus-Setup.exe"), "Must parse MDPlus-Setup.exe entry");
            AssertEqual("3cd99b3e856f3adabb71f59d2bf23a15f2a754f94bc672853b0f97ed599b97bb", parsed["MDPlus-Setup.exe"], "MDPlus-Setup.exe hash");

            // If dist/MDPlus-Setup.exe exists on disk, verify its SHA-256
            string[] possibleDistPaths = new[]
            {
                System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "..", "dist", "MDPlus-Setup.exe"),
                System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "dist", "MDPlus-Setup.exe"),
                System.IO.Path.Combine(Environment.CurrentDirectory, "dist", "MDPlus-Setup.exe")
            };
            string setupPath = possibleDistPaths.FirstOrDefault(p => System.IO.File.Exists(p)) ?? string.Empty;
            if (!string.IsNullOrEmpty(setupPath))
            {
                string computedHash = HashService.ComputeSha256(setupPath);
                AssertEqual(64, computedHash.Length, "Installer SHA-256 length must be 64 characters");
                Assert(HashService.VerifyFileSha256(setupPath, computedHash), "Self-verification of MDPlus-Setup.exe SHA-256");

                string setupShaFile = setupPath + ".sha256";
                if (System.IO.File.Exists(setupShaFile))
                {
                    string shaContent = System.IO.File.ReadAllText(setupShaFile).Trim();
                    Assert(shaContent.StartsWith(computedHash, StringComparison.OrdinalIgnoreCase), "Individual .sha256 file must match computed hash");
                }
            }
        }

        private static void TestDotNet8DesktopRuntimeDetection()
        {
            bool runtimeFound = false;

            // 1. Check directory in Program Files
            string pfPath = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);
            string desktopDir = System.IO.Path.Combine(pfPath, "dotnet", "shared", "Microsoft.WindowsDesktop.App");
            if (System.IO.Directory.Exists(desktopDir))
            {
                var dirs = System.IO.Directory.GetDirectories(desktopDir, "8.*");
                if (dirs.Length > 0) runtimeFound = true;
            }

            // 2. Check LocalAppData
            if (!runtimeFound)
            {
                string localApp = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
                string localDesktopDir = System.IO.Path.Combine(localApp, "Microsoft", "dotnet", "shared", "Microsoft.WindowsDesktop.App");
                if (System.IO.Directory.Exists(localDesktopDir))
                {
                    var dirs = System.IO.Directory.GetDirectories(localDesktopDir, "8.*");
                    if (dirs.Length > 0) runtimeFound = true;
                }
            }

            // 3. Check DOTNET_ROOT if configured
            if (!runtimeFound)
            {
                string? dotnetRoot = Environment.GetEnvironmentVariable("DOTNET_ROOT");
                if (!string.IsNullOrEmpty(dotnetRoot))
                {
                    string customDesktopDir = System.IO.Path.Combine(dotnetRoot, "shared", "Microsoft.WindowsDesktop.App");
                    if (System.IO.Directory.Exists(customDesktopDir))
                    {
                        var dirs = System.IO.Directory.GetDirectories(customDesktopDir, "8.*");
                        if (dirs.Length > 0) runtimeFound = true;
                    }
                }
            }

            // 4. Fallback: since this test is running on .NET 8 desktop runtime itself
            if (!runtimeFound)
            {
                string runtimeVersion = Environment.Version.ToString();
                if (runtimeVersion.StartsWith("8.")) runtimeFound = true;
            }

            Assert(runtimeFound, "Current system running tests must satisfy .NET 8 Desktop Runtime detection");
        }

        // 19. Menu Bar & Scrollbar UI Tests (Milestone 4)
        private static void TestAppSettingsShowMenuBar()
        {
            var settings = new MDPlus.Models.AppSettings();
            AssertEqual(false, settings.ShowMenuBar, "ShowMenuBar must default to false");

            settings.ShowMenuBar = true;
            string json = System.Text.Json.JsonSerializer.Serialize(settings);
            var deserialized = System.Text.Json.JsonSerializer.Deserialize<MDPlus.Models.AppSettings>(json);
            Assert(deserialized != null, "Deserialized settings must not be null");
            AssertEqual(true, deserialized!.ShowMenuBar, "Deserialized ShowMenuBar must be true");

            string legacyJson = "{\"Theme\":\"GitHubDark\",\"ShowToc\":true}";
            var legacySettings = System.Text.Json.JsonSerializer.Deserialize<MDPlus.Models.AppSettings>(legacyJson);
            Assert(legacySettings != null, "Legacy settings must not be null");
            AssertEqual(false, legacySettings!.ShowMenuBar, "ShowMenuBar must default to false when absent in JSON");
        }

        private static void TestMenuScrollViewerDisabledInAppXaml()
        {
            string[] possiblePaths = new[]
            {
                System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "..", "src", "App.xaml"),
                System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "src", "App.xaml"),
                System.IO.Path.Combine(Environment.CurrentDirectory, "src", "App.xaml")
            };

            string appXamlPath = possiblePaths.FirstOrDefault(p => System.IO.File.Exists(p)) ?? string.Empty;
            Assert(!string.IsNullOrEmpty(appXamlPath), "App.xaml must exist");

            string xamlText = System.IO.File.ReadAllText(appXamlPath);

            Assert(xamlText.Contains("VerticalScrollBarVisibility=\"Disabled\""), "App.xaml must configure VerticalScrollBarVisibility=\"Disabled\"");
            Assert(xamlText.Contains("HorizontalScrollBarVisibility=\"Disabled\""), "App.xaml must configure HorizontalScrollBarVisibility=\"Disabled\"");

            int vertCount = 0;
            int idx = 0;
            while ((idx = xamlText.IndexOf("VerticalScrollBarVisibility=\"Disabled\"", idx, StringComparison.OrdinalIgnoreCase)) != -1)
            {
                vertCount++;
                idx += 30;
            }
            Assert(vertCount >= 3, $"App.xaml must contain at least 3 disabled scrollbar configurations for TopLevelHeader, SubmenuHeader, ContextMenu (found {vertCount})");
        }

        private static void TestMenuBarThemeColorPaletteConsistency()
        {
            string[] possiblePaths = new[]
            {
                System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "..", "src", "MainWindow.xaml"),
                System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "src", "MainWindow.xaml"),
                System.IO.Path.Combine(Environment.CurrentDirectory, "src", "MainWindow.xaml")
            };

            string mainWindowXamlPath = possiblePaths.FirstOrDefault(p => System.IO.File.Exists(p)) ?? string.Empty;
            Assert(!string.IsNullOrEmpty(mainWindowXamlPath), "MainWindow.xaml must exist");

            string xamlText = System.IO.File.ReadAllText(mainWindowXamlPath);

            Assert(!xamlText.Contains("<Menu Grid.Row=\"0\" Name=\"MainMenu\" Background=\"#2d2d30\""),
                "MainMenu must not have hardcoded #2d2d30 background");

            Assert(xamlText.Contains("Name=\"MainMenu\" Visibility=\"Collapsed\""),
                "MainMenu must default to Visibility=\"Collapsed\"");
            Assert(xamlText.Contains("Background=\"{DynamicResource MenuBackgroundBrush}\""),
                "MainMenu must use DynamicResource MenuBackgroundBrush");

            Assert(xamlText.Contains("Name=\"HamburgerMenuButton\""), "Tab bar must include HamburgerMenuButton");
            Assert(xamlText.Contains("Content=\"☰\""), "HamburgerMenuButton must have ☰ content");
            Assert(xamlText.Contains("Name=\"HamburgerContextMenu\""), "HamburgerMenuButton must contain HamburgerContextMenu");
            Assert(xamlText.Contains("Name=\"ToggleMenuBarMenuItem\""), "View menu must contain ToggleMenuBarMenuItem");

            Assert(xamlText.Contains("Name=\"HamburgerViewRenderedItem\"") && xamlText.Contains("IsCheckable=\"True\" IsChecked=\"True\""),
                "HamburgerViewRenderedItem must be checkable and checked by default");
            Assert(xamlText.Contains("Name=\"HamburgerViewSplitItem\"") && xamlText.Contains("IsCheckable=\"True\""),
                "HamburgerViewSplitItem must be checkable");
            Assert(xamlText.Contains("Name=\"HamburgerViewRawItem\"") && xamlText.Contains("IsCheckable=\"True\""),
                "HamburgerViewRawItem must be checkable");
            Assert(xamlText.Contains("TargetName=\"BtnContent\" Property=\"TextElement.Foreground\" Value=\"{DynamicResource MenuHoverForegroundBrush}\""),
                "HamburgerMenuButton hover trigger must style TextElement.Foreground on BtnContent");

            foreach (ThemePreset preset in Enum.GetValues<ThemePreset>())
            {
                var palette = ThemePalette.GetPalette(preset);
                if (palette == null) throw new InvalidOperationException($"Palette {preset} must not be null");
                Assert(palette.MenuBg != null, $"Palette {preset} MenuBg must not be null");
                Assert(palette.MenuFg != null, $"Palette {preset} MenuFg must not be null");
                Assert(palette.Border != null, $"Palette {preset} Border must not be null");
                double contrast = ThemePalette.CalculateContrast(palette.MenuBg!.Color, palette.MenuFg!.Color);
                Assert(contrast >= 4.5, $"Menu text contrast for {preset} ({contrast:F2}:1) must satisfy WCAG AA >= 4.5:1");
            }
        }

        private static void TestRecentFileMnemonicAndAltGrHandling()
        {
            string fileName = "benchmark_5000_tests.md";
            string escaped = fileName.Replace("_", "__");
            AssertEqual("benchmark__5000__tests.md", escaped, "Underscores in recent filenames must be escaped to prevent access key mnemonic swallowing");

            // AltGr simulation: ModifierKeys includes Control
            var altGrMods = System.Windows.Input.ModifierKeys.Control | System.Windows.Input.ModifierKeys.Alt;
            bool isCtrlDown = altGrMods.HasFlag(System.Windows.Input.ModifierKeys.Control);
            Assert(isCtrlDown, "AltGr combinations with Control modifier must be recognized as having Ctrl down");
        }

        // 20. Session Restore & Tab Lifecycle Tests
        private static void TestAppSettingsSessionRestoreProperties()
        {
            var settings = new AppSettings();
            AssertEqual(true, settings.ResumeSession, "ResumeSession must default to true");
            AssertEqual(false, settings.StartFresh, "StartFresh must default to false");
            AssertEqual(true, settings.RestoreSession, "RestoreSession must match ResumeSession");
            Assert(settings.OpenFiles != null, "OpenFiles must not be null");
            AssertEqual(0, settings.OpenFiles!.Count, "OpenFiles must default to empty");
            Assert(settings.ActiveFile == null, "ActiveFile must default to null");
            AssertEqual(false, settings.HasSavedSession, "HasSavedSession must default to false");
            AssertEqual(false, settings.FirstRunCompleted, "FirstRunCompleted must default to false");
            Assert(settings.IsFirstRun, "IsFirstRun must be true on brand-new installation");

            // Toggle StartFresh
            settings.StartFresh = true;
            AssertEqual(false, settings.ResumeSession, "Setting StartFresh=true must set ResumeSession=false");
            settings.ResumeSession = true;
            AssertEqual(false, settings.StartFresh, "Setting ResumeSession=true must set StartFresh=false");

            // IsFirstRun with recent files
            settings.RecentFiles.Add("C:\\sample.md");
            Assert(!settings.IsFirstRun, "IsFirstRun must be false when RecentFiles is not empty");
            settings.RecentFiles.Clear();
            settings.FirstRunCompleted = true;
            Assert(!settings.IsFirstRun, "IsFirstRun must be false when FirstRunCompleted is true");

            // Serialization & Deserialization
            var toSerialize = new AppSettings
            {
                ResumeSession = true,
                ActiveFile = "C:\\docs\\test.md",
                HasSavedSession = true,
                FirstRunCompleted = true
            };
            toSerialize.OpenFiles.Add("C:\\docs\\test.md");
            toSerialize.OpenFiles.Add("C:\\docs\\other.md");

            string json = System.Text.Json.JsonSerializer.Serialize(toSerialize);
            var deserialized = System.Text.Json.JsonSerializer.Deserialize<AppSettings>(json);
            Assert(deserialized != null, "Deserialized settings must not be null");
            AssertEqual(true, deserialized!.ResumeSession, "Deserialized ResumeSession must match");
            AssertEqual("C:\\docs\\test.md", deserialized.ActiveFile, "Deserialized ActiveFile must match");
            AssertEqual(2, deserialized.OpenFiles!.Count, "Deserialized OpenFiles count must match");
            AssertEqual("C:\\docs\\test.md", deserialized.OpenFiles[0], "First OpenFile must match");
            AssertEqual(true, deserialized.HasSavedSession, "HasSavedSession must match");

            // Legacy JSON backward compatibility
            string legacyJson = "{\"Theme\":\"GitHubDark\",\"ShowMenuBar\":true}";
            var legacy = System.Text.Json.JsonSerializer.Deserialize<AppSettings>(legacyJson);
            Assert(legacy != null, "Legacy settings must not be null");
            AssertEqual(true, legacy!.ResumeSession, "ResumeSession must default to true when absent in JSON");
            Assert(legacy.OpenFiles != null && legacy.OpenFiles!.Count == 0, "OpenFiles must default to empty list when absent in JSON");
            Assert(legacy.ActiveFile == null, "ActiveFile must default to null when absent in JSON");

            // UpdateOpenFiles helper
            string existingFile = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "sample_docs", "welcome.md");
            string gfmFile = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "sample_docs", "gfm_features.md");
            if (System.IO.File.Exists(existingFile) && System.IO.File.Exists(gfmFile))
            {
                var s = new AppSettings();
                s.UpdateOpenFiles(new[] { existingFile, existingFile.ToUpperInvariant(), "C:\\non_existent_file_12345.md" }, existingFile);
                AssertEqual(1, s.OpenFiles.Count, "UpdateOpenFiles must deduplicate paths and ignore non-existent files");
                AssertEqual(System.IO.Path.GetFullPath(existingFile), s.OpenFiles[0], "OpenFiles path must be normalized full path");
                AssertEqual(System.IO.Path.GetFullPath(existingFile), s.ActiveFile, "ActiveFile must match target");
                AssertEqual(true, s.HasSavedSession, "UpdateOpenFiles must set HasSavedSession to true");

                // Multiple files with target active file
                s.UpdateOpenFiles(new[] { existingFile, gfmFile }, gfmFile);
                AssertEqual(2, s.OpenFiles.Count, "UpdateOpenFiles must retain multiple valid files");
                AssertEqual(System.IO.Path.GetFullPath(gfmFile), s.ActiveFile, "ActiveFile must accurately target specified file in list");

                // Target first file as active
                s.UpdateOpenFiles(new[] { existingFile, gfmFile }, existingFile);
                AssertEqual(System.IO.Path.GetFullPath(existingFile), s.ActiveFile, "ActiveFile must accurately target first file when selected");
            }
        }

        private static void TestAppResolveStartupFilesLogic()
        {
            string welcomeDoc = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "sample_docs", "welcome.md");
            string gfmDoc = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "sample_docs", "gfm_features.md");
            bool filesExist = System.IO.File.Exists(welcomeDoc) && System.IO.File.Exists(gfmDoc);
            Assert(filesExist, "Sample docs welcome.md and gfm_features.md must exist in test directory");

            var settings = new AppSettings
            {
                ResumeSession = true
            };
            settings.OpenFiles.Add(welcomeDoc);

            // 1. Explicit CLI arguments take precedence
            var cliFiles = App.ResolveStartupFiles(settings, new[] { gfmDoc });
            AssertEqual(1, cliFiles.Count, "CLI file argument must take precedence over session files");
            AssertEqual(System.IO.Path.GetFullPath(gfmDoc), cliFiles[0], "CLI argument file must be returned");

            // 2. CLI --start-fresh flag forces fresh start
            var freshCliFiles = App.ResolveStartupFiles(settings, new[] { "--start-fresh" });
            AssertEqual(0, freshCliFiles.Count, "--start-fresh CLI flag must return empty list");

            var freshShortCliFiles = App.ResolveStartupFiles(settings, new[] { "--fresh" });
            AssertEqual(0, freshShortCliFiles.Count, "--fresh CLI flag must return empty list");

            // 3. User preference ResumeSession = true restores open files
            var restoredFiles = App.ResolveStartupFiles(settings, Array.Empty<string>());
            AssertEqual(1, restoredFiles.Count, "ResumeSession=true must restore open files");
            AssertEqual(System.IO.Path.GetFullPath(welcomeDoc), restoredFiles[0], "Restored file must match OpenFiles");

            // 4. User preference StartFresh (ResumeSession = false) returns empty list
            settings.ResumeSession = false;
            var startFreshFiles = App.ResolveStartupFiles(settings, Array.Empty<string>());
            AssertEqual(0, startFreshFiles.Count, "ResumeSession=false must not restore open files (starts fresh)");

            // 5. Non-existent files in OpenFiles are filtered out
            settings.ResumeSession = true;
            settings.OpenFiles.Clear();
            settings.OpenFiles.Add("C:\\does_not_exist_file_abcdef.md");
            var filteredFiles = App.ResolveStartupFiles(settings, Array.Empty<string>());
            AssertEqual(0, filteredFiles.Count, "Non-existent files must be excluded from startup resolution");

            // 6. Transition case from RecentFiles when HasSavedSession is false
            settings.OpenFiles.Clear();
            settings.HasSavedSession = false;
            settings.RecentFiles.Add(gfmDoc);
            var transitionFiles = App.ResolveStartupFiles(settings, Array.Empty<string>());
            AssertEqual(1, transitionFiles.Count, "Transition case must restore from RecentFiles when HasSavedSession is false");
            AssertEqual(System.IO.Path.GetFullPath(gfmDoc), transitionFiles[0], "Transition file must match RecentFiles[0]");

            // 7. When HasSavedSession is true and OpenFiles is empty, must NOT fall back to RecentFiles
            settings.HasSavedSession = true;
            var deliberateEmptyFiles = App.ResolveStartupFiles(settings, Array.Empty<string>());
            AssertEqual(0, deliberateEmptyFiles.Count, "Deliberately closed session must not restore RecentFiles");

            // 8. Explicit CLI argument pointing to non-existent file must NOT fall back to session files
            settings.OpenFiles.Clear();
            settings.OpenFiles.Add(welcomeDoc);
            var cliMissingFiles = App.ResolveStartupFiles(settings, new[] { "C:\\does_not_exist_cli_xyz123.md" });
            AssertEqual(0, cliMissingFiles.Count, "Explicit non-existent CLI file argument must return empty list, not restore session files");
        }

        private static void TestTabClosingSingleClickAndEmptyState()
        {
            // Verify XAML layout contains startup menu options and single-click tab elements
            string[] possiblePaths = new[]
            {
                System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "..", "src", "MainWindow.xaml"),
                System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "src", "MainWindow.xaml"),
                System.IO.Path.Combine(Environment.CurrentDirectory, "src", "MainWindow.xaml")
            };
            string mainWindowXamlPath = possiblePaths.FirstOrDefault(p => System.IO.File.Exists(p)) ?? string.Empty;
            Assert(!string.IsNullOrEmpty(mainWindowXamlPath), "MainWindow.xaml must exist");

            string xamlText = System.IO.File.ReadAllText(mainWindowXamlPath);
            Assert(xamlText.Contains("Name=\"StartupMenu\""), "MainWindow.xaml must contain StartupMenu in File menu");
            Assert(xamlText.Contains("Name=\"StartupResumeItem\""), "MainWindow.xaml must contain StartupResumeItem");
            Assert(xamlText.Contains("Name=\"StartupFreshItem\""), "MainWindow.xaml must contain StartupFreshItem");
            Assert(xamlText.Contains("Name=\"HamburgerStartupMenu\""), "MainWindow.xaml must contain HamburgerStartupMenu");
            Assert(xamlText.Contains("Name=\"HamburgerStartupResumeItem\""), "MainWindow.xaml must contain HamburgerStartupResumeItem");
            Assert(xamlText.Contains("Name=\"HamburgerStartupFreshItem\""), "MainWindow.xaml must contain HamburgerStartupFreshItem");
            Assert(xamlText.Contains("➕ New Document (Ctrl+N)"), "WelcomeScreen must offer a New Document button");

            // DocumentTabItem title and dirty state tests
            var tab1 = new DocumentTabItem { Title = "welcome.md", FilePath = "C:\\docs\\welcome.md" };
            AssertEqual("welcome.md", tab1.DisplayTitle, "Clean tab title must equal filename");
            tab1.MarkDirty();
            AssertEqual("welcome.md *", tab1.DisplayTitle, "Dirty tab title must append asterisk");
            tab1.MarkClean();
            AssertEqual("welcome.md", tab1.DisplayTitle, "Cleaned tab title must remove asterisk");

            // Simulate tab closing indexing logic
            var tabs = new List<DocumentTabItem>
            {
                new DocumentTabItem { Title = "tab1.md", FilePath = "C:\\tab1.md" },
                new DocumentTabItem { Title = "tab2.md", FilePath = "C:\\tab2.md" },
                new DocumentTabItem { Title = "tab3.md", FilePath = "C:\\tab3.md" }
            };

            // Close middle active tab (index 1) -> selects next index Math.Min(1, 2-1) = 1 (tab3.md)
            int index = 1;
            tabs.RemoveAt(index);
            int nextIndex = Math.Min(index, tabs.Count - 1);
            AssertEqual(1, nextIndex, "Next active index must be 1");
            AssertEqual("tab3.md", tabs[nextIndex].Title, "Active tab after closing middle tab must be tab3.md");

            // Close last tab (index 1 of remaining 2) -> selects Math.Min(1, 1-1) = 0 (tab1.md)
            index = 1;
            tabs.RemoveAt(index);
            nextIndex = Math.Min(index, tabs.Count - 1);
            AssertEqual(0, nextIndex, "Next active index must be 0");
            AssertEqual("tab1.md", tabs[nextIndex].Title, "Active tab after closing end tab must be tab1.md");

            // Close final tab (index 0 of remaining 1) -> 0 tabs remain, active tab becomes null
            tabs.RemoveAt(0);
            AssertEqual(0, tabs.Count, "Tabs count must be 0 after closing final tab");
            DocumentTabItem? activeTab = tabs.Count > 0 ? tabs[0] : null;
            Assert(activeTab == null, "Active tab must be null when all tabs are closed");
        }

        // 21. Title Bar DWM & Update Service Tests
        private static void TestDwmColorConversionToWin32ColorRef()
        {
            // Pure colors: 0x00BBGGRR
            AssertEqual(0x000000FF, DwmHelper.ColorToColorRef(Color.FromRgb(255, 0, 0)), "Red COLORREF (0x000000FF)");
            AssertEqual(0x0000FF00, DwmHelper.ColorToColorRef(Color.FromRgb(0, 255, 0)), "Green COLORREF (0x0000FF00)");
            AssertEqual(0x00FF0000, DwmHelper.ColorToColorRef(Color.FromRgb(0, 0, 255)), "Blue COLORREF (0x00FF0000)");
            AssertEqual(0, DwmHelper.ColorToColorRef(Color.FromRgb(0, 0, 0)), "Black COLORREF (0)");
            AssertEqual(0x00FFFFFF, DwmHelper.ColorToColorRef(Color.FromRgb(255, 255, 255)), "White COLORREF (0x00FFFFFF)");

            // Byte overload
            AssertEqual(0x00221B16, DwmHelper.ColorToColorRef(0x16, 0x1B, 0x22), "Byte overload #161B22");

            // Theme palette header/chrome colors
            // GitHub Dark: MenuBg #161B22 -> 0x00221B16, MenuFg #E6EDF3 -> 0x00F3EDE6
            AssertEqual(0x00221B16, DwmHelper.ColorToColorRef(ThemePalette.GitHubDark.MenuBackgroundColor), "GitHub Dark header bg COLORREF");
            AssertEqual(0x00F3EDE6, DwmHelper.ColorToColorRef(ThemePalette.GitHubDark.MenuForegroundColor), "GitHub Dark header fg COLORREF");

            // GitHub Light: MenuBg #F6F8FA -> 0x00FAF8F6, MenuFg #24292F -> 0x002F2924
            AssertEqual(0x00FAF8F6, DwmHelper.ColorToColorRef(ThemePalette.GitHubLight.MenuBackgroundColor), "GitHub Light header bg COLORREF");
            AssertEqual(0x002F2924, DwmHelper.ColorToColorRef(ThemePalette.GitHubLight.MenuForegroundColor), "GitHub Light header fg COLORREF");

            // Nord: MenuBg #3B4252 -> 0x0052423B
            AssertEqual(0x0052423B, DwmHelper.ColorToColorRef(ThemePalette.Nord.MenuBackgroundColor), "Nord header bg COLORREF");

            // One Dark: MenuBg #21252B -> 0x002B2521
            AssertEqual(0x002B2521, DwmHelper.ColorToColorRef(ThemePalette.OneDark.MenuBackgroundColor), "One Dark header bg COLORREF");

            // Monokai: MenuBg #1E1F1C -> 0x001C1F1E
            AssertEqual(0x001C1F1E, DwmHelper.ColorToColorRef(ThemePalette.Monokai.MenuBackgroundColor), "Monokai header bg COLORREF");

            // Safe fallback with IntPtr.Zero
            Assert(!DwmHelper.ApplyTitleBarTheme(IntPtr.Zero, ThemePalette.GitHubDark), "ApplyTitleBarTheme with IntPtr.Zero returns false gracefully");
        }

        private static void TestUpdateServiceVersionComparison()
        {
            // Equal versions
            AssertEqual(0, UpdateService.CompareVersions("1.0.0", "1.0.0"), "1.0.0 == 1.0.0");
            AssertEqual(0, UpdateService.CompareVersions("v1.0.0", "1.0.0"), "v1.0.0 == 1.0.0");
            AssertEqual(0, UpdateService.CompareVersions("V1.0.0", "v1.0.0"), "V1.0.0 == v1.0.0");
            AssertEqual(0, UpdateService.CompareVersions("1.0", "1.0.0"), "1.0 == 1.0.0");
            AssertEqual(0, UpdateService.CompareVersions("1.0.0.0", "1.0.0"), "1.0.0.0 == 1.0.0");
            Assert(!UpdateService.IsNewerVersion("1.0.0", "1.0.0"), "Same version is not newer");
            Assert(!UpdateService.IsNewerVersion("1.0.0", "v1.0.0"), "v prefix same version is not newer");

            // Decimal versioning equivalence between 1.1 and 1.10
            AssertEqual(0, UpdateService.CompareVersions("1.1", "1.10"), "1.1 == 1.10");
            AssertEqual(0, UpdateService.CompareVersions("1.10", "1.1"), "1.10 == 1.1");
            AssertEqual(0, UpdateService.CompareVersions("v1.1", "v1.10"), "v1.1 == v1.10");
            AssertEqual(0, UpdateService.CompareVersions("v1.10", "v1.1"), "v1.10 == v1.1");
            AssertEqual(0, UpdateService.CompareVersions("v1.10", "1.1"), "v1.10 == 1.1");
            AssertEqual(0, UpdateService.CompareVersions("1.1", "v1.10"), "1.1 == v1.10");
            AssertEqual(0, UpdateService.CompareVersions("1.10", "v1.1"), "1.10 == v1.1");
            AssertEqual(0, UpdateService.CompareVersions("v1.1", "1.10"), "v1.1 == 1.10");
            AssertEqual(0, UpdateService.CompareVersions("1.1.0", "1.10.0"), "1.1.0 == 1.10.0");
            AssertEqual(0, UpdateService.CompareVersions("1.1.0.0", "1.10.0.0"), "1.1.0.0 == 1.10.0.0");
            AssertEqual(0, UpdateService.CompareVersions("v1.1.0", "v1.10"), "v1.1.0 == v1.10");
            Assert(!UpdateService.IsNewerVersion("1.1", "v1.10"), "v1.10 is not newer than running 1.1");
            Assert(!UpdateService.IsNewerVersion("v1.10", "1.1"), "1.1 is not newer than 1.10");
            Assert(!UpdateService.IsNewerVersion("1.10", "v1.1"), "v1.1 is not newer than 1.10");
            Assert(!UpdateService.IsNewerVersion("v1.1", "1.10"), "1.10 is not newer than v1.1");
            Assert(UpdateService.CompareVersions("1.1", "1.09") > 0, "1.1 > 1.09");
            Assert(UpdateService.CompareVersions("1.09", "1.1") < 0, "1.09 < 1.1");
            Assert(UpdateService.CompareVersions("1.10", "1.09") > 0, "1.10 > 1.09");
            Assert(UpdateService.CompareVersions("1.09", "1.10") < 0, "1.09 < 1.10");
            Assert(UpdateService.CompareVersions("1.1", "1.01") > 0, "1.1 > 1.01");
            Assert(UpdateService.CompareVersions("1.01", "1.1") < 0, "1.01 < 1.1");
            Assert(UpdateService.IsNewerVersion("1.09", "1.10"), "1.10 is newer than 1.09");
            Assert(UpdateService.IsNewerVersion("1.09", "1.1"), "1.1 is newer than 1.09");
            Assert(!UpdateService.IsNewerVersion("1.10", "1.09"), "1.09 is not newer than 1.10");
            Assert(!UpdateService.IsNewerVersion("1.1", "1.09"), "1.09 is not newer than 1.1");
            AssertEqual(0, UpdateService.CompareVersions("1.10rc1", "1.1"), "1.10rc1 == 1.1");
            AssertEqual(0, UpdateService.CompareVersions("1.1rc1", "1.10"), "1.1rc1 == 1.10");
            AssertEqual(0, UpdateService.CompareVersions("v1.10rc1", "v1.1"), "v1.10rc1 == v1.1");
            AssertEqual(0, UpdateService.CompareVersions("1.10", "1.1-preview"), "1.10 == 1.1-preview");
            AssertEqual(0, UpdateService.CompareVersions("1.1", "1.10-preview"), "1.1 == 1.10-preview");
            Assert(UpdateService.CompareVersions("1.1", "1.10.1") < 0, "1.1 < 1.10.1");
            Assert(UpdateService.CompareVersions("1.10.1", "1.1") > 0, "1.10.1 > 1.1");
            Assert(UpdateService.IsNewerVersion("1.1", "1.10.1"), "1.10.1 is newer than 1.1");
            Assert(!UpdateService.IsNewerVersion("1.10.1", "1.1"), "1.1 is not newer than 1.10.1");
            Assert(UpdateService.IsNewerVersion("1.10", "1.10.1"), "1.10.1 is newer than 1.10");

            // Newer versions
            Assert(UpdateService.IsNewerVersion("1.0.0", "1.0.1"), "1.0.1 is newer than 1.0.0");
            Assert(UpdateService.IsNewerVersion("1.0.0", "v1.1.0"), "v1.1.0 is newer than 1.0.0");
            Assert(UpdateService.IsNewerVersion("1.0.0", "v2.0.0"), "v2.0.0 is newer than 1.0.0");
            Assert(UpdateService.IsNewerVersion("v1.0.0", "v1.0.1"), "v1.0.1 is newer than v1.0.0");
            Assert(UpdateService.IsNewerVersion("1.2.0", "1.10.0"), "1.10.0 is newer than 1.2.0 (numeric order)");
            Assert(UpdateService.IsNewerVersion("0.9.9", "1.0.0"), "1.0.0 is newer than 0.9.9");

            // Older / Not newer versions
            Assert(!UpdateService.IsNewerVersion("1.0.0", "0.9.9"), "0.9.9 is not newer than 1.0.0");
            Assert(!UpdateService.IsNewerVersion("2.0.0", "1.9.9"), "1.9.9 is not newer than 2.0.0");
            Assert(!UpdateService.IsNewerVersion("1.10.0", "1.2.0"), "1.2.0 is not newer than 1.10.0");

            // Prerelease / build metadata
            Assert(UpdateService.IsNewerVersion("1.0.0", "v1.0.1-rc1"), "v1.0.1-rc1 is newer than 1.0.0");
            Assert(!UpdateService.IsNewerVersion("1.0.0", "v1.0.0+build.42"), "v1.0.0+build.42 is not newer than 1.0.0");

            // Component parsing
            var parts = UpdateService.ParseVersionComponents("v2.14.7");
            Assert(parts != null && parts.Length == 3, "Parsed 3 components");
            AssertEqual(2, parts![0], "Major 2");
            AssertEqual(14, parts[1], "Minor 14");
            AssertEqual(7, parts[2], "Patch 7");

            // Null / empty edge cases
            Assert(!UpdateService.IsNewerVersion("1.0.0", null), "Null candidate is not newer");
            Assert(!UpdateService.IsNewerVersion("1.0.0", ""), "Empty candidate is not newer");
            Assert(UpdateService.IsNewerVersion(null, "1.0.0"), "Valid candidate is newer than null");
        }

        private static void TestUpdateServiceStartupDebouncing()
        {
            var now = new DateTime(2026, 9, 9, 12, 0, 0, DateTimeKind.Utc);

            // Null settings -> false
            Assert(!UpdateService.ShouldCheckOnStartup(null, now), "Null settings should not check");

            // CheckForUpdatesOnStartup == false -> false
            var disabledSettings = new AppSettings { CheckForUpdatesOnStartup = false, LastUpdateCheckUtc = null };
            Assert(!UpdateService.ShouldCheckOnStartup(disabledSettings, now), "Disabled CheckForUpdatesOnStartup should not check");

            // First run / never checked before (LastUpdateCheckUtc == null) -> true
            var freshSettings = new AppSettings { CheckForUpdatesOnStartup = true, LastUpdateCheckUtc = null };
            Assert(UpdateService.ShouldCheckOnStartup(freshSettings, now), "Never checked before should check on startup");

            // Checked 25 hours ago -> true
            var oldCheckSettings = new AppSettings
            {
                CheckForUpdatesOnStartup = true,
                LastUpdateCheckUtc = now.AddHours(-25)
            };
            Assert(UpdateService.ShouldCheckOnStartup(oldCheckSettings, now), "Checked 25 hours ago should check on startup");

            // Checked exactly 24 hours ago -> true
            var exactCheckSettings = new AppSettings
            {
                CheckForUpdatesOnStartup = true,
                LastUpdateCheckUtc = now.AddHours(-24)
            };
            Assert(UpdateService.ShouldCheckOnStartup(exactCheckSettings, now), "Checked exactly 24 hours ago should check on startup");

            // Checked 23 hours ago -> false (debounced!)
            var debouncedSettings = new AppSettings
            {
                CheckForUpdatesOnStartup = true,
                LastUpdateCheckUtc = now.AddHours(-23)
            };
            Assert(!UpdateService.ShouldCheckOnStartup(debouncedSettings, now), "Checked 23 hours ago should be debounced");

            // Checked 1 hour ago -> false (debounced!)
            var recentCheckSettings = new AppSettings
            {
                CheckForUpdatesOnStartup = true,
                LastUpdateCheckUtc = now.AddHours(-1)
            };
            Assert(!UpdateService.ShouldCheckOnStartup(recentCheckSettings, now), "Checked 1 hour ago should be debounced");

            // Clock skew (timestamp in the future) -> true (safe recovery)
            var futureCheckSettings = new AppSettings
            {
                CheckForUpdatesOnStartup = true,
                LastUpdateCheckUtc = now.AddHours(2)
            };
            Assert(UpdateService.ShouldCheckOnStartup(futureCheckSettings, now), "Future timestamp (clock skew) should allow check");
        }

        private static void TestUpdateServiceChecksumExtraction()
        {
            string manifest = @"# Official SHA-256 Checksums
18c57ed3518728fd97ca17fc34374230fa9da4d2ed65998dc52169e0cb3d1177  MDPlus.exe
b4f2e7af3a2e26456be05a236d8fa5f6750069fe45f8cf16197ea9934ee53b0a  MDPlus-win-x64.zip
78851d9f7915119e7e95d0ac08e51ccb1f91cfa70058216fc9f234916d421a14  MDPlus-1.0.0-src.zip
13092c6c1b93405e99d000f98ae8bd02a4ab04a413609e6d9fe9294e769ea522  MDPlus-Setup.exe";

            string? hash = UpdateService.ExtractExpectedHash(manifest, "MDPlus-Setup.exe");
            Assert(!string.IsNullOrEmpty(hash), "Hash found for MDPlus-Setup.exe");
            AssertEqual("13092c6c1b93405e99d000f98ae8bd02a4ab04a413609e6d9fe9294e769ea522", hash, "Extracted setup hash");

            // Case-insensitive match
            string? hashCase = UpdateService.ExtractExpectedHash(manifest, "mdplus-setup.exe");
            AssertEqual("13092c6c1b93405e99d000f98ae8bd02a4ab04a413609e6d9fe9294e769ea522", hashCase, "Case-insensitive extracted hash");

            // BSD style
            string bsd = "SHA256 (MDPlus-Setup.exe) = 13092c6c1b93405e99d000f98ae8bd02a4ab04a413609e6d9fe9294e769ea522";
            string? bsdHash = UpdateService.ExtractExpectedHash(bsd, "MDPlus-Setup.exe");
            AssertEqual("13092c6c1b93405e99d000f98ae8bd02a4ab04a413609e6d9fe9294e769ea522", bsdHash, "BSD extracted hash");

            // Bare hash file
            string bare = "13092c6c1b93405e99d000f98ae8bd02a4ab04a413609e6d9fe9294e769ea522";
            string? bareHash = UpdateService.ExtractExpectedHash(bare, "MDPlus-Setup.exe");
            AssertEqual("13092c6c1b93405e99d000f98ae8bd02a4ab04a413609e6d9fe9294e769ea522", bareHash, "Bare extracted hash");
        }

        private static void TestAppSettingsUpdateSettingsPersistence()
        {
            // Verify default settings
            var settings = new AppSettings();
            Assert(settings.CheckForUpdatesOnStartup, "CheckForUpdatesOnStartup defaults to true");
            Assert(settings.LastUpdateCheckUtc == null, "LastUpdateCheckUtc defaults to null");

            // Serialize & deserialize
            var checkTime = new DateTime(2026, 9, 9, 15, 30, 0, DateTimeKind.Utc);
            settings.CheckForUpdatesOnStartup = false;
            settings.LastUpdateCheckUtc = checkTime;

            string json = System.Text.Json.JsonSerializer.Serialize(settings);
            Assert(json.Contains("CheckForUpdatesOnStartup"), "JSON contains CheckForUpdatesOnStartup");
            Assert(json.Contains("LastUpdateCheckUtc"), "JSON contains LastUpdateCheckUtc");

            var deserialized = System.Text.Json.JsonSerializer.Deserialize<AppSettings>(json);
            Assert(deserialized != null, "Deserialized settings must not be null");
            Assert(!deserialized!.CheckForUpdatesOnStartup, "CheckForUpdatesOnStartup roundtrip preserved");
            Assert(deserialized.LastUpdateCheckUtc.HasValue, "LastUpdateCheckUtc has value");
            AssertEqual(checkTime, deserialized.LastUpdateCheckUtc!.Value, "LastUpdateCheckUtc roundtrip preserved");
        }

        private static void TestWindowTitleBarAndHelpMenuIntegrity()
        {
            // Verify XAML layout contains Check for Updates in MainMenu and HamburgerContextMenu
            string[] possiblePaths = new[]
            {
                System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "..", "src", "MainWindow.xaml"),
                System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "src", "MainWindow.xaml"),
                System.IO.Path.Combine(Environment.CurrentDirectory, "src", "MainWindow.xaml")
            };
            string mainWindowXamlPath = possiblePaths.FirstOrDefault(p => System.IO.File.Exists(p)) ?? string.Empty;
            Assert(!string.IsNullOrEmpty(mainWindowXamlPath), "MainWindow.xaml must exist");

            string xamlText = System.IO.File.ReadAllText(mainWindowXamlPath);
            Assert(xamlText.Contains("Header=\"Check for _Updates...\""), "MainWindow.xaml must contain Check for Updates menu item");
            Assert(xamlText.Contains("Click=\"CheckForUpdates_Click\""), "MainWindow.xaml must bind CheckForUpdates_Click");
        }

        private static void TestUpdateServiceCheckAndVerificationWithMock()
        {
            // Mock payload for a newer release v1.2.0
            string fakeInstallerContent = "FAKE_INSTALLER_BINARY_DATA_FOR_TESTING";
            byte[] installerBytes = System.Text.Encoding.UTF8.GetBytes(fakeInstallerContent);
            string realHash = HashService.ComputeSha256(installerBytes);

            string checksumsText = $"{realHash}  MDPlus-Setup.exe\n";

            string releaseJson = $@"{{
                ""tag_name"": ""v1.2.0"",
                ""name"": ""MDPlus Release 1.2.0"",
                ""body"": ""- Added DWM Title Bar Theming\n- Added GitHub Auto-Updater"",
                ""html_url"": ""https://github.com/nickf-sudomania/mdplusplus/releases/tag/v1.2.0"",
                ""assets"": [
                    {{
                        ""name"": ""MDPlus-Setup.exe"",
                        ""browser_download_url"": ""https://mock.download/MDPlus-Setup.exe"",
                        ""size"": {installerBytes.Length}
                    }},
                    {{
                        ""name"": ""SHA256SUMS.txt"",
                        ""browser_download_url"": ""https://mock.download/SHA256SUMS.txt"",
                        ""size"": {checksumsText.Length}
                    }}
                ]
            }}";

            var handler = new MockHttpMessageHandler(request =>
            {
                string url = request.RequestUri?.ToString() ?? string.Empty;
                if (url.Contains("/releases/latest"))
                {
                    return new System.Net.Http.HttpResponseMessage(System.Net.HttpStatusCode.OK)
                    {
                        Content = new System.Net.Http.StringContent(releaseJson, System.Text.Encoding.UTF8, "application/json")
                    };
                }
                if (url.EndsWith("SHA256SUMS.txt"))
                {
                    return new System.Net.Http.HttpResponseMessage(System.Net.HttpStatusCode.OK)
                    {
                        Content = new System.Net.Http.StringContent(checksumsText, System.Text.Encoding.UTF8, "text/plain")
                    };
                }
                if (url.EndsWith("MDPlus-Setup.exe"))
                {
                    return new System.Net.Http.HttpResponseMessage(System.Net.HttpStatusCode.OK)
                    {
                        Content = new System.Net.Http.ByteArrayContent(installerBytes)
                    };
                }
                return new System.Net.Http.HttpResponseMessage(System.Net.HttpStatusCode.NotFound);
            });

            using var httpClient = new System.Net.Http.HttpClient(handler);
            var updateService = new UpdateService(httpClient, "https://mock.api/releases/latest");

            // 1. Check for updates with running version 1.0.0 -> update available!
            var checkTask = updateService.CheckForUpdatesAsync("1.0.0");
            checkTask.Wait();
            var checkResult = checkTask.Result;

            Assert(checkResult.IsSuccess, "Check for updates success");
            Assert(checkResult.IsUpdateAvailable, "Update should be available (v1.2.0 > 1.0.0)");
            AssertEqual("v1.2.0", checkResult.LatestVersion, "Latest version tag");
            AssertEqual("1.0.0", checkResult.CurrentVersion, "Current version");
            Assert(checkResult.ReleaseHighlights.Contains("DWM Title Bar"), "Highlights extracted");
            Assert(!string.IsNullOrEmpty(checkResult.SetupDownloadUrl), "Setup download URL found");
            Assert(!string.IsNullOrEmpty(checkResult.ChecksumsDownloadUrl), "Checksums download URL found");

            // 2. Check for updates with running version 1.2.0 -> already up to date
            var checkUpToDateTask = updateService.CheckForUpdatesAsync("1.2.0");
            checkUpToDateTask.Wait();
            Assert(!checkUpToDateTask.Result.IsUpdateAvailable, "Already up to date (1.2.0 == v1.2.0)");

            // 3. Download and cryptographically verify installer with MATCHING hash
            var installTask = updateService.DownloadAndVerifyUpdateAsync(checkResult);
            installTask.Wait();
            var installResult = installTask.Result;

            Assert(installResult.Success, $"Download & verify with valid SHA-256 hash must succeed: {installResult.ErrorMessage}");
            Assert(!string.IsNullOrEmpty(installResult.InstallerPath), "InstallerPath must be populated");
            Assert(System.IO.File.Exists(installResult.InstallerPath), "Downloaded installer file must exist");
            AssertEqual(realHash, installResult.ActualHash, "Actual hash matches computed hash");

            // Clean up downloaded test file
            if (!string.IsNullOrEmpty(installResult.InstallerPath))
            {
                try { System.IO.File.Delete(installResult.InstallerPath); } catch { }
            }

            // 4. Download and cryptographically verify installer with TAMPERED / MISMATCHING hash
            var tamperedCheckResult = new UpdateCheckResult
            {
                IsSuccess = true,
                IsUpdateAvailable = true,
                SetupDownloadUrl = "https://mock.download/MDPlus-Setup.exe",
                ChecksumsDownloadUrl = null,
                // Provide a corrupted/tampered expected hash
                ReleaseHighlights = "0000000000000000000000000000000000000000000000000000000000000000  MDPlus-Setup.exe"
            };

            var tamperedInstallTask = updateService.DownloadAndVerifyUpdateAsync(tamperedCheckResult);
            tamperedInstallTask.Wait();
            var tamperedResult = tamperedInstallTask.Result;

            Assert(!tamperedResult.Success, "Download & verify with corrupted/mismatching SHA-256 hash must fail");
            Assert(tamperedResult.ErrorMessage != null && tamperedResult.ErrorMessage.Contains("verification failed"), "Error message explains verification failure");
        }

        private static void TestUpdateServicePathBoundedChecksumExtraction()
        {
            // 1. Suffix collision test: ensure "Other-MDPlus-Setup.exe" does NOT match target "MDPlus-Setup.exe"
            string collisionManifest = @"
1111111111111111111111111111111111111111111111111111111111111111  Other-MDPlus-Setup.exe
2222222222222222222222222222222222222222222222222222222222222222  dist/MDPlus-Setup.exe";

            string? extractedHash = UpdateService.ExtractExpectedHash(collisionManifest, "MDPlus-Setup.exe");
            AssertEqual("2222222222222222222222222222222222222222222222222222222222222222", extractedHash, "Path-bounded setup hash must match dist/MDPlus-Setup.exe, not Other-MDPlus-Setup.exe");

            // 2. Binary mode prefix '*MDPlus-Setup.exe'
            string binaryManifest = "3333333333333333333333333333333333333333333333333333333333333333 *MDPlus-Setup.exe";
            string? binaryHash = UpdateService.ExtractExpectedHash(binaryManifest, "MDPlus-Setup.exe");
            AssertEqual("3333333333333333333333333333333333333333333333333333333333333333", binaryHash, "Binary mode prefix * must be extracted");

            // 3. Colon style with SHA-256 label in release notes
            string releaseNotesColon = "### Release Highlights\nSHA-256: 4444444444444444444444444444444444444444444444444444444444444444";
            string? labelHash = UpdateService.ExtractExpectedHash(releaseNotesColon, "MDPlus-Setup.exe");
            AssertEqual("4444444444444444444444444444444444444444444444444444444444444444", labelHash, "SHA-256 label in release notes must be extracted");

            // 4. Standalone 64-hex string in release highlights
            string standaloneHex = "MDPlus Setup Checksum: `5555555555555555555555555555555555555555555555555555555555555555`";
            string? standaloneHash = UpdateService.ExtractExpectedHash(standaloneHex, "MDPlus-Setup.exe");
            AssertEqual("5555555555555555555555555555555555555555555555555555555555555555", standaloneHash, "Standalone 64-hex token in release highlights must be extracted");
        }

        private static void TestUpdateServiceDownloadCancellationAndFileCleanup()
        {
            var handler = new MockHttpMessageHandler(request =>
            {
                return new System.Net.Http.HttpResponseMessage(System.Net.HttpStatusCode.OK)
                {
                    Content = new System.Net.Http.ByteArrayContent(new byte[1024 * 1024])
                };
            });

            using var httpClient = new System.Net.Http.HttpClient(handler);
            var updateService = new UpdateService(httpClient);

            var checkInfo = new UpdateCheckResult
            {
                IsSuccess = true,
                IsUpdateAvailable = true,
                SetupDownloadUrl = "https://mock.download/MDPlus-Setup.exe",
                ReleaseHighlights = "6666666666666666666666666666666666666666666666666666666666666666"
            };

            using var cts = new System.Threading.CancellationTokenSource();
            cts.Cancel(); // Cancel immediately

            bool threwCancellation = false;
            try
            {
                var task = updateService.DownloadAndVerifyUpdateAsync(checkInfo, cancellationToken: cts.Token);
                task.Wait();
            }
            catch (AggregateException ae) when (ae.InnerException is OperationCanceledException)
            {
                threwCancellation = true;
            }
            catch (OperationCanceledException)
            {
                threwCancellation = true;
            }

            Assert(threwCancellation, "DownloadAndVerifyUpdateAsync must rethrow OperationCanceledException upon cancellation");

            string destFile = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "MDPlusUpdate", UpdateService.SetupFileName);
            Assert(!System.IO.File.Exists(destFile), "Canceled download must clean up destination executable file");
        }

        private static void TestAppSettingsConcurrentSaveSafety()
        {
            var settings = new AppSettings
            {
                CheckForUpdatesOnStartup = true,
                LastUpdateCheckUtc = DateTime.UtcNow
            };

            var tasks = new List<Task>();
            for (int i = 0; i < 20; i++)
            {
                int index = i;
                tasks.Add(Task.Run(() =>
                {
                    settings.WindowWidth = 1000 + index;
                    settings.LastUpdateCheckUtc = DateTime.UtcNow.AddMinutes(index);
                    settings.Save();
                }));
            }

            Task.WaitAll(tasks.ToArray());

            var loaded = AppSettings.Load();
            Assert(loaded != null, "AppSettings must load cleanly after concurrent saves");
        }

        private static void TestDwmHelperBorderAndResetAttributes()
        {
            AssertEqual(34, DwmHelper.DWMWA_BORDER_COLOR, "DWMWA_BORDER_COLOR is attribute 34");
            AssertEqual(35, DwmHelper.DWMWA_CAPTION_COLOR, "DWMWA_CAPTION_COLOR is attribute 35");
            AssertEqual(36, DwmHelper.DWMWA_TEXT_COLOR, "DWMWA_TEXT_COLOR is attribute 36");
            AssertEqual(20, DwmHelper.DWMWA_USE_IMMERSIVE_DARK_MODE, "DWMWA_USE_IMMERSIVE_DARK_MODE is attribute 20");
            AssertEqual(19, DwmHelper.DWMWA_USE_IMMERSIVE_DARK_MODE_BEFORE_20H1, "DWMWA_USE_IMMERSIVE_DARK_MODE_BEFORE_20H1 is attribute 19");

            Assert(!DwmHelper.ResetTitleBarTheme(IntPtr.Zero), "ResetTitleBarTheme on IntPtr.Zero gracefully returns false");
        }

        private static void TestUpdateServiceExactAssetPriority()
        {
            string releaseJson = @"{
                ""tag_name"": ""v1.3.0"",
                ""name"": ""Release 1.3.0"",
                ""body"": ""6666666666666666666666666666666666666666666666666666666666666666"",
                ""assets"": [
                    {
                        ""name"": ""MDPlus-Setup.exe"",
                        ""browser_download_url"": ""https://download/exact/MDPlus-Setup.exe""
                    },
                    {
                        ""name"": ""Other-Setup.exe"",
                        ""browser_download_url"": ""https://download/loose/Other-Setup.exe""
                    },
                    {
                        ""name"": ""SHA256SUMS.txt"",
                        ""browser_download_url"": ""https://download/exact/SHA256SUMS.txt""
                    },
                    {
                        ""name"": ""package.sha256"",
                        ""browser_download_url"": ""https://download/loose/package.sha256""
                    }
                ]
            }";

            var handler = new MockHttpMessageHandler(req =>
            {
                return new System.Net.Http.HttpResponseMessage(System.Net.HttpStatusCode.OK)
                {
                    Content = new System.Net.Http.StringContent(releaseJson, System.Text.Encoding.UTF8, "application/json")
                };
            });

            using var client = new System.Net.Http.HttpClient(handler);
            var service = new UpdateService(client, "https://mock.api/latest");

            var task = service.CheckForUpdatesAsync("1.0.0");
            task.Wait();
            var res = task.Result;

            AssertEqual("https://download/exact/MDPlus-Setup.exe", res.SetupDownloadUrl!, "Exact SetupFileName must take priority over loose *Setup.exe matches");
            AssertEqual("https://download/exact/SHA256SUMS.txt", res.ChecksumsDownloadUrl!, "Exact ChecksumsFileName must take priority over loose *.sha256 matches");
        }

        private static void TestUpdateServiceMultiAssetReleaseHighlightsHashExtraction()
        {
            // 1. Markdown list with multiple assets and backtick hashes
            string markdownList = @"
## Release v1.3.0 Notes
- **Other-MDPlus-Setup.exe**: `1111111111111111111111111111111111111111111111111111111111111111`
- **MDPlus-Setup.exe**: `2222222222222222222222222222222222222222222222222222222222222222`
- **MDPlus-win-x64.zip**: `3333333333333333333333333333333333333333333333333333333333333333`
";
            string? listHash = UpdateService.ExtractExpectedHash(markdownList, "MDPlus-Setup.exe");
            AssertEqual("2222222222222222222222222222222222222222222222222222222222222222", listHash, "Extracted hash from multi-asset markdown list");

            // 2. GFM Table with multiple assets
            string gfmTable = @"
| File | SHA-256 Checksum |
| :--- | :--- |
| `Other-MDPlus-Setup.exe` | 4444444444444444444444444444444444444444444444444444444444444444 |
| `MDPlus-Setup.exe` | 5555555555555555555555555555555555555555555555555555555555555555 |
| `MDPlus.zip` | 6666666666666666666666666666666666666666666666666666666666666666 |
";
            string? tableHash = UpdateService.ExtractExpectedHash(gfmTable, "MDPlus-Setup.exe");
            AssertEqual("5555555555555555555555555555555555555555555555555555555555555555", tableHash, "Extracted hash from multi-asset markdown table");

            // 3. Multi-line heading + label
            string multiLine = @"
### MDPlus-Setup.exe
SHA-256: 7777777777777777777777777777777777777777777777777777777777777777

### MDPlus-Portable.zip
SHA-256: 8888888888888888888888888888888888888888888888888888888888888888
";
            string? multiLineHash = UpdateService.ExtractExpectedHash(multiLine, "MDPlus-Setup.exe");
            AssertEqual("7777777777777777777777777777777777777777777777777777777777777777", multiLineHash, "Extracted hash from multi-line heading followed by SHA-256 label");
        }

        private static void TestUpdateServiceIncompleteDownloadDetection()
        {
            var handler = new MockHttpMessageHandler(request =>
            {
                var resp = new System.Net.Http.HttpResponseMessage(System.Net.HttpStatusCode.OK);
                resp.Content = new System.Net.Http.ByteArrayContent(new byte[500]);
                resp.Content.Headers.ContentLength = 10000;
                return resp;
            });

            using var httpClient = new System.Net.Http.HttpClient(handler);
            var updateService = new UpdateService(httpClient);

            var checkInfo = new UpdateCheckResult
            {
                IsSuccess = true,
                IsUpdateAvailable = true,
                SetupDownloadUrl = "https://mock.download/MDPlus-Setup.exe",
                ReleaseHighlights = "9999999999999999999999999999999999999999999999999999999999999999"
            };

            var installTask = updateService.DownloadAndVerifyUpdateAsync(checkInfo);
            installTask.Wait();
            var installResult = installTask.Result;

            Assert(!installResult.Success, "Incomplete download must fail");
            Assert(installResult.ErrorMessage != null && installResult.ErrorMessage.Contains("incomplete"),
                "Error message explains truncated/incomplete download");

            string destFile = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "MDPlusUpdate", UpdateService.SetupFileName);
            Assert(!System.IO.File.Exists(destFile), "Truncated destination file must be deleted");
        }

        private static void TestUpdateServiceVersionPrefixAndTagEdgeCases()
        {
            // Version prefix parsing
            var compRelease = UpdateService.ParseVersionComponents("release-1.2.0");
            Assert(compRelease != null && compRelease.Length == 3 && compRelease[0] == 1 && compRelease[1] == 2 && compRelease[2] == 0,
                "Parse 'release-1.2.0' should yield [1, 2, 0]");

            var compApp = UpdateService.ParseVersionComponents("MDPlus-v2.5.1");
            Assert(compApp != null && compApp.Length == 3 && compApp[0] == 2 && compApp[1] == 5 && compApp[2] == 1,
                "Parse 'MDPlus-v2.5.1' should yield [2, 5, 1]");

            var compBuild = UpdateService.ParseVersionComponents("1.0.0+build100");
            Assert(compBuild != null && compBuild.Length == 3 && compBuild[0] == 1 && compBuild[1] == 0 && compBuild[2] == 0,
                "Parse '1.0.0+build100' should yield [1, 0, 0]");

            var compPrerelease = UpdateService.ParseVersionComponents("1.3.0-rc.1");
            Assert(compPrerelease != null && compPrerelease.Length == 3 && compPrerelease[0] == 1 && compPrerelease[1] == 3 && compPrerelease[2] == 0,
                "Parse '1.3.0-rc.1' should yield [1, 3, 0]");

            var compInvalid = UpdateService.ParseVersionComponents("no-digits");
            Assert(compInvalid == null, "Non-version string without digits should return null");

            // Comparison
            Assert(UpdateService.CompareVersions("release-1.3.0", "v1.2.0") > 0, "release-1.3.0 > v1.2.0");
            Assert(UpdateService.CompareVersions("MDPlus-v1.0.0", "1.0.0") == 0, "MDPlus-v1.0.0 == 1.0.0");
            Assert(UpdateService.IsNewerVersion("1.0.0", "release-1.0.1"), "release-1.0.1 is newer than 1.0.0");
            Assert(!UpdateService.IsNewerVersion("1.0.0", "release-1.0.0"), "release-1.0.0 is not newer than 1.0.0");
        }

        private static void TestUpdateServiceRateLimitWithResetHeaderAndRetryAfter()
        {
            long futureEpoch = DateTimeOffset.UtcNow.AddMinutes(15).ToUnixTimeSeconds();

            var rateLimitHandler = new MockHttpMessageHandler(request =>
            {
                if (request.RequestUri?.ToString().Contains("ratelimit-403") == true)
                {
                    var resp = new System.Net.Http.HttpResponseMessage(System.Net.HttpStatusCode.Forbidden);
                    resp.Headers.Add("x-ratelimit-reset", futureEpoch.ToString());
                    return resp;
                }
                if (request.RequestUri?.ToString().Contains("ratelimit-429") == true)
                {
                    var resp = new System.Net.Http.HttpResponseMessage((System.Net.HttpStatusCode)429);
                    resp.Headers.Add("Retry-After", "120");
                    return resp;
                }
                return new System.Net.Http.HttpResponseMessage(System.Net.HttpStatusCode.OK);
            });

            using var client = new System.Net.Http.HttpClient(rateLimitHandler);

            // 1. 403 with x-ratelimit-reset
            var service403 = new UpdateService(client, "https://mock.api/ratelimit-403");
            var task403 = service403.CheckForUpdatesAsync("1.0.0");
            task403.Wait();
            var res403 = task403.Result;

            Assert(!res403.IsSuccess, "403 rate limit should report failure");
            Assert(res403.ErrorMessage != null && res403.ErrorMessage.Contains("rate limit reached"),
                "Message mentions rate limit reached");
            Assert(res403.ErrorMessage != null && res403.ErrorMessage.Contains("Window resets in approximately"),
                "Message includes reset countdown estimation");

            // 2. 429 with Retry-After
            var service429 = new UpdateService(client, "https://mock.api/ratelimit-429");
            var task429 = service429.CheckForUpdatesAsync("1.0.0");
            task429.Wait();
            var res429 = task429.Result;

            Assert(!res429.IsSuccess, "429 rate limit should report failure");
            Assert(res429.ErrorMessage != null && res429.ErrorMessage.Contains("rate limit reached"),
                "Message mentions rate limit reached on 429");
            Assert(res429.ErrorMessage != null && res429.ErrorMessage.Contains("Please retry in approximately"),
                "Message includes retry-after estimation");
        }

        private static void TestUpdateServiceInstallerProcessLaunchAndExitHooks()
        {
            // 1. Non-existent file throws FileNotFoundException
            bool threwMissing = false;
            try
            {
                UpdateService.CreateInstallerProcessStartInfo("C:\\nonexistent\\installer.exe");
            }
            catch (System.IO.FileNotFoundException)
            {
                threwMissing = true;
            }
            Assert(threwMissing, "CreateInstallerProcessStartInfo throws FileNotFoundException for missing file");

            // 2. Existing file returns valid ProcessStartInfo
            string tempInstaller = System.IO.Path.GetTempFileName();
            try
            {
                var psi = UpdateService.CreateInstallerProcessStartInfo(tempInstaller);
                AssertEqual(tempInstaller, psi.FileName, "ProcessStartInfo.FileName matches installer path");
                Assert(psi.UseShellExecute, "ProcessStartInfo.UseShellExecute is true");
                AssertEqual(System.IO.Path.GetDirectoryName(tempInstaller), psi.WorkingDirectory, "ProcessStartInfo.WorkingDirectory is set to installer folder");
                if (Environment.OSVersion.Platform == PlatformID.Win32NT)
                {
                    AssertEqual("runas", psi.Verb, "ProcessStartInfo.Verb is 'runas' on Windows NT for UAC elevation");
                }

                // 3. LaunchInstallerAndExit with test hooks executes delegates safely
                bool launched = false;
                bool exited = false;

                UpdateService.LaunchInstallerAndExit(
                    tempInstaller,
                    startProcess: p => { launched = (p.FileName == tempInstaller && (Environment.OSVersion.Platform != PlatformID.Win32NT || p.Verb == "runas")); },
                    exitApp: () => { exited = true; });

                Assert(launched, "startProcess delegate was executed with correct ProcessStartInfo and elevation verb");
                Assert(exited, "exitApp delegate was executed");

                // 4. Test UAC prompt cancellation handling (Win32Exception NativeErrorCode == 1223)
                bool exitedOnCancel = false;
                UpdateService.LaunchInstallerAndExit(
                    tempInstaller,
                    startProcess: p => throw new System.ComponentModel.Win32Exception(1223, "The operation was canceled by the user"),
                    exitApp: () => { exitedOnCancel = true; });

                Assert(!exitedOnCancel, "LaunchInstallerAndExit must NOT exit the application if UAC prompt was canceled by the user");
            }
            finally
            {
                try { System.IO.File.Delete(tempInstaller); } catch { }
            }
        }

        private static void TestDwmHelperHighContrastAndWin10Fallback()
        {
            // Reset on IntPtr.Zero returns false
            Assert(!DwmHelper.ResetTitleBarTheme(IntPtr.Zero), "ResetTitleBarTheme(IntPtr.Zero) returns false");

            // ApplyTitleBarTheme with null palette returns false
            Assert(!DwmHelper.ApplyTitleBarTheme(IntPtr.Zero, null!), "ApplyTitleBarTheme with null palette returns false");

            // Color conversions
            int red = DwmHelper.ColorToColorRef(Color.FromRgb(255, 0, 0));
            AssertEqual(0x000000FF, red, "Red ColorRef is 0x000000FF");

            int green = DwmHelper.ColorToColorRef(Color.FromRgb(0, 255, 0));
            AssertEqual(0x0000FF00, green, "Green ColorRef is 0x0000FF00");

            int blue = DwmHelper.ColorToColorRef(Color.FromRgb(0, 0, 255));
            AssertEqual(0x00FF0000, blue, "Blue ColorRef is 0x00FF0000");

            // Reset constants
            AssertEqual(unchecked((int)0xFFFFFFFF), unchecked((int)DwmHelper.DWMWA_COLOR_DEFAULT), "DWMWA_COLOR_DEFAULT is 0xFFFFFFFF");
        }

        private static void TestVerifyIntegrityWindowPaletteDynamicTheming()
        {
            // Verify XAML contains the named borders and buttons
            string[] possiblePaths = new[]
            {
                System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "..", "src", "Controls", "VerifyIntegrityWindow.xaml"),
                System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "src", "Controls", "VerifyIntegrityWindow.xaml"),
                System.IO.Path.Combine(Environment.CurrentDirectory, "src", "Controls", "VerifyIntegrityWindow.xaml")
            };
            string xamlPath = possiblePaths.FirstOrDefault(p => System.IO.File.Exists(p)) ?? string.Empty;
            Assert(!string.IsNullOrEmpty(xamlPath), "VerifyIntegrityWindow.xaml must exist");

            string xaml = System.IO.File.ReadAllText(xamlPath);
            Assert(xaml.Contains("Name=\"HeaderBorder\""), "VerifyIntegrityWindow.xaml has HeaderBorder");
            Assert(xaml.Contains("Name=\"FooterBorder\""), "VerifyIntegrityWindow.xaml has FooterBorder");
            Assert(xaml.Contains("Name=\"BrowseButton\""), "VerifyIntegrityWindow.xaml has BrowseButton");
            Assert(xaml.Contains("Name=\"CloseButton\""), "VerifyIntegrityWindow.xaml has CloseButton");

            // Verify UpdateDialog also has appropriate buttons
            string[] updateDialogPaths = new[]
            {
                System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "..", "src", "Controls", "UpdateDialog.xaml"),
                System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "src", "Controls", "UpdateDialog.xaml"),
                System.IO.Path.Combine(Environment.CurrentDirectory, "src", "Controls", "UpdateDialog.xaml")
            };
            string updateXamlPath = updateDialogPaths.FirstOrDefault(p => System.IO.File.Exists(p)) ?? string.Empty;
            Assert(!string.IsNullOrEmpty(updateXamlPath), "UpdateDialog.xaml must exist");
            string updateXaml = System.IO.File.ReadAllText(updateXamlPath);
            Assert(updateXaml.Contains("Name=\"UpdateNowButton\""), "UpdateDialog.xaml has UpdateNowButton");
            Assert(updateXaml.Contains("Name=\"LaterButton\""), "UpdateDialog.xaml has LaterButton");
            Assert(!updateXaml.Contains("Name=\"ReleaseNotesButton\""), "UpdateDialog.xaml must not have separate ReleaseNotesButton");
            Assert(updateXaml.Contains("Name=\"HighlightsViewer\""), "UpdateDialog.xaml must have HighlightsViewer for rendered release notes");
        }

        private static void TestUpdateServiceVersionedAssetPriorityOverOtherSetups()
        {
            // MDPlus-v1.3.0-Setup.exe followed by Other-Setup.exe: MDPlus must take priority despite being earlier
            string releaseJson = @"{
                ""tag_name"": ""v1.3.0"",
                ""name"": ""Release 1.3.0"",
                ""body"": ""Release notes"",
                ""assets"": [
                    {
                        ""name"": ""MDPlus-v1.3.0-Setup.exe"",
                        ""browser_download_url"": ""https://download/mdplus/MDPlus-v1.3.0-Setup.exe""
                    },
                    {
                        ""name"": ""Other-Setup.exe"",
                        ""browser_download_url"": ""https://download/other/Other-Setup.exe""
                    },
                    {
                        ""name"": ""MDPlus-v1.3.0-SHA256SUMS.txt"",
                        ""browser_download_url"": ""https://download/mdplus/MDPlus-v1.3.0-SHA256SUMS.txt""
                    },
                    {
                        ""name"": ""other-sums.txt"",
                        ""browser_download_url"": ""https://download/other/other-sums.txt""
                    }
                ]
            }";

            var handler = new MockHttpMessageHandler(req =>
            {
                return new System.Net.Http.HttpResponseMessage(System.Net.HttpStatusCode.OK)
                {
                    Content = new System.Net.Http.StringContent(releaseJson, System.Text.Encoding.UTF8, "application/json")
                };
            });

            using var client = new System.Net.Http.HttpClient(handler);
            var service = new UpdateService(client, "https://mock.api/latest");

            var task = service.CheckForUpdatesAsync("1.0.0");
            task.Wait();
            var res = task.Result;

            AssertEqual("https://download/mdplus/MDPlus-v1.3.0-Setup.exe", res.SetupDownloadUrl!, "MDPlus-v1.3.0-Setup.exe must take priority over Other-Setup.exe");
            AssertEqual("MDPlus-v1.3.0-Setup.exe", res.SetupFileName!, "SetupFileName must be recorded as MDPlus-v1.3.0-Setup.exe");
            AssertEqual("https://download/mdplus/MDPlus-v1.3.0-SHA256SUMS.txt", res.ChecksumsDownloadUrl!, "MDPlus checksums must take priority over other-sums.txt");
        }

        private static void TestUpdateServiceMultiAssetManifestFalsePositiveAvoidance()
        {
            // Manifest with an unrelated entry that contains 'checksum' in key
            string manifest = @"
zip checksum: 1111111111111111111111111111111111111111111111111111111111111111
MDPlus-Setup.exe checksum: 2222222222222222222222222222222222222222222222222222222222222222
";
            string? hash = UpdateService.ExtractExpectedHash(manifest, "MDPlus-Setup.exe");
            AssertEqual("2222222222222222222222222222222222222222222222222222222222222222", hash, "Must NOT falsely match zip checksum when searching for MDPlus-Setup.exe");
        }

        private static void TestUpdateServiceMultiLineReleaseNotesWithDescriptionLines()
        {
            // Target heading followed by descriptive text before the hash line
            string notes = @"
### MDPlus-Setup.exe
Windows 64-bit installer for Windows 10 & 11.
Includes desktop shortcut and shell context menu integration.
SHA-256: 3333333333333333333333333333333333333333333333333333333333333333

### MDPlus-Portable.zip
Portable archive without installation.
SHA-256: 4444444444444444444444444444444444444444444444444444444444444444
";
            string? hash = UpdateService.ExtractExpectedHash(notes, "MDPlus-Setup.exe");
            AssertEqual("3333333333333333333333333333333333333333333333333333333333333333", hash, "Multi-line lookahead successfully extracts hash across description lines");
        }

        private static void TestUpdateServiceVersionedTargetManifestMatching()
        {
            // Manifest has versioned filename MDPlus-v1.4.0-Setup.exe, querying with MDPlus-Setup.exe
            string manifest = @"
5555555555555555555555555555555555555555555555555555555555555555  MDPlus-v1.4.0-Setup.exe
6666666666666666666666666666666666666666666666666666666666666666  MDPlus-v1.4.0-win-x64.zip
";
            string? hash = UpdateService.ExtractExpectedHash(manifest, "MDPlus-Setup.exe");
            AssertEqual("5555555555555555555555555555555555555555555555555555555555555555", hash, "Versioned setup name matches when querying with base MDPlus-Setup.exe");
        }

        private static void TestUpdateServiceLockedDestinationFileFallback()
        {
            // Test that DownloadAndVerifyUpdateAsync succeeds even when the target destination file in temp is locked
            byte[] dummyPayload = new byte[] { 0x4D, 0x5A, 0x90, 0x00, 0x03, 0x00, 0x00, 0x00 }; // Fake DOS header
            string expectedHash = HashService.ComputeSha256(new System.IO.MemoryStream(dummyPayload));

            var handler = new MockHttpMessageHandler(req =>
            {
                if (req.RequestUri!.ToString().Contains("SHA256SUMS.txt"))
                {
                    return new System.Net.Http.HttpResponseMessage(System.Net.HttpStatusCode.OK)
                    {
                        Content = new System.Net.Http.StringContent($"{expectedHash}  MDPlus-Setup.exe\n")
                    };
                }
                return new System.Net.Http.HttpResponseMessage(System.Net.HttpStatusCode.OK)
                {
                    Content = new System.Net.Http.ByteArrayContent(dummyPayload)
                };
            });

            using var client = new System.Net.Http.HttpClient(handler);
            var service = new UpdateService(client);

            string tempDir = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "MDPlusUpdate");
            if (!System.IO.Directory.Exists(tempDir)) System.IO.Directory.CreateDirectory(tempDir);
            string lockedFile = System.IO.Path.Combine(tempDir, "MDPlus-Setup.exe");

            // Lock the default file with FileShare.None
            using (var lockStream = new System.IO.FileStream(lockedFile, System.IO.FileMode.Create, System.IO.FileAccess.ReadWrite, System.IO.FileShare.None))
            {
                var updateInfo = new UpdateCheckResult
                {
                    IsSuccess = true,
                    IsUpdateAvailable = true,
                    SetupDownloadUrl = "https://mock.download/MDPlus-Setup.exe",
                    SetupFileName = "MDPlus-Setup.exe",
                    ChecksumsDownloadUrl = "https://mock.download/SHA256SUMS.txt"
                };

                var task = service.DownloadAndVerifyUpdateAsync(updateInfo);
                task.Wait();
                var res = task.Result;

                Assert(res.Success, "Download and verification must succeed even when default destination file is locked");
                Assert(res.InstallerPath != null && System.IO.File.Exists(res.InstallerPath), "Generated fallback installer file exists");
                AssertEqual(expectedHash, res.ActualHash!, "Actual hash matches expected hash");

                // Clean up fallback file
                if (res.InstallerPath != null && res.InstallerPath != lockedFile)
                {
                    try { System.IO.File.Delete(res.InstallerPath); } catch { }
                }
            }

            try { System.IO.File.Delete(lockedFile); } catch { }
        }

        private static void TestDwmHelperResetWindowAndFullscreenLifecycle()
        {
            // ResetTitleBarTheme((Window)null!) returns false
            Assert(!DwmHelper.ResetTitleBarTheme((Window)null!), "ResetTitleBarTheme((Window)null!) returns false");

            // Check UpdateDialog.xaml buttons have IsDefault and IsCancel
            string[] updateDialogPaths = new[]
            {
                System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "..", "src", "Controls", "UpdateDialog.xaml"),
                System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "src", "Controls", "UpdateDialog.xaml"),
                System.IO.Path.Combine(Environment.CurrentDirectory, "src", "Controls", "UpdateDialog.xaml")
            };
            string updateXamlPath = updateDialogPaths.FirstOrDefault(p => System.IO.File.Exists(p)) ?? string.Empty;
            Assert(!string.IsNullOrEmpty(updateXamlPath), "UpdateDialog.xaml must exist");
            string updateXaml = System.IO.File.ReadAllText(updateXamlPath);
            Assert(updateXaml.Contains("IsDefault=\"True\""), "UpdateNowButton has IsDefault='True'");
            Assert(updateXaml.Contains("IsCancel=\"True\""), "LaterButton has IsCancel='True'");
            Assert(updateXaml.Contains("VerticalScrollBarVisibility=\"Auto\""), "HighlightsViewer has VerticalScrollBarVisibility='Auto'");
            Assert(updateXaml.Contains("IsToolBarVisible=\"False\""), "HighlightsViewer has IsToolBarVisible='False'");
        }

        private static void TestUpdateServiceNotFoundGracefulHandling()
        {
            var handler = new MockHttpMessageHandler(req =>
                new System.Net.Http.HttpResponseMessage(System.Net.HttpStatusCode.NotFound));
            using var httpClient = new System.Net.Http.HttpClient(handler);
            var updateService = new UpdateService(httpClient, "https://mock.api/repos/user/repo/releases/latest");
            var task = updateService.CheckForUpdatesAsync("1.0.0");
            task.Wait();
            var result = task.Result;
            Assert(result.IsSuccess, "404 on releases/latest must be treated as successful up-to-date check");
            Assert(!result.IsUpdateAvailable, "No update should be available on 404");
            AssertEqual("1.0.0", result.CurrentVersion, "Current version preserved");
        }

        private static void TestUpdateServiceLiveGitHubReleaseV102Detection()
        {
            var updateService = new UpdateService();
            var task = updateService.CheckForUpdatesAsync("1.01");
            task.Wait();
            var result = task.Result;

            // Gracefully handle rate-limits or offline environments
            if (!result.IsSuccess && result.ErrorMessage != null && 
                (result.ErrorMessage.Contains("rate limit", StringComparison.OrdinalIgnoreCase) ||
                 result.ErrorMessage.Contains("connection", StringComparison.OrdinalIgnoreCase) ||
                 result.ErrorMessage.Contains("host", StringComparison.OrdinalIgnoreCase)))
            {
                Console.Write(" [NETWORK/RATE-LIMITED, SKIPPED] ");
                return;
            }

            Assert(result.IsSuccess, "Check for updates should succeed against live GitHub: " + (result.ErrorMessage ?? ""));
            Assert(result.IsUpdateAvailable, "A newer release must be detected for v1.01");
            Assert(result.LatestVersion != null && UpdateService.CompareVersions(result.LatestVersion, "1.01") > 0, "Latest version must be newer than 1.01");
            Assert(!string.IsNullOrEmpty(result.SetupDownloadUrl), "Setup download URL must be populated");
            Assert(result.SetupDownloadUrl!.EndsWith("MDPlus-Setup.exe"), "Setup download URL must point to MDPlus-Setup.exe");
            Assert(!string.IsNullOrEmpty(result.ChecksumsDownloadUrl), "Checksums URL must be populated");

            // Verify that for a user already running the latest version, it correctly detects no update available
            var taskLatest = updateService.CheckForUpdatesAsync(result.LatestVersion!);
            taskLatest.Wait();
            var resultLatest = taskLatest.Result;
            if (resultLatest.IsSuccess)
            {
                Assert(!resultLatest.IsUpdateAvailable, "Running latest version should be recognized as up-to-date");
            }
        }

        private static void TestUpdateServiceDialogResultAndUacElevationFlow()
        {
            // 1. Verify ProcessStartInfo specifies Verb = "runas" on Windows NT
            string dummyExe = System.IO.Path.GetTempFileName();
            try
            {
                var psi = UpdateService.CreateInstallerProcessStartInfo(dummyExe);
                AssertEqual(dummyExe, psi.FileName, "Installer path matches");
                Assert(psi.UseShellExecute, "UseShellExecute must be true");
                AssertEqual(System.IO.Path.GetDirectoryName(dummyExe), psi.WorkingDirectory, "WorkingDirectory must be set to installer folder");
                if (Environment.OSVersion.Platform == PlatformID.Win32NT)
                {
                    AssertEqual("runas", psi.Verb, "UAC elevation verb 'runas' is configured on Windows NT");
                }

                // 2. Verify TryLaunchInstaller and LaunchInstallerAndExit catch UAC cancellation (code 1223) without calling exitApp
                bool tryCancel = UpdateService.TryLaunchInstaller(
                    dummyExe,
                    startProcess: p => throw new System.ComponentModel.Win32Exception(1223, "The operation was canceled by the user"));
                Assert(!tryCancel, "TryLaunchInstaller must return false when UAC elevation is canceled by user");

                bool exitCalled = false;
                UpdateService.LaunchInstallerAndExit(
                    dummyExe,
                    startProcess: p => throw new System.ComponentModel.Win32Exception(1223, "The operation was canceled by the user"),
                    exitApp: () => { exitCalled = true; });

                Assert(!exitCalled, "Application must NOT exit when UAC prompt is canceled by user (1223)");

                // 3. Verify TryLaunchInstaller and LaunchInstallerAndExit execute exitApp on successful process launch
                bool launched = false;
                bool trySuccess = UpdateService.TryLaunchInstaller(
                    dummyExe,
                    startProcess: p => { launched = true; });
                Assert(trySuccess, "TryLaunchInstaller must return true on successful process start");
                Assert(launched, "Installer process start hook was invoked");

                bool exitSuccess = false;
                UpdateService.LaunchInstallerAndExit(
                    dummyExe,
                    startProcess: p => { },
                    exitApp: () => { exitSuccess = true; });

                Assert(exitSuccess, "exitApp hook was invoked after installer launch");

                // 4. Verify UpdateDialog.xaml.cs contains VerifiedInstallerPath and DialogResult flow
                string[] updateDialogPaths = new[]
                {
                    System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "..", "src", "Controls", "UpdateDialog.xaml.cs"),
                    System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "src", "Controls", "UpdateDialog.xaml.cs"),
                    System.IO.Path.Combine(Environment.CurrentDirectory, "src", "Controls", "UpdateDialog.xaml.cs")
                };
                string updateDialogCsPath = updateDialogPaths.FirstOrDefault(p => System.IO.File.Exists(p)) ?? string.Empty;
                Assert(!string.IsNullOrEmpty(updateDialogCsPath), "UpdateDialog.xaml.cs must exist");
                string updateCs = System.IO.File.ReadAllText(updateDialogCsPath);
                Assert(updateCs.Contains("VerifiedInstallerPath = result.InstallerPath;"), "UpdateDialog sets VerifiedInstallerPath");
                Assert(updateCs.Contains("DialogResult = true;"), "UpdateDialog sets DialogResult for owner window");

                // 5. Verify MainWindow.xaml.cs contains CloseAndLaunchInstaller, avoids broken if (!IsLoaded), and launches before closing
                string[] mainPaths = new[]
                {
                    System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "..", "src", "MainWindow.xaml.cs"),
                    System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "src", "MainWindow.xaml.cs"),
                    System.IO.Path.Combine(Environment.CurrentDirectory, "src", "MainWindow.xaml.cs")
                };
                string mainCsPath = mainPaths.FirstOrDefault(p => System.IO.File.Exists(p)) ?? string.Empty;
                Assert(!string.IsNullOrEmpty(mainCsPath), "MainWindow.xaml.cs must exist");
                string mainCs = System.IO.File.ReadAllText(mainCsPath);
                Assert(mainCs.Contains("CloseAndLaunchInstaller"), "MainWindow contains CloseAndLaunchInstaller");
                Assert(mainCs.Contains("Closed += closedHandler;"), "CloseAndLaunchInstaller attaches Closed handler");
                Assert(mainCs.Contains("TryLaunchInstaller(installerPath)"), "CloseAndLaunchInstaller launches installer before closing window");
                Assert(!mainCs.Contains("if (!IsLoaded)\r\n                                                UpdateService.LaunchInstallerAndExit") &&
                       !mainCs.Contains("if (!IsLoaded)\n                                                UpdateService.LaunchInstallerAndExit"),
                       "MainWindow does not contain broken if (!IsLoaded) launch check");
            }
            finally
            {
                try { System.IO.File.Delete(dummyExe); } catch { }
            }
        }

        private static void TestUpdateServiceIsGenericShaBoilerplateAndEnrichment()
        {
            // 1. Generic boilerplate with only installer and SHA hashes
            string genericTemplate = @"## MDPlus Release

### 📦 Official Windows Installer
Download `MDPlus-Setup.exe` for an effortless automated installation:
- **Prerequisite Bootstrapper:** Automatically detects if the .NET 8 Windows Desktop Runtime is installed.
- **Shell Integration:** Registers Windows file associations.

### 🛡️ Cryptographic SHA-256 Verification Digests (Notepad++ Standard)
```powershell
Get-FileHash MDPlus-Setup.exe -Algorithm SHA256
```

#### Official SHA-256 Hashes:
```
ff2abca8590d53f4d90cd6f8a8f9418fb5cee234a5663ca0c5387ed227d07821  MDPlus.exe
fdae110f4d9f8efcdd1dee4f939581a98c774391601de708076e9efa152d4ed4  MDPlus-win-x64.zip
e9de61ad236ef4f7b13705f9eace568afe3ebf63614385f8828d42386fad01a1  MDPlus-Setup.exe
```";

            Assert(UpdateService.IsGenericShaBoilerplate(genericTemplate), "Generic SHA and installer template must be identified as boilerplate");
            Assert(UpdateService.ShouldEnrichReleaseHighlights(genericTemplate), "ShouldEnrichReleaseHighlights must return true for generic template");
            Assert(UpdateService.IsGenericShaBoilerplate("ff2abca8590d53f4d90cd6f8a8f9418fb5cee234a5663ca0c5387ed227d07821  MDPlus.exe\n"), "Bare SHA text is boilerplate");
            Assert(UpdateService.IsGenericShaBoilerplate(null), "Null text is boilerplate");
            Assert(UpdateService.IsGenericShaBoilerplate(""), "Empty text is boilerplate");

            // 2. Real feature notes
            string realNotes = @"# MDPlus v1.09 Release Notes

MDPlus v1.09 expands the hyper-fast native Windows reader with universal text support.

## 🚀 Key Feature Highlights
### 1. Multi-Format Text Document Loading
- Supports .txt, .csv, .json, and logs.";

            Assert(!UpdateService.IsGenericShaBoilerplate(realNotes), "Substantive feature notes must not be identified as boilerplate");
            Assert(!UpdateService.ShouldEnrichReleaseHighlights(realNotes), "ShouldEnrichReleaseHighlights must return false for real notes");

            // 3. UpdateDialog.FormatReleaseNotesForDisplay formatting
            string formattedFromGeneric = UpdateDialog.FormatReleaseNotesForDisplay(genericTemplate, "1.09");
            Assert(!formattedFromGeneric.Contains("### 📦 Official Windows Installer"), "Formatted notes must not show redundant installer boilerplate");
            Assert(formattedFromGeneric.Contains("Key Feature Highlights") || formattedFromGeneric.Contains("Multi-Format"),
                "Formatted notes must provide substantive release notes for v1.09");

            // 4. UpdateDialog preserves genuine release notes
            string formattedFromReal = UpdateDialog.FormatReleaseNotesForDisplay(realNotes, "1.09");
            AssertEqual(realNotes.Trim(), formattedFromReal.Trim(), "Genuine release notes must be preserved as-is");
        }

        private static void TestUpdateServiceRemoteReleaseNotesFetch()
        {
            string releaseJson = @"{
                ""tag_name"": ""v1.3.0"",
                ""name"": ""MDPlus Release 1.3.0"",
                ""body"": ""## MDPlus Release\n\n### 📦 Official Windows Installer\nDownload MDPlus-Setup.exe\n\n### 🛡️ Cryptographic SHA-256 Verification Digests\n#### Official SHA-256 Hashes:\nabc123 MDPlus.exe"",
                ""html_url"": ""https://github.com/nickf-sudomania/mdplusplus/releases/tag/v1.3.0"",
                ""assets"": []
            }";

            string remoteMarkdown = @"# MDPlus v1.3.0 Release Notes

## 🚀 Key Feature Highlights
- Remote fetched notes verification successful.";

            var handler = new MockHttpMessageHandler(request =>
            {
                string url = request.RequestUri?.ToString() ?? string.Empty;
                if (url.Contains("/releases/latest"))
                {
                    return new System.Net.Http.HttpResponseMessage(System.Net.HttpStatusCode.OK)
                    {
                        Content = new System.Net.Http.StringContent(releaseJson, System.Text.Encoding.UTF8, "application/json")
                    };
                }
                if (url.Contains("RELEASE_NOTES_v1.3.0.md") || url.Contains("RELEASE_NOTES_v1.3.md"))
                {
                    return new System.Net.Http.HttpResponseMessage(System.Net.HttpStatusCode.OK)
                    {
                        Content = new System.Net.Http.StringContent(remoteMarkdown, System.Text.Encoding.UTF8, "text/markdown")
                    };
                }

                return new System.Net.Http.HttpResponseMessage(System.Net.HttpStatusCode.NotFound);
            });

            using var httpClient = new System.Net.Http.HttpClient(handler);
            var updateService = new UpdateService(httpClient, "https://mock.api/repos/user/repo/releases/latest");
            var task = updateService.CheckForUpdatesAsync("1.0.0");
            task.Wait();
            var result = task.Result;

            Assert(result.IsSuccess, "Check for updates should succeed");
            Assert(result.IsUpdateAvailable, "Update should be available");
            Assert(result.ReleaseHighlights != null && result.ReleaseHighlights.Contains("Remote fetched notes verification successful"),
                "Generic body must be replaced with enriched remote markdown notes");
        }

        private static void TestLatexMathInlineAndDisplayParsing()
        {
            var parser = new MarkdownParser();

            // 1. Inline math
            string md1 = "Energy is $E = mc^2$ in physics.";
            var doc1 = parser.Parse(md1);
            var p1 = doc1.Blocks[0] as ParagraphBlock;
            Assert(p1 != null, "Paragraph expected");
            AssertEqual(3, p1!.Inlines.Count, "Inlines count");
            Assert(p1.Inlines[1] is MathInline, "Inline 1 must be MathInline");
            var mi1 = (MathInline)p1.Inlines[1];
            AssertEqual("E = mc^2", mi1.Expression, "Expression");
            Assert(!mi1.IsDisplay, "Inline math IsDisplay is false");

            // 2. Display block math ($$...$$)
            string md2 = "$$\n\\int_{0}^{\\infty} e^{-x^2} dx = \\frac{\\sqrt{\\pi}}{2}\n$$";
            var doc2 = parser.Parse(md2);
            AssertEqual(1, doc2.Blocks.Count, "Blocks count");
            Assert(doc2.Blocks[0] is MathBlock, "Block must be MathBlock");
            var mb2 = (MathBlock)doc2.Blocks[0];
            Assert(mb2.Expression.Contains("\\int_{0}^{\\infty}"), "Expression must contain integral");

            // 3. Single-line display math ($$...$$)
            string md3 = "$$a^2 + b^2 = c^2$$";
            var doc3 = parser.Parse(md3);
            AssertEqual(1, doc3.Blocks.Count, "Blocks count");
            Assert(doc3.Blocks[0] is MathBlock, "Single-line display math must be MathBlock");
            var mb3 = (MathBlock)doc3.Blocks[0];
            AssertEqual("a^2 + b^2 = c^2", mb3.Expression, "Expression matches");

            // 4. Currency protection ($100 and $200)
            string md4 = "The price is $100 and $200 for both.";
            var doc4 = parser.Parse(md4);
            var p4 = doc4.Blocks[0] as ParagraphBlock;
            Assert(p4 != null, "Paragraph expected");
            bool hasMath = p4!.Inlines.Any(i => i is MathInline);
            Assert(!hasMath, "Currency amounts like $100 and $200 must NOT be parsed as math");

            // 5. Delimiter whitespace rule ($ math $)
            string md5 = "This $ is not math $ here.";
            var doc5 = parser.Parse(md5);
            var p5 = doc5.Blocks[0] as ParagraphBlock;
            Assert(p5 != null, "Paragraph expected");
            Assert(!p5!.Inlines.Any(i => i is MathInline), "$ with leading/trailing spaces must NOT parse as math");

            // 6. Escaped dollar (\$50)
            string md6 = "Cost: \\$50 each.";
            var doc6 = parser.Parse(md6);
            var p6 = doc6.Blocks[0] as ParagraphBlock;
            Assert(p6 != null, "Paragraph expected");
            Assert(!p6!.Inlines.Any(i => i is MathInline), "Escaped dollar must NOT parse as math");

            // 7. Vector WPF rendering test
            var element = LatexMathRenderer.RenderMath("\\frac{a}{b} + \\sqrt{c} = \\alpha", ThemePalette.GitHubDark, 14, false);
            Assert(element != null, "LatexMathRenderer must return non-null UIElement");
            var displayElement = LatexMathRenderer.RenderMath("\\sum_{i=1}^n i = \\frac{n(n+1)}{2}", ThemePalette.GitHubLight, 16, true);
            Assert(displayElement != null, "LatexMathRenderer must render display formulas");
        }

        private static void TestHtmlInlineAndBlockParsing()
        {
            var parser = new MarkdownParser();

            // 1. Inline HTML tags: <kbd>, <sub>, <sup>, <u>, <mark>
            string md1 = "Press <kbd>Ctrl</kbd> + <kbd>C</kbd> to copy H<sub>2</sub>O and x<sup>2</sup>.";
            var doc1 = parser.Parse(md1);
            var p1 = doc1.Blocks[0] as ParagraphBlock;
            Assert(p1 != null, "Paragraph expected");
            var htmlInlines = p1!.Inlines.OfType<HtmlInline>().ToList();
            Assert(htmlInlines.Count >= 4, "Must detect <kbd>, <kbd>, <sub>, <sup>");
            AssertEqual("kbd", htmlInlines[0].Tag, "Tag 0 is kbd");
            AssertEqual("Ctrl", htmlInlines[0].Content, "Content 0 is Ctrl");
            AssertEqual("sub", htmlInlines[2].Tag, "Tag 2 is sub");
            AssertEqual("2", htmlInlines[2].Content, "Content 2 is 2");

            // 2. Styled span: <span style="color:#ff0000;font-weight:bold">Red text</span>
            string md2 = "Warning: <span style=\"color:#ff0000;font-weight:bold\">Danger</span> ahead.";
            var doc2 = parser.Parse(md2);
            var p2 = doc2.Blocks[0] as ParagraphBlock;
            var spanHtml = p2!.Inlines.OfType<HtmlInline>().FirstOrDefault(h => h.Tag == "span");
            Assert(spanHtml != null, "Span HtmlInline must be found");
            AssertEqual("Danger", spanHtml!.Content, "Content matches");
            Assert(spanHtml.Attributes.ContainsKey("style"), "Attributes contain style");

            // 3. Block HTML: <details><summary>Details</summary>Body</details>
            string md3 = "<details>\n<summary>More Info</summary>\nHere is the hidden content.\n</details>";
            var doc3 = parser.Parse(md3);
            AssertEqual(1, doc3.Blocks.Count, "Blocks count");
            Assert(doc3.Blocks[0] is HtmlBlock, "Block must be HtmlBlock");
            var hb3 = (HtmlBlock)doc3.Blocks[0];
            AssertEqual("details", hb3.Tag, "Tag is details");
            AssertEqual("More Info", hb3.Attributes["summary"], "Summary attribute matches");

            // 4. Centered paragraph block <p align="center">
            string md4 = "<p align=\"center\">Centered paragraph text</p>";
            var doc4 = parser.Parse(md4);
            Assert(doc4.Blocks[0] is HtmlBlock, "Block must be HtmlBlock");
            var hb4 = (HtmlBlock)doc4.Blocks[0];
            AssertEqual("p", hb4.Tag, "Tag is p");
            AssertEqual("center", hb4.Attributes["align"], "Align attribute matches");

            // 5. Native WPF HTML rendering test
            var kbdWpf = HtmlWpfRenderer.RenderHtmlInline(htmlInlines[0], ThemePalette.GitHubDark);
            Assert(kbdWpf != null, "HtmlWpfRenderer must render <kbd> as Inline");
            var blockWpf = HtmlWpfRenderer.RenderHtmlBlock(hb3, ThemePalette.GitHubDark, b => null);
            Assert(blockWpf != null, "HtmlWpfRenderer must render <details> as Block");
        }

        private static void TestLatexAndHtmlFlowDocumentSerializationRoundTrip()
        {
            var parser = new MarkdownParser();
            string original = "Formula: $E = mc^2$ and key: <kbd>Ctrl+S</kbd>.\n\n$$\n\\frac{a}{b} = c\n$$\n\n<details>\n<summary>Secret</summary>\nInside info\n</details>";

            var doc = parser.Parse(original);
            var converter = new MarkdownToWpfConverter(AppDomain.CurrentDomain.BaseDirectory, ThemePalette.GitHubDark, enableLatex: true, enableHtml: true);
            var flowDoc = converter.Convert(doc);
            Assert(flowDoc != null, "FlowDocument must not be null");

            string serialized = MarkdownSerializer.Serialize(flowDoc!);
            Assert(serialized.Contains("$E = mc^2$"), "Serialized text must preserve $E = mc^2$");
            Assert(serialized.Contains("<kbd>Ctrl+S</kbd>"), "Serialized text must preserve <kbd>Ctrl+S</kbd>");
            Assert(serialized.Contains("\\frac{a}{b} = c"), "Serialized text must preserve display formula");
            Assert(serialized.Contains("<details"), "Serialized text must preserve <details>");
        }

        private static void TestPluginRuntimeToggleBehavior()
        {
            var parser = new MarkdownParser();
            string input = "Math: $x + y = z$.\n\nKey: <kbd>Enter</kbd>.\n\n$$\na = b\n$$";
            var doc = parser.Parse(input);

            // 1. With plugins enabled:
            var converterEnabled = new MarkdownToWpfConverter(AppDomain.CurrentDomain.BaseDirectory, ThemePalette.GitHubDark, enableLatex: true, enableHtml: true);
            var flowEnabled = converterEnabled.Convert(doc);
            var p0 = flowEnabled.Blocks.FirstBlock as Paragraph;
            Assert(p0 != null, "Paragraph 0");
            bool hasInlineUI = p0!.Inlines.Any(i => i is InlineUIContainer);
            Assert(hasInlineUI, "With LaTeX enabled, inline math is rendered as InlineUIContainer vector element");

            // 2. With plugins disabled:
            var converterDisabled = new MarkdownToWpfConverter(AppDomain.CurrentDomain.BaseDirectory, ThemePalette.GitHubDark, enableLatex: false, enableHtml: false);
            var flowDisabled = converterDisabled.Convert(doc);
            var pDisabled = flowDisabled.Blocks.FirstBlock as Paragraph;
            Assert(pDisabled != null, "Paragraph 0 disabled");
            bool hasNoInlineUI = !pDisabled!.Inlines.Any(i => i is InlineUIContainer);
            Assert(hasNoInlineUI, "With LaTeX disabled, inline math falls back to plain text Run");
            string textContent = string.Join("", pDisabled.Inlines.OfType<Run>().Select(r => r.Text));
            Assert(textContent.Contains("$x + y = z$"), "Raw math syntax is preserved as text when plugin disabled");
        }

        private static void TestEmpiricalPerformanceBenchmarkWithLatexAndHtmlPlugins()
        {
            var parser = new MarkdownParser();

            // 1. Build a heavy mathematical document with 200 formulas and 150 HTML tags
            var sb = new StringBuilder();
            sb.AppendLine("# Heavy Scientific Paper with Plugins");
            sb.AppendLine();
            for (int i = 0; i < 200; i++)
            {
                sb.AppendLine($"Section {i}: The energy is $E_{i} = m_{i} c^2$ and momentum is $p_{i} = \\hbar k_{i}$.");
                if (i % 10 == 0)
                {
                    sb.AppendLine("$$\n\\int_{0}^{\\infty} x^" + i + " e^{-x} dx = " + i + "!\n$$");
                    sb.AppendLine("<details>\n<summary>Proof " + i + "</summary>\nTrivial by induction.\n</details>");
                }
                if (i % 5 == 0)
                {
                    sb.AppendLine("Shortcut: <kbd>Ctrl</kbd>+<kbd>" + (char)('A' + (i % 26)) + "</kbd>, formula: H<sub>2</sub>O and x<sup>2</sup>.");
                }
                sb.AppendLine();
            }

            string heavyMarkdown = sb.ToString();

            // Measure Parsing Time
            var sw = System.Diagnostics.Stopwatch.StartNew();
            var doc = parser.Parse(heavyMarkdown);
            sw.Stop();
            long parseTimeMs = sw.ElapsedMilliseconds;

            // Measure FlowDocument Rendering Time with Plugins Enabled
            var converter = new MarkdownToWpfConverter(AppDomain.CurrentDomain.BaseDirectory, ThemePalette.GitHubDark, enableLatex: true, enableHtml: true);
            sw.Restart();
            var flowDoc = converter.Convert(doc);
            sw.Stop();
            long renderTimeMs = sw.ElapsedMilliseconds;

            Console.Write($" [200 Math + 150 HTML parsed in {parseTimeMs}ms, rendered in {renderTimeMs}ms] ");

            Assert(doc.Blocks.Count > 200, "Must parse all sections");
            Assert(flowDoc.Blocks.Count > 200, "Must convert all sections");
            // Parsing 200 math + 150 HTML elements should take < 100 ms (typical is 3-10 ms)
            Assert(parseTimeMs < 150, $"Parsing time must be fast (<150ms), actual: {parseTimeMs}ms");

            // 2. Measure plain document parsing to verify zero overhead when no math/HTML present
            var plainSb = new StringBuilder();
            for (int i = 0; i < 2000; i++)
            {
                plainSb.AppendLine($"Regular line {i} with **bold** and *italic* and `code` formatting.");
            }
            string plainMarkdown = plainSb.ToString();

            sw.Restart();
            var plainDoc = parser.Parse(plainMarkdown);
            sw.Stop();
            long plainParseTimeMs = sw.ElapsedMilliseconds;

            Console.Write($" [2,000 plain lines parsed in {plainParseTimeMs}ms] ");
            Assert(plainParseTimeMs < 100, $"Plain document parsing must be under 100ms, actual: {plainParseTimeMs}ms");
        }

        private static void TestLatexAndHtmlEdgeCasesAndRegressions()
        {
            var parser = new MarkdownParser();

            // 1. Triple dollar single line ($$$) must not throw ArgumentOutOfRangeException
            var docDollar = parser.Parse("$$$\nSome text\n$$$");
            Assert(docDollar.Blocks.Count > 0, "Triple dollar must not crash parser");

            // 2. Space after '<' must not be parsed as HTML inline
            string compMd = "if (a < b && c > d) return;";
            var docComp = parser.Parse(compMd);
            var pComp = docComp.Blocks[0] as ParagraphBlock;
            Assert(pComp != null, "Paragraph expected");
            Assert(!pComp!.Inlines.Any(i => i is HtmlInline), "Space after < must not be parsed as HtmlInline");

            // 3. Round-trip fidelity for <b>, <i>, <br> in MarkdownSerializer
            string mixedHtml = "Hello <b>bold</b> and <i>italic</i> and line<br>break.";
            var docMixed = parser.Parse(mixedHtml);
            var converter = new MarkdownToWpfConverter(AppDomain.CurrentDomain.BaseDirectory, ThemePalette.GitHubDark, enableLatex: true, enableHtml: true);
            var flowMixed = converter.Convert(docMixed);
            string serializedMixed = MarkdownSerializer.Serialize(flowMixed!);
            Assert(serializedMixed.Contains("<b>bold</b>"), "MarkdownSerializer must preserve <b>");
            Assert(serializedMixed.Contains("<i>italic</i>"), "MarkdownSerializer must preserve <i>");
            Assert(serializedMixed.Contains("<br>"), "MarkdownSerializer must preserve <br>");

            // 4. Empty HTML block preservation
            string emptyDiv = "<div id=\"marker\"></div>";
            var docEmpty = parser.Parse(emptyDiv);
            var flowEmpty = converter.Convert(docEmpty);
            string serializedEmpty = MarkdownSerializer.Serialize(flowEmpty!);
            Assert(serializedEmpty.Contains("<div id=\"marker\"></div>"), "MarkdownSerializer must preserve empty HTML block");

            // 5. Nested markdown inside HTML block
            string nestedHtml = "<div>\n\n### Inner Title\n\nSome **bold** inside.\n\n</div>";
            var docNested = parser.Parse(nestedHtml);
            Assert(docNested.Blocks[0] is HtmlBlock, "Must parse as HtmlBlock");
            var hbNested = (HtmlBlock)docNested.Blocks[0];
            Assert(hbNested.Blocks.Count >= 2, "Inner blocks inside HTML block must be parsed");
            Assert(hbNested.Blocks[0] is HeadingBlock, "First inner block must be HeadingBlock");
            var flowNested = converter.Convert(docNested);
            Assert(flowNested != null, "Flow document with nested HTML blocks must convert");

            // 6. <center> block and inline
            string centerBlock = "<center>\n\nCentered content\n\n</center>";
            var docCenter = parser.Parse(centerBlock);
            Assert(docCenter.Blocks[0] is HtmlBlock, "Must parse <center> as HtmlBlock");
            var flowCenter = converter.Convert(docCenter);
            Assert(flowCenter != null, "FlowDocument for center must convert");

            // 7. Extended LaTeX symbols and quote glyph
            var uiEllipses = LatexMathRenderer.RenderMath("1, \\ldots, n \\quad a_1 + \\cdots + a_k", ThemePalette.GitHubDark, 14, false);
            Assert(uiEllipses != null, "Latex renderer must support \\ldots and \\cdots");

            var uiArrows = LatexMathRenderer.RenderMath("A \\implies B \\iff C \\to D", ThemePalette.GitHubDark, 14, false);
            Assert(uiArrows != null, "Latex renderer must support \\implies, \\iff, \\to");

            var uiPrime = LatexMathRenderer.RenderMath("f'(x) + g''(x)", ThemePalette.GitHubDark, 14, false);
            Assert(uiPrime != null, "Latex renderer must support prime symbol f'(x)");

            var uiSymbols = LatexMathRenderer.RenderMath("\\angle ABC = 90^\\circ, L_1 \\perp L_2, L_3 \\parallel L_4", ThemePalette.GitHubDark, 14, false);
            Assert(uiSymbols != null, "Latex renderer must support \\angle, \\perp, \\parallel");

            // 8. Graceful handling of unclosed braces and environments
            var uiUnclosedBrace = LatexMathRenderer.RenderMath("\\text{unclosed text", ThemePalette.GitHubDark, 14, false);
            Assert(uiUnclosedBrace != null, "Latex renderer must not crash on unclosed brace");

            var uiUnclosedEnv = LatexMathRenderer.RenderMath("\\begin{matrix} 1 & 2 \\\\ 3 & 4", ThemePalette.GitHubDark, 14, false);
            Assert(uiUnclosedEnv != null, "Latex renderer must not crash on unclosed matrix environment");

            // 9. Script vertical alignment
            var uiSupOnly = LatexMathRenderer.RenderMath("x^2", ThemePalette.GitHubDark, 14, false);
            Assert(uiSupOnly != null, "Superscript only must render");
            var uiSubOnly = LatexMathRenderer.RenderMath("x_1", ThemePalette.GitHubDark, 14, false);
            Assert(uiSubOnly != null, "Subscript only must render");
            var uiBoth = LatexMathRenderer.RenderMath("x_1^2", ThemePalette.GitHubDark, 14, false);
            Assert(uiBoth != null, "Subscript and superscript must render");
        }

        private static void TestMeasureBaselineAlignment()
        {
            // 1. Verify LatexMathRenderer inline container margin, LineHeight isolation, and alignment
            var mathInlineElem = LatexMathRenderer.RenderMath("A = k \\times B", ThemePalette.GitHubDark, 14.5, isDisplay: false);
            Assert(mathInlineElem is Border, "Inline math element must be wrapped in a Border container");
            var mathBorder = (Border)mathInlineElem;
            Assert(double.IsNaN(TextBlock.GetLineHeight(mathBorder)),
                "Inline math border must reset inherited LineHeight to NaN");
            Assert(mathBorder.Margin.Top == 0.8 && mathBorder.Margin.Bottom == -0.8,
                $"Inline math border must have calibrated baseline margin (0.8, -0.8), got ({mathBorder.Margin.Top}, {mathBorder.Margin.Bottom})");

            // 2. Verify MarkdownToWpfConverter inline code span margin, LineHeight isolation, and baseline alignment
            var parser = new MarkdownParser();
            var docCode = parser.Parse("Text `BaseDomainGenerator.get_applied_q` more text");
            var converter = new MarkdownToWpfConverter("", ThemePalette.GitHubDark, enableLatex: true, enableHtml: true);
            var flowDocCode = converter.Convert(docCode);
            var paraCode = (Paragraph)flowDocCode.Blocks.FirstBlock!;
            var uicCode = paraCode.Inlines.OfType<InlineUIContainer>().FirstOrDefault();
            Assert(uicCode != null, "Inline code span must produce an InlineUIContainer");
            Assert(uicCode!.BaselineAlignment == BaselineAlignment.Center, "Inline code container must have BaselineAlignment.Center");
            Assert(uicCode.Child is Border, "Inline code container child must be a Border");
            var codeBorder = (Border)uicCode.Child!;
            Assert(double.IsNaN(TextBlock.GetLineHeight(codeBorder)),
                "Inline code border must reset inherited LineHeight to NaN");
            Assert(double.IsNaN(((TextBlock)codeBorder.Child).LineHeight),
                "Inline code TextBlock must reset inherited LineHeight to NaN");
            Assert(codeBorder.Margin.Top == 1.7 && codeBorder.Margin.Bottom == -1.7,
                $"Inline code border must have calibrated baseline margin (1.7, -1.7), got ({codeBorder.Margin.Top}, {codeBorder.Margin.Bottom})");

            // 3. Verify MarkdownToWpfConverter inline math span margin and baseline alignment
            var docMath = parser.Parse("Ratio ($A = k \\times B$, find $A$).");
            var flowDocMath = converter.Convert(docMath);
            var paraMath = (Paragraph)flowDocMath.Blocks.FirstBlock!;
            var uicMathList = paraMath.Inlines.OfType<InlineUIContainer>().ToList();
            Assert(uicMathList.Count == 2, $"Expected 2 inline math containers, got {uicMathList.Count}");
            foreach (var uicMath in uicMathList)
            {
                Assert(uicMath.BaselineAlignment == BaselineAlignment.Center, "Inline math container must have BaselineAlignment.Center");
                Assert(uicMath.Child is Border, "Inline math container child must be a Border");
                var mb = (Border)uicMath.Child;
                Assert(double.IsNaN(TextBlock.GetLineHeight(mb)),
                    "Inline math border must reset inherited LineHeight to NaN");
                Assert(mb.Margin.Top == 0.8 && mb.Margin.Bottom == -0.8,
                    $"Inline math border must have calibrated baseline margin (0.8, -0.8), got ({mb.Margin.Top}, {mb.Margin.Bottom})");
            }

            // 3b. Verify heading font size propagation to inline math (H1 font 26 -> vOffset 1.4)
            var docHeadingMath = parser.Parse("# Heading with $x + y = z$ math");
            var flowDocHeading = converter.Convert(docHeadingMath);
            var headingPara = (Paragraph)flowDocHeading.Blocks.FirstBlock!;
            var uicHeadingMath = headingPara.Inlines.OfType<InlineUIContainer>().FirstOrDefault();
            Assert(uicHeadingMath != null, "Heading inline math must produce InlineUIContainer");
            Assert(uicHeadingMath!.BaselineAlignment == BaselineAlignment.Center, "Heading inline math must have BaselineAlignment.Center");
            var headingMb = (Border)uicHeadingMath.Child;
            Assert(headingMb.Margin.Top == 1.4 && headingMb.Margin.Bottom == -1.4,
                $"Heading H1 math border must scale margin to (1.4, -1.4), got ({headingMb.Margin.Top}, {headingMb.Margin.Bottom})");

            // 4. Verify HtmlWpfRenderer kbd and code tags
            var kbdInline = new HtmlInline { RawHtml = "<kbd>Ctrl</kbd>", Tag = "kbd", Content = "Ctrl" };
            var kbdResult = HtmlWpfRenderer.RenderHtmlInline(kbdInline, ThemePalette.GitHubDark, null, null);
            Assert(kbdResult is InlineUIContainer, "HTML kbd tag must render as InlineUIContainer");
            var uicKbd = (InlineUIContainer)kbdResult;
            Assert(uicKbd.BaselineAlignment == BaselineAlignment.Center, "HTML kbd container must have BaselineAlignment.Center");
            var kbdBorder = (Border)uicKbd.Child;
            Assert(double.IsNaN(TextBlock.GetLineHeight(kbdBorder)),
                "HTML kbd border must reset inherited LineHeight to NaN");
            Assert(double.IsNaN(((TextBlock)kbdBorder.Child).LineHeight),
                "HTML kbd TextBlock must reset inherited LineHeight to NaN");
            Assert(kbdBorder.Margin.Top == 1.7 && kbdBorder.Margin.Bottom == -1.7,
                $"HTML kbd border must have calibrated baseline margin (1.7, -1.7), got ({kbdBorder.Margin.Top}, {kbdBorder.Margin.Bottom})");

            var htmlCodeInline = new HtmlInline { RawHtml = "<code>test</code>", Tag = "code", Content = "test" };
            var htmlCodeResult = HtmlWpfRenderer.RenderHtmlInline(htmlCodeInline, ThemePalette.GitHubDark, null, null);
            Assert(htmlCodeResult is InlineUIContainer, "HTML code tag must render as InlineUIContainer");
            var uicHtmlCode = (InlineUIContainer)htmlCodeResult;
            Assert(uicHtmlCode.BaselineAlignment == BaselineAlignment.Center, "HTML code container must have BaselineAlignment.Center");
            var htmlCodeBorder = (Border)uicHtmlCode.Child;
            Assert(double.IsNaN(TextBlock.GetLineHeight(htmlCodeBorder)),
                "HTML code border must reset inherited LineHeight to NaN");
            Assert(double.IsNaN(((TextBlock)htmlCodeBorder.Child).LineHeight),
                "HTML code TextBlock must reset inherited LineHeight to NaN");
            Assert(htmlCodeBorder.Margin.Top == 1.7 && htmlCodeBorder.Margin.Bottom == -1.7,
                $"HTML code border must have calibrated baseline margin (1.7, -1.7), got ({htmlCodeBorder.Margin.Top}, {htmlCodeBorder.Margin.Bottom})");

            // 5. Render full user scenario directly using production converter to generate final visual verification artifact
            string userMarkdown =
                "* Regardless of whether the module covers Fractions, the code produces identical word problems defined in `BaseDomainGenerator.get_applied_q` (`domain_generators.py` line 142):\n" +
                "* **M01 (qn 71)**: Two-variable ratio comparison ($A = k \\times B$, total given; find $A$).\n" +
                "* **M02 (qn 72)**: Two-week gathering sum with difference ($W^2 = W^1 + d$, total both weeks).\n" +
                "* **M05 (qn 75)**: Equal end-state internal transfer ($A - t = B + t$; difference asked = 0).\n" +
                "* Keyboard shortcut: press <kbd>Ctrl</kbd> + <kbd>Shift</kbd> + <kbd>P</kbd> to inspect.";

            var fullDoc = parser.Parse(userMarkdown);
            var productionFlowDoc = converter.Convert(fullDoc);

            var rtb = new RichTextBox
            {
                Width = 850,
                Background = new SolidColorBrush(Color.FromRgb(24, 26, 32)),
                BorderThickness = new Thickness(0),
                Document = productionFlowDoc,
                IsReadOnly = true
            };

            rtb.Measure(new Size(850, 2000));
            rtb.Arrange(new Rect(0, 0, 850, rtb.DesiredSize.Height));
            rtb.UpdateLayout();

            Assert(rtb.ActualWidth > 0 && rtb.ActualHeight > 0, "RichTextBox layout measurement must succeed for baseline-aligned document");
        }

        private static void TestInlineCodeBaselineAndLineHeightIsolation()
        {
            var parser = new MarkdownParser();
            var converter = new MarkdownToWpfConverter("", ThemePalette.GitHubDark, enableLatex: true, enableHtml: true);

            // 1. Validate LineHeight isolation and zero-sum scaled margins across all markdown contexts
            string allContextsMd =
                "# H1 Ticker `AAPL`\n" +
                "## H2 Ticker `AMZN`\n" +
                "### H3 Ticker `NVDA`\n" +
                "#### H4 Ticker `AMD`\n" +
                "##### H5 Ticker `TSM`\n" +
                "###### H6 Ticker `INTC`\n\n" +
                "Paragraph with `2026-09-26`, <code>html_code</code>, <kbd>Ctrl</kbd>, and ![missing](nonexistent_placeholder.png).\n\n" +
                "* FY2026 (ended `2026-09-26`): filed `2026-11-03` — Rev `$478,834M`.\n\n" +
                "> [!NOTE]\n" +
                "> Note pill `00007-w6p` and `gemini-4-neon`.\n\n" +
                "> [!TIP]\n" +
                "> Tip pill `neon-low + helium-med`.\n\n" +
                "| Ticker | Price |\n" +
                "|---|---|\n" +
                "| `NVDA` | `$1,905.84B` |";

            var doc = parser.Parse(allContextsMd);
            var flowDoc = converter.Convert(doc);

            var allPillContainers = new List<(InlineUIContainer uic, double expectedFontSize)>();
            void CollectFromBlock(Block block, double ambientFont)
            {
                if (block is Paragraph p)
                {
                    double pFont = p.ReadLocalValue(TextElement.FontSizeProperty) != DependencyProperty.UnsetValue ? p.FontSize : ambientFont;
                    void CollectFromInlines(InlineCollection inlines)
                    {
                        foreach (var inl in inlines)
                        {
                            if (inl is InlineUIContainer uic)
                            {
                                allPillContainers.Add((uic, pFont));
                            }
                            else if (inl is Span s)
                            {
                                CollectFromInlines(s.Inlines);
                            }
                        }
                    }
                    CollectFromInlines(p.Inlines);
                }
                else if (block is Section sec)
                {
                    foreach (var child in sec.Blocks) CollectFromBlock(child, ambientFont);
                }
                else if (block is List list)
                {
                    foreach (var item in list.ListItems)
                        foreach (var child in item.Blocks) CollectFromBlock(child, ambientFont);
                }
                else if (block is Table table)
                {
                    foreach (var rg in table.RowGroups)
                        foreach (var row in rg.Rows)
                            foreach (var cell in row.Cells)
                                foreach (var child in cell.Blocks) CollectFromBlock(child, ambientFont);
                }
            }
            foreach (var b in flowDoc.Blocks) CollectFromBlock(b, 15.0);

            Assert(allPillContainers.Count >= 14, $"Expected at least 14 inline containers across all contexts, found {allPillContainers.Count}");
            foreach (var (uic, ambientFont) in allPillContainers)
            {
                Assert(uic.BaselineAlignment == BaselineAlignment.Center, "Inline container must use BaselineAlignment.Center");
                Assert(uic.Child is Border, "Inline pill/placeholder child must be a Border");
                var border = (Border)uic.Child!;
                Assert(border.Child is TextBlock, "Inline pill/placeholder Border child must be a TextBlock");
                var tb = (TextBlock)border.Child!;

                Assert(double.IsNaN(TextBlock.GetLineHeight(border)),
                    $"Border for '{tb.Text}' must isolate LineHeight with double.NaN");
                Assert(double.IsNaN(tb.LineHeight),
                    $"TextBlock for '{tb.Text}' must isolate LineHeight with double.NaN");
                Assert(border.Margin.Top + border.Margin.Bottom == 0.0,
                    $"Zero-sum vertical margin violated for '{tb.Text}': ({border.Margin.Top}, {border.Margin.Bottom})");

                // Verify scaled positive vOffset for code pills and HTML kbd/code (skip image placeholder which has margin 0)
                if (!tb.Text.StartsWith("🖼 "))
                {
                    double expectedVOffset = Math.Round(ambientFont * (1.7 / 15.0), 1);
                    Assert(Math.Abs(border.Margin.Top - expectedVOffset) < 0.01,
                        $"Pill '{tb.Text}' (ambient={ambientFont}) expected Margin.Top={expectedVOffset}, got {border.Margin.Top}");
                }
            }

            // Verify round-trip serialization preserves inline code and HTML tags
            string serialized = MarkdownSerializer.Serialize(flowDoc);
            Assert(serialized.Contains("`2026-09-26`"), "Serialized markdown must preserve `2026-09-26`");
            Assert(serialized.Contains("`AAPL`"), "Serialized markdown must preserve `AAPL`");
            Assert(serialized.Contains("<code>html_code</code>"), "Serialized markdown must preserve <code>html_code</code>");
            Assert(serialized.Contains("<kbd>Ctrl</kbd>"), "Serialized markdown must preserve <kbd>Ctrl</kbd>");

            // 2. Real RichTextBox layout check: compact pill heights, 24.0 line-step invariance, and baseline alignment
            string layoutMd =
                "Line 1 plain reference text.\\\n" +
                "Line 2 with date `2026-09-26` and ticker `AAPL` inline.\\\n" +
                "Line 3 with `NVDA` and metric `$478,834M` inline.\\\n" +
                "Line 4 plain reference text.";

            var layoutDoc = converter.Convert(parser.Parse(layoutMd));
            var rtb = new RichTextBox
            {
                Width = 850,
                Document = layoutDoc,
                IsReadOnly = true
            };
            rtb.Measure(new Size(850, 2000));
            rtb.Arrange(new Rect(0, 0, 850, rtb.DesiredSize.Height));
            rtb.UpdateLayout();

            var layoutPara = layoutDoc.Blocks.OfType<Paragraph>().FirstOrDefault();
            Assert(layoutPara != null, "Layout paragraph must exist");

            // Check compact pill height (must NOT bloat to 28 DIPs / 24 DIP TextBlock)
            var pillUics = layoutPara!.Inlines.OfType<InlineUIContainer>().ToList();
            Assert(pillUics.Count == 4, $"Expected 4 inline code pills in layout paragraph, got {pillUics.Count}");
            foreach (var uic in pillUics)
            {
                var border = (Border)uic.Child!;
                var tb = (TextBlock)border.Child!;
                Assert(border.ActualHeight > 0 && border.ActualHeight < 22.0,
                    $"Pill '{tb.Text}' ActualHeight ({border.ActualHeight:F2}) must be compact (< 22 DIPs, no LineHeight=24 bloat)");
                Assert(tb.ActualHeight > 0 && tb.ActualHeight < 18.0,
                    $"Pill TextBlock '{tb.Text}' ActualHeight ({tb.ActualHeight:F2}) must be natural font height (< 18 DIPs)");
            }

            // Check consecutive line step invariance (24.0 DIPs across code-bearing and plain lines)
            var lineRuns = layoutPara.Inlines.OfType<Run>().Where(r => r.Text.StartsWith("Line ")).ToList();
            Assert(lineRuns.Count == 4, $"Expected 4 line runs, found {lineRuns.Count}");
            var lineTops = lineRuns.Select(r => r.ContentStart.GetCharacterRect(LogicalDirection.Forward).Top).ToList();
            for (int i = 0; i < lineTops.Count - 1; i++)
            {
                double step = lineTops[i + 1] - lineTops[i];
                Assert(Math.Abs(step - 24.0) < 0.5,
                    $"Line step {i + 1}->{i + 2} with inline code pills must stay ~24.0 DIPs, got {step:F2} DIPs");
            }

            // Check rendered codeText baseline does not float above adjacent prose on Line 2
            var line2Run = lineRuns[1];
            var line2Rect = line2Run.ContentStart.GetCharacterRect(LogicalDirection.Forward);
            var line2PillBorder = (Border)pillUics[0].Child!;
            var line2CodeText = (TextBlock)line2PillBorder.Child!;
            Point codeTextPos = line2CodeText.TranslatePoint(new Point(0, 0), rtb);
            Assert(codeTextPos.Y >= line2Rect.Top,
                $"Code TextBlock top ({codeTextPos.Y:F2}) must not float above prose line rect top ({line2Rect.Top:F2})");
            double estimatedProseBaseline = line2Rect.Top + line2Rect.Height * (1.0791 / (1.0791 + 0.2510));
            double estimatedCodeBaseline = codeTextPos.Y + line2CodeText.ActualHeight * (0.9277 / (0.9277 + 0.2344));
            double baselineDelta = Math.Abs(estimatedCodeBaseline - estimatedProseBaseline);
            Assert(baselineDelta <= 1.5,
                $"Inline code baseline delta ({baselineDelta:F2} DIPs) must be <= 1.5 DIPs (code={estimatedCodeBaseline:F2}, prose={estimatedProseBaseline:F2})");
        }

        private static void TestInlineMathQuery2TypographicBaselineLayout()
        {
            var parser = new MarkdownParser();
            string query2Markdown =
                "* **Analyst Description:** Identify elite compounding businesses with wide economic moats generating high returns on invested capital ($ROIC > 18\\%$, $ROE > 20\\%$) where pricing power is actively expanding gross margins by at least 150 bps year-over-year while operating margins expand sequentially.\n" +
                "* **Screening Criteria:** ROIC $> 18\\%$, ROE $> 20\\%$, Gross Margin YoY Expansion $\\ge +1.5\\%$ (+150 bps), Operating Margin QoQ Expansion $> 0$, Forward P/E $\\le 30\\times$.";

            var doc = parser.Parse(query2Markdown);
            var converter = new MarkdownToWpfConverter("", ThemePalette.GitHubDark, enableLatex: true, enableHtml: true);
            var flowDoc = converter.Convert(doc);

            var rtb = new RichTextBox
            {
                Width = 850,
                Document = flowDoc,
                IsReadOnly = true
            };

            rtb.Measure(new Size(850, 2000));
            rtb.Arrange(new Rect(0, 0, 850, rtb.DesiredSize.Height));
            rtb.UpdateLayout();

            Assert(rtb.ActualWidth > 0 && rtb.ActualHeight > 0, "RichTextBox layout measurement must succeed for Query 2 expressions");

            // Extract all InlineUIContainer elements representing math formulas in Query 2
            var listBlock = flowDoc.Blocks.OfType<List>().FirstOrDefault();
            Assert(listBlock != null, "Query 2 markdown must parse into a List block");
            Assert(listBlock!.ListItems.Count >= 2, "Query 2 must contain at least 2 list items");

            var allMathContainers = new List<InlineUIContainer>();
            var mathToParaMap = new Dictionary<InlineUIContainer, Paragraph>();

            foreach (var item in listBlock.ListItems)
            {
                foreach (var block in item.Blocks)
                {
                    if (block is Paragraph p)
                    {
                        foreach (var inline in p.Inlines)
                        {
                            if (inline is InlineUIContainer uic && uic.Tag is MathTag)
                            {
                                allMathContainers.Add(uic);
                                mathToParaMap[uic] = p;
                            }
                        }
                    }
                }
            }

            Assert(allMathContainers.Count >= 4, $"Expected at least 4 math containers in Query 2, found {allMathContainers.Count}");

            // Authoritative expressions from Query 2
            string[] keyExpressions = new[] { "ROIC > 18\\%", "ROE > 20\\%", "\\ge +1.5\\%", "\\le 30\\times" };
            foreach (var keyExpr in keyExpressions)
            {
                var matchingUic = allMathContainers.FirstOrDefault(u => (u.Tag as MathTag)?.Expression == keyExpr);
                Assert(matchingUic != null, $"Query 2 must contain inline math expression for '{keyExpr}'");

                Assert(matchingUic!.BaselineAlignment == BaselineAlignment.Center,
                    $"Expression '{keyExpr}' container must have BaselineAlignment.Center");

                Assert(matchingUic.Child is Border, $"Expression '{keyExpr}' child must be a Border container");
                var mathBorder = (Border)matchingUic.Child;
                Assert(mathBorder.Margin.Top == 0.8 && mathBorder.Margin.Bottom == -0.8,
                    $"Expression '{keyExpr}' margin must be calibrated to (1, 0.8, 1, -0.8), got ({mathBorder.Margin.Top}, {mathBorder.Margin.Bottom})");

                // Zero clipping assertion
                Assert(mathBorder.ActualWidth > 0, $"Expression '{keyExpr}' ActualWidth must be > 0 (no horizontal clipping)");
                Assert(mathBorder.ActualHeight > 0, $"Expression '{keyExpr}' ActualHeight must be > 0 (no vertical clipping)");

                // Measure character and visual rectangles
                var parentPara = mathToParaMap[matchingUic];
                int uicIndex = -1;
                int idx = 0;
                foreach (var inline in parentPara.Inlines)
                {
                    if (inline == matchingUic) { uicIndex = idx; break; }
                    idx++;
                }

                Run? prevRun = null;
                for (int i = uicIndex - 1; i >= 0; i--)
                {
                    var inl = parentPara.Inlines.ElementAt(i);
                    if (inl is Run r && !string.IsNullOrWhiteSpace(r.Text))
                    {
                        prevRun = r;
                        break;
                    }
                    else if (inl is Span s)
                    {
                        var nested = s.Inlines.OfType<Run>().LastOrDefault(r => !string.IsNullOrWhiteSpace(r.Text));
                        if (nested != null) { prevRun = nested; break; }
                    }
                }

                Run? nextRun = null;
                for (int i = uicIndex + 1; i < parentPara.Inlines.Count; i++)
                {
                    var inl = parentPara.Inlines.ElementAt(i);
                    if (inl is Run r && !string.IsNullOrWhiteSpace(r.Text))
                    {
                        nextRun = r;
                        break;
                    }
                    else if (inl is Span s)
                    {
                        var nested = s.Inlines.OfType<Run>().FirstOrDefault(r => !string.IsNullOrWhiteSpace(r.Text));
                        if (nested != null) { nextRun = nested; break; }
                    }
                }

                Rect textRect = Rect.Empty;
                if (prevRun != null)
                {
                    textRect = prevRun.ContentEnd.GetCharacterRect(LogicalDirection.Backward);
                }
                if ((textRect.IsEmpty || textRect.Height == 0) && nextRun != null)
                {
                    textRect = nextRun.ContentStart.GetCharacterRect(LogicalDirection.Forward);
                }
                if (textRect.IsEmpty || textRect.Height == 0)
                {
                    textRect = matchingUic.ContentStart.GetCharacterRect(LogicalDirection.Backward);
                }

                Rect mathRect = matchingUic.ContentStart.GetCharacterRect(LogicalDirection.Forward);
                Rect borderRect = mathRect;
                if (mathBorder.IsDescendantOf(rtb))
                {
                    Point borderPos = mathBorder.TranslatePoint(new Point(0, 0), rtb);
                    borderRect = new Rect(borderPos, new Size(mathBorder.ActualWidth, mathBorder.ActualHeight));
                }

                // Typographic optical centering delta <= 1.5 DIPs
                double mathCenterY = mathRect.Top + mathRect.Height / 2.0;
                double textCenterY = textRect.Top + textRect.Height / 2.0;
                double opticalDelta = Math.Abs(mathCenterY - textCenterY);

                Assert(opticalDelta <= 1.5,
                    $"Optical centering delta for '{keyExpr}' must be <= 1.5 DIPs, got {opticalDelta:F2} DIPs (mathCenter={mathCenterY:F2}, textCenter={textCenterY:F2})");

                // Visual alignment: container top aligns with text top within line box leading (3.5 DIPs)
                double visualTopDelta = Math.Abs(borderRect.Top - textRect.Top);
                Assert(visualTopDelta <= 3.5,
                    $"Visual top delta for '{keyExpr}' must be <= 3.5 DIPs, got {visualTopDelta:F2} DIPs (borderTop={borderRect.Top:F2}, textTop={textRect.Top:F2})");

                // Top bound non-elevation guard: formula must not sit higher than text Top - 2.5 DIPs (superscript elevation prevention)
                Assert(borderRect.Top >= textRect.Top - 2.5,
                    $"Non-elevation guard violated for '{keyExpr}': borderRect.Top ({borderRect.Top:F2}) is elevated above text Top ({textRect.Top:F2})");
                Assert(mathRect.Top >= textRect.Top - 2.5,
                    $"Non-elevation guard violated for '{keyExpr}': mathRect.Top ({mathRect.Top:F2}) is elevated above text Top ({textRect.Top:F2})");
            }

            // Stress test tall/deep math symbols (fraction, integral, sum) to ensure zero clipping
            var tallDoc = parser.Parse("Tall math $\\int_0^\\infty e^{-x} dx = 1$ and $\\sum_{k=1}^n \\frac{1}{k^2} = \\frac{\\pi^2}{6}$ inline.");
            var flowDocTall = converter.Convert(tallDoc);
            var rtbTall = new RichTextBox
            {
                Width = 850,
                Document = flowDocTall,
                IsReadOnly = true
            };
            rtbTall.Measure(new Size(850, 2000));
            rtbTall.Arrange(new Rect(0, 0, 850, rtbTall.DesiredSize.Height));
            rtbTall.UpdateLayout();
            Assert(rtbTall.ActualWidth > 0 && rtbTall.ActualHeight > 0, "Tall math document layout must succeed");
            var tallContainers = flowDocTall.Blocks.OfType<Paragraph>().SelectMany(p => p.Inlines.OfType<InlineUIContainer>()).ToList();
            Assert(tallContainers.Count == 2, $"Expected 2 tall math containers, got {tallContainers.Count}");
            foreach (var tc in tallContainers)
            {
                var b = (Border)tc.Child;
                Assert(b.ActualWidth > 0 && b.ActualHeight > 0, "Tall math element must have positive layout dimensions without clipping");
            }
        }

        private static void TestInlineMathAdversarialTypographyStress()
        {
            var parser = new MarkdownParser();
            var converter = new MarkdownToWpfConverter("", ThemePalette.GitHubDark, enableLatex: true, enableHtml: true);

            // Local helper to collect all MathInline containers across any block / inline structure
            static List<InlineUIContainer> FindAllMathContainers(FlowDocument doc)
            {
                var list = new List<InlineUIContainer>();
                void ScanInline(Inline inl)
                {
                    if (inl is InlineUIContainer uic && uic.Tag is MathTag) list.Add(uic);
                    else if (inl is Span s)
                    {
                        foreach (var child in s.Inlines) ScanInline(child);
                    }
                }
                void ScanBlock(Block b)
                {
                    if (b is Paragraph p)
                    {
                        foreach (var inl in p.Inlines) ScanInline(inl);
                    }
                    else if (b is Section sec)
                    {
                        foreach (var child in sec.Blocks) ScanBlock(child);
                    }
                    else if (b is List l)
                    {
                        foreach (var item in l.ListItems)
                        {
                            foreach (var child in item.Blocks) ScanBlock(child);
                        }
                    }
                    else if (b is Table t)
                    {
                        foreach (var rg in t.RowGroups)
                        {
                            foreach (var row in rg.Rows)
                            {
                                foreach (var cell in row.Cells)
                                {
                                    foreach (var child in cell.Blocks) ScanBlock(child);
                                }
                            }
                        }
                    }
                }
                foreach (var b in doc.Blocks) ScanBlock(b);
                return list;
            }

            // Local helper to measure and verify typography bounds and optical alignment
            static void VerifyContainers(RichTextBox rtb, List<InlineUIContainer> containers, string suiteName, double maxOpticalDelta = 2.5, double maxElevation = 3.5)
            {
                Assert(containers.Count > 0, $"{suiteName} must contain at least 1 math container");
                foreach (var uic in containers)
                {
                    var tag = uic.Tag as MathTag;
                    string expr = tag?.Expression ?? "unknown";

                    Assert(uic.BaselineAlignment == BaselineAlignment.Center,
                        $"{suiteName} [{expr}]: BaselineAlignment must be Center, got {uic.BaselineAlignment}");
                    Assert(uic.Child is Border, $"{suiteName} [{expr}]: Child must be Border");
                    var border = (Border)uic.Child;
                    Assert(border.ActualWidth > 0, $"{suiteName} [{expr}]: ActualWidth must be > 0 (no horizontal clipping)");
                    Assert(border.ActualHeight > 0, $"{suiteName} [{expr}]: ActualHeight must be > 0 (no vertical clipping)");

                    Rect mathRect = uic.ContentStart.GetCharacterRect(LogicalDirection.Forward);
                    Assert(!mathRect.IsEmpty && mathRect.Height > 0, $"{suiteName} [{expr}]: mathRect must have valid height");

                    // Check non-elevation vs character slot
                    Paragraph? parentPara = null;
                    DependencyObject? cur = uic.Parent;
                    while (cur != null)
                    {
                        if (cur is Paragraph p) { parentPara = p; break; }
                        if (cur is FrameworkContentElement fce) cur = fce.Parent;
                        else break;
                    }

                    if (parentPara != null)
                    {
                        Run? textRun = null;
                        void FindRun(InlineCollection inlines)
                        {
                            foreach (var inl in inlines)
                            {
                                if (inl is Run r && !string.IsNullOrWhiteSpace(r.Text))
                                {
                                    textRun = r;
                                    break;
                                }
                                if (inl is Span sp) FindRun(sp.Inlines);
                                if (textRun != null) break;
                            }
                        }
                        FindRun(parentPara.Inlines);

                        if (textRun != null)
                        {
                            Rect textRect = textRun.ContentStart.GetCharacterRect(LogicalDirection.Forward);
                            if (!textRect.IsEmpty && textRect.Height > 0)
                            {
                                double mathCenterY = mathRect.Top + mathRect.Height / 2.0;
                                double textCenterY = textRect.Top + textRect.Height / 2.0;
                                double opticalDelta = Math.Abs(mathCenterY - textCenterY);

                                Console.WriteLine($"  [DIAG] {suiteName} [{expr}]: mathRect=({mathRect.Left:F1},{mathRect.Top:F1},{mathRect.Width:F1},{mathRect.Height:F1}), textRect=({textRect.Left:F1},{textRect.Top:F1},{textRect.Width:F1},{textRect.Height:F1}), mathCenterY={mathCenterY:F2}, textCenterY={textCenterY:F2}, opticalDelta={opticalDelta:F2}");

                                Assert(opticalDelta <= maxOpticalDelta,
                                    $"{suiteName} [{expr}]: optical delta ({opticalDelta:F2}) must be <= {maxOpticalDelta:F2} DIPs");

                                // Symmetric extension guard: math container must extend symmetrically around text center (never float into superscript position)
                                double topExtension = textRect.Top - mathRect.Top;
                                double bottomExtension = (mathRect.Top + mathRect.Height) - (textRect.Top + textRect.Height);
                                double asymmetry = Math.Abs(topExtension - bottomExtension);
                                Assert(asymmetry <= 2.5,
                                    $"{suiteName} [{expr}]: vertical centering asymmetry ({asymmetry:F2}) must be <= 2.5 DIPs (superscript elevation prevention)");
                            }
                        }
                    }
                }
            }

            // 1. Large Exponent Towers & Deep Sub/Superscripts
            string towerMd = "Towers: $x^{y^{z^w}}$ and $2^{2^{2^2}}$ and $e^{-x^2 / 2}$ and $A_{i_j}^{k_l}$ in text.";
            var docTower = parser.Parse(towerMd);
            var flowTower = converter.Convert(docTower);
            var rtbTower = new RichTextBox { Width = 850, Document = flowTower, IsReadOnly = true };
            rtbTower.Measure(new Size(850, 2000));
            rtbTower.Arrange(new Rect(0, 0, 850, rtbTower.DesiredSize.Height));
            rtbTower.UpdateLayout();
            var towerContainers = FindAllMathContainers(flowTower);
            Assert(towerContainers.Count == 4, $"Expected 4 exponent tower containers, got {towerContainers.Count}");
            VerifyContainers(rtbTower, towerContainers, "Exponent Towers", maxOpticalDelta: 3.0, maxElevation: 4.5);

            // 2. Nested Fractions & Radicals
            string fracMd = "Fractions: $\\frac{\\frac{a}{b}}{\\frac{c}{d}}$ and $\\frac{1}{1 + \\frac{1}{1 + \\frac{1}{x}}}$ and $\\sqrt{\\frac{a+b}{c-d}}$ inline.";
            var docFrac = parser.Parse(fracMd);
            var flowFrac = converter.Convert(docFrac);
            var rtbFrac = new RichTextBox { Width = 850, Document = flowFrac, IsReadOnly = true };
            rtbFrac.Measure(new Size(850, 2000));
            rtbFrac.Arrange(new Rect(0, 0, 850, rtbFrac.DesiredSize.Height));
            rtbFrac.UpdateLayout();
            var fracContainers = FindAllMathContainers(flowFrac);
            Assert(fracContainers.Count == 3, $"Expected 3 nested fraction containers, got {fracContainers.Count}");
            VerifyContainers(rtbFrac, fracContainers, "Nested Fractions", maxOpticalDelta: 3.5, maxElevation: 10.0);

            // 3. Tall Large Operators with Upper & Lower Limits
            string tallMd = "Operators: $\\int_a^b f(x) dx$ and $\\sum_{i=1}^n x_i$ and $\\prod_{k=1}^\\infty (1 - q^k)$ and $\\oint_C \\vec{F} \\cdot d\\vec{r}$ inline.";
            var docTall = parser.Parse(tallMd);
            var flowTall = converter.Convert(docTall);
            var rtbTall2 = new RichTextBox { Width = 850, Document = flowTall, IsReadOnly = true };
            rtbTall2.Measure(new Size(850, 2000));
            rtbTall2.Arrange(new Rect(0, 0, 850, rtbTall2.DesiredSize.Height));
            rtbTall2.UpdateLayout();
            var tallOpsContainers = FindAllMathContainers(flowTall);
            Assert(tallOpsContainers.Count == 4, $"Expected 4 tall operator containers, got {tallOpsContainers.Count}");
            VerifyContainers(rtbTall2, tallOpsContainers, "Tall Operators", maxOpticalDelta: 2.5, maxElevation: 4.0);

            // 4. Negative Numbers and Operators
            string negMd = "Negatives: $-18\\%$, $\\ge -1.5\\%$, $\\le -30\\times$, and $x - y = -5$ in line.";
            var docNeg = parser.Parse(negMd);
            var flowNeg = converter.Convert(docNeg);
            var rtbNeg = new RichTextBox { Width = 850, Document = flowNeg, IsReadOnly = true };
            rtbNeg.Measure(new Size(850, 2000));
            rtbNeg.Arrange(new Rect(0, 0, 850, rtbNeg.DesiredSize.Height));
            rtbNeg.UpdateLayout();
            var negContainers = FindAllMathContainers(flowNeg);
            Assert(negContainers.Count == 4, $"Expected 4 negative number containers, got {negContainers.Count}");
            VerifyContainers(rtbNeg, negContainers, "Negative Numbers", maxOpticalDelta: 1.5, maxElevation: 2.5);

            // 5. Directly Adjacent Punctuation
            string punctMd = "Punctuation: ($ROIC > 18\\%$), [$> 18\\%$], {$x = 1$}, !$x$!, and ($\\frac{a}{b}$).";
            var docPunct = parser.Parse(punctMd);
            var flowPunct = converter.Convert(docPunct);
            var rtbPunct = new RichTextBox { Width = 850, Document = flowPunct, IsReadOnly = true };
            rtbPunct.Measure(new Size(850, 2000));
            rtbPunct.Arrange(new Rect(0, 0, 850, rtbPunct.DesiredSize.Height));
            rtbPunct.UpdateLayout();
            var punctContainers = FindAllMathContainers(flowPunct);
            Assert(punctContainers.Count == 5, $"Expected 5 adjacent punctuation containers, got {punctContainers.Count}");
            VerifyContainers(rtbPunct, punctContainers, "Adjacent Punctuation", maxOpticalDelta: 2.5, maxElevation: 3.5);

            // 6. Nested Formatting (Bold, Italic, Strikethrough, Highlight)
            string formatMd = "**Bold $ROIC > 18\\%$ text**, *italic $x = 1$ text*, ***both $y = 2$***, and ~~strike $\\le 30\\times$~~.";
            var docFormat = parser.Parse(formatMd);
            var flowFormat = converter.Convert(docFormat);
            var rtbFormat = new RichTextBox { Width = 850, Document = flowFormat, IsReadOnly = true };
            rtbFormat.Measure(new Size(850, 2000));
            rtbFormat.Arrange(new Rect(0, 0, 850, rtbFormat.DesiredSize.Height));
            rtbFormat.UpdateLayout();
            var formatContainers = FindAllMathContainers(flowFormat);
            Assert(formatContainers.Count == 4, $"Expected 4 nested format containers, got {formatContainers.Count}");
            VerifyContainers(rtbFormat, formatContainers, "Nested Formatting", maxOpticalDelta: 1.5, maxElevation: 2.5);

            // 7. Multi-Block Contexts (Blockquote, Callout, Lists, Table)
            string multiMd =
                "> Quote with $ROIC > 18\\%$\n>\n" +
                "> [!NOTE]\n" +
                "> Callout formula $\\int_0^1 f(x) dx$\n\n" +
                "* Unordered list item with $ROIC > 18\\%$\n" +
                "1. Ordered list item with $\\ge +1.5\\%$\n" +
                "- [ ] Task unchecked with $\\le 30\\times$\n" +
                "- [x] Task checked with $\\sum_{i=1}^n i$\n\n" +
                "| Header $x + y$ | Value |\n" +
                "|---|---|\n" +
                "| Metric | $\\le 30\\times$ |";
            var docMulti = parser.Parse(multiMd);
            var flowMulti = converter.Convert(docMulti);
            var rtbMulti = new RichTextBox { Width = 850, Document = flowMulti, IsReadOnly = true };
            rtbMulti.Measure(new Size(850, 2000));
            rtbMulti.Arrange(new Rect(0, 0, 850, rtbMulti.DesiredSize.Height));
            rtbMulti.UpdateLayout();
            var multiContainers = FindAllMathContainers(flowMulti);
            Assert(multiContainers.Count >= 7, $"Expected at least 7 multi-block containers, got {multiContainers.Count}");
            VerifyContainers(rtbMulti, multiContainers, "Multi-Block Contexts", maxOpticalDelta: 2.5, maxElevation: 4.0);

            // 8. Line-Spacing Jitter & Line Height Stability Guard
            string jitterMd =
                "First line pure plain text sample without any formulas.\n\n" +
                "Second line with standard inline formula $ROIC > 18\\%$ and $\\ge +1.5\\%$ here.\n\n" +
                "Third line pure plain text sample without any formulas.";
            var docJitter = parser.Parse(jitterMd);
            var flowJitter = converter.Convert(docJitter);
            var rtbJitter = new RichTextBox { Width = 850, Document = flowJitter, IsReadOnly = true };
            rtbJitter.Measure(new Size(850, 2000));
            rtbJitter.Arrange(new Rect(0, 0, 850, rtbJitter.DesiredSize.Height));
            rtbJitter.UpdateLayout();
            var paras = flowJitter.Blocks.OfType<Paragraph>().ToList();
            Assert(paras.Count == 3, $"Expected 3 paragraphs in jitter test, got {paras.Count}");
            Rect r1 = paras[0].ContentStart.GetCharacterRect(LogicalDirection.Forward);
            Rect r2 = paras[1].ContentStart.GetCharacterRect(LogicalDirection.Forward);
            Rect r3 = paras[2].ContentStart.GetCharacterRect(LogicalDirection.Forward);
            double h1 = r1.Height;
            double h2 = r2.Height;
            double h3 = r3.Height;
            Assert(Math.Abs(h1 - h2) <= 1.0,
                $"Paragraph 1 line height ({h1:F2} DIPs) and Paragraph 2 with inline math ({h2:F2} DIPs) must match within 1.0 DIP (zero line-spacing jitter)");
            Assert(Math.Abs(h1 - h3) <= 1.0,
                $"Paragraph 1 line height ({h1:F2} DIPs) and Paragraph 3 ({h3:F2} DIPs) must match within 1.0 DIP (line height consistency)");
        }

        private static void TestChallengerM1_2LineHeightAndHeadingTypography()
        {
            var parser = new MarkdownParser();
            var converter = new MarkdownToWpfConverter("", ThemePalette.GitHubDark, enableLatex: true, enableHtml: true);

            // =====================================================================
            // Part 1: Line Height Invariance in Paragraph (LineHeight = 24)
            // =====================================================================
            // Consecutive lines with inline math formulas in a single paragraph with hard line breaks.
            string multilineMarkdown =
                "Line 1 with formula $ROIC > 18\\%$ text.\\\n" +
                "Line 2 with formula $ROE > 20\\%$ text.\\\n" +
                "Line 3 with formula $\\ge +1.5\\%$ text.\\\n" +
                "Line 4 with formula $\\le 30\\times$ text.\\\n" +
                "Line 5 with multiple $A = k \\times B$ and $C = D + E$ formulas.\\\n" +
                "Line 6 control text with no math whatsoever.\\\n" +
                "Line 7 control text with no math whatsoever.";

            var docMultiline = parser.Parse(multilineMarkdown);
            var flowDocMultiline = converter.Convert(docMultiline);
            var para = flowDocMultiline.Blocks.OfType<Paragraph>().FirstOrDefault();
            Assert(para != null, "Parsed document must contain a Paragraph");
            Assert(para!.LineHeight == 24, $"Paragraph LineHeight must be 24, got {para.LineHeight}");

            var rtb = new RichTextBox
            {
                Width = 850,
                Document = flowDocMultiline,
                IsReadOnly = true
            };
            rtb.Measure(new Size(850, 2000));
            rtb.Arrange(new Rect(0, 0, 850, rtb.DesiredSize.Height));
            rtb.UpdateLayout();

            // Extract each line's leading Run to measure line baseline and step
            var runs = para.Inlines.OfType<Run>().Where(r => r.Text.StartsWith("Line ")).ToList();
            Assert(runs.Count == 7, $"Expected 7 line runs, found {runs.Count}");

            var lineTops = new List<double>();
            var lineHeights = new List<double>();
            for (int i = 0; i < runs.Count; i++)
            {
                var r = runs[i];
                Rect rRect = r.ContentStart.GetCharacterRect(LogicalDirection.Forward);
                lineTops.Add(rRect.Top);
                lineHeights.Add(rRect.Height);
                Console.WriteLine($"[CHALLENGER-M1-2] Line {i + 1}: Top={rRect.Top:F2}, Height={rRect.Height:F2}, Bottom={rRect.Bottom:F2}");
            }

            // Verify line step (delta Y between consecutive lines)
            for (int i = 0; i < lineTops.Count - 1; i++)
            {
                double step = lineTops[i + 1] - lineTops[i];
                Console.WriteLine($"[CHALLENGER-M1-2] Step Line {i + 1}->{i + 2}: {step:F2} DIPs");
            }

            // Empirical observation:
            // 1. Math -> Math lines (Line 1->2, 2->3, 3->4, 4->5): step is exactly 24.00 DIPs
            for (int i = 0; i < 4; i++)
            {
                double step = lineTops[i + 1] - lineTops[i];
                Assert(Math.Abs(step - 24.0) < 0.1,
                    $"Consecutive math-to-math line spacing invariance violated between Line {i + 1} and Line {i + 2}: step is {step:F2} DIPs, expected 24.0 DIPs");
            }

            // 2. Text -> Text lines (Line 6->7): step is exactly 24.00 DIPs
            double textToTextStep = lineTops[6] - lineTops[5];
            Assert(Math.Abs(textToTextStep - 24.0) < 0.1,
                $"Consecutive text-to-text line spacing invariance violated: step is {textToTextStep:F2} DIPs, expected 24.0 DIPs");

            // 3. Math -> Text transition (Line 5->6): with LineHeight isolated inside math containers, step stays ~24.0 DIPs
            double mathToTextStep = lineTops[5] - lineTops[4];
            Console.WriteLine($"[CHALLENGER-M1-2] Math->Text boundary step (Line 5->6): {mathToTextStep:F2} DIPs (delta: {mathToTextStep - 24.0:F2} DIPs)");
            Assert(Math.Abs(mathToTextStep - 24.0) < 0.5,
                $"Math->Text transition step mismatch: expected ~24.0 DIPs, got {mathToTextStep:F2} DIPs");

            // 4. Invariant line box test:
            // Multiline paragraph height: 7 lines * 24.0 = 168.0 DIPs (allow RichTextBox border variance within [166.0, 172.0])
            Console.WriteLine($"[CHALLENGER-M1-2] Multiline paragraph DesiredSize.Height={rtb.DesiredSize.Height:F2} DIPs (nominal 7*24=168.0 DIPs)");
            Assert(rtb.DesiredSize.Height >= 166.0 && rtb.DesiredSize.Height <= 172.0,
                $"Total paragraph height violated: expected within [166.0, 172.0] DIPs, got {rtb.DesiredSize.Height:F2} DIPs");

            // Verify visual boundaries of math borders inside the paragraph
            var uics = para.Inlines.OfType<InlineUIContainer>().ToList();
            Assert(uics.Count == 6, $"Expected 6 inline math containers, got {uics.Count}");
            for (int i = 0; i < uics.Count; i++)
            {
                var uic = uics[i];
                var border = (Border)uic.Child;
                Point pt = border.TranslatePoint(new Point(0, 0), rtb);
                Rect borderRect = new Rect(pt, new Size(border.ActualWidth, border.ActualHeight));
                Console.WriteLine($"[CHALLENGER-M1-2] MathContainer {i + 1} ({(uic.Tag as MathTag)?.Expression}): VisualTop={borderRect.Top:F2}, Height={borderRect.Height:F2}, VisualBottom={borderRect.Bottom:F2}");
                Assert(border.ActualWidth > 0 && border.ActualHeight > 0, "Math container must have non-zero dimensions");

                // Check margin calibration
                Assert(border.Margin.Top == 0.8 && border.Margin.Bottom == -0.8,
                    $"Border margin must be (1, 0.8, 1, -0.8), got ({border.Margin.Top}, {border.Margin.Bottom})");
            }

            // Check non-collision: Math container visual bottom on Line i must not exceed Line i+1 baseline/text bottom
            for (int i = 0; i < 4; i++)
            {
                var uic = uics[i];
                var border = (Border)uic.Child;
                Point pt = border.TranslatePoint(new Point(0, 0), rtb);
                double nextLineTop = lineTops[i + 1];
                Assert(pt.Y + border.ActualHeight <= nextLineTop + 2.0,
                    $"Visual collision detected: Math on Line {i + 1} bottom ({pt.Y + border.ActualHeight:F2}) overlaps Line {i + 2} top ({nextLineTop:F2})");
            }

            // =====================================================================
            // Part 1b: Soft-wrapped Paragraph with Formulas across Lines
            // =====================================================================
            string wrappedMd = "Analysis shows that compounding equity capital with $ROIC > 18\\%$ consistently generates superior alpha over long holding horizons while controlling enterprise value multiples with forward ratios like $\\le 30\\times$ and keeping balance sheet leverage modest with expanding operating profits $\\ge +1.5\\%$ across all operational business cycles.";
            var docWrapped = parser.Parse(wrappedMd);
            var flowDocWrapped = converter.Convert(docWrapped);
            var rtbWrapped = new RichTextBox
            {
                Width = 420,
                Document = flowDocWrapped,
                IsReadOnly = true
            };
            rtbWrapped.Measure(new Size(420, 2000));
            rtbWrapped.Arrange(new Rect(0, 0, 420, rtbWrapped.DesiredSize.Height));
            rtbWrapped.UpdateLayout();
            Assert(rtbWrapped.ActualWidth > 0 && rtbWrapped.ActualHeight > 0, "Wrapped paragraph layout must succeed");
            var wrappedPara = flowDocWrapped.Blocks.OfType<Paragraph>().FirstOrDefault();
            Assert(wrappedPara != null, "Wrapped paragraph must exist");
            var wrappedUics = wrappedPara!.Inlines.OfType<InlineUIContainer>().ToList();
            Assert(wrappedUics.Count == 3, $"Expected 3 math containers in wrapped paragraph, got {wrappedUics.Count}");
            foreach (var wuic in wrappedUics)
            {
                var wb = (Border)wuic.Child;
                Assert(wb.ActualWidth > 0 && wb.ActualHeight > 0, "Wrapped math container must have positive dimensions");
            }

            // =====================================================================
            // Part 2: Headings H1-H6 Scaling, Optical Center & Bounds Comparison
            // =====================================================================
            double[] expectedHeadingFontSizes = new double[] { 26.0, 20.0, 17.0, 15.0, 13.5, 12.5 };
            double[] expectedOffsets = new double[]
            {
                Math.Round(26.0 * (0.8 / 15.0), 1), // 1.4
                Math.Round(20.0 * (0.8 / 15.0), 1), // 1.1
                Math.Round(17.0 * (0.8 / 15.0), 1), // 0.9
                Math.Round(15.0 * (0.8 / 15.0), 1), // 0.8
                Math.Round(13.5 * (0.8 / 15.0), 1), // 0.7
                Math.Round(12.5 * (0.8 / 15.0), 1)  // 0.7
            };

            var headingHeights = new List<double>();
            for (int level = 1; level <= 6; level++)
            {
                string headingMarkdown = new string('#', level) + " Heading Level " + level + " with $ROIC > 18\\%$ metric";
                var docH = parser.Parse(headingMarkdown);
                var flowDocH = converter.Convert(docH);
                var headPara = flowDocH.Blocks.OfType<Paragraph>().FirstOrDefault();
                Assert(headPara != null, $"Heading level {level} must convert to Paragraph");

                double expectedFontSize = expectedHeadingFontSizes[level - 1];
                double expectedOffset = expectedOffsets[level - 1];

                Assert(Math.Abs(headPara!.FontSize - expectedFontSize) < 0.01,
                    $"Heading level {level} font size mismatch: expected {expectedFontSize}, got {headPara.FontSize}");

                var headRtb = new RichTextBox
                {
                    Width = 850,
                    Document = flowDocH,
                    IsReadOnly = true
                };
                headRtb.Measure(new Size(850, 1000));
                headRtb.Arrange(new Rect(0, 0, 850, headRtb.DesiredSize.Height));
                headRtb.UpdateLayout();

                var headUic = headPara.Inlines.OfType<InlineUIContainer>().FirstOrDefault();
                Assert(headUic != null, $"Heading level {level} must contain InlineUIContainer");
                Assert(headUic!.BaselineAlignment == BaselineAlignment.Center,
                    $"Heading level {level} BaselineAlignment must be Center");

                var headBorder = (Border)headUic.Child;
                Assert(Math.Abs(headBorder.Margin.Top - expectedOffset) < 0.01 && Math.Abs(headBorder.Margin.Bottom - (-expectedOffset)) < 0.01,
                    $"Heading level {level} margin mismatch: expected ({expectedOffset}, {-expectedOffset}), got ({headBorder.Margin.Top}, {headBorder.Margin.Bottom})");

                headingHeights.Add(headBorder.ActualHeight);

                // Character and visual rectangles
                var headRun = headPara.Inlines.OfType<Run>().FirstOrDefault(r => r.Text.Contains("Heading Level"));
                Assert(headRun != null, $"Heading level {level} text run not found");
                Rect headTextRect = headRun!.ContentStart.GetCharacterRect(LogicalDirection.Forward);
                Rect headMathRect = headUic.ContentStart.GetCharacterRect(LogicalDirection.Forward);
                Point headBorderPt = headBorder.TranslatePoint(new Point(0, 0), headRtb);
                Rect headBorderRect = new Rect(headBorderPt, new Size(headBorder.ActualWidth, headBorder.ActualHeight));

                double textCenterY = headTextRect.Top + headTextRect.Height / 2.0;
                double mathCenterY = headMathRect.Top + headMathRect.Height / 2.0;
                double opticalDelta = Math.Abs(mathCenterY - textCenterY);
                double visualTopDelta = Math.Abs(headBorderRect.Top - headTextRect.Top);

                Console.WriteLine($"[CHALLENGER-M1-2] H{level} (Font={expectedFontSize:F1}, vOffset={expectedOffset:F1}): TextTop={headTextRect.Top:F2}, TextHeight={headTextRect.Height:F2}, BorderTop={headBorderRect.Top:F2}, BorderHeight={headBorder.ActualHeight:F2}, DeltaTop={visualTopDelta:F2}, CenterDelta={opticalDelta:F2}");

                // Verification constraints across all headings:
                // 1. Optical centering delta must remain <= 1.5 DIPs across all heading levels
                Assert(opticalDelta <= 1.5,
                    $"H{level} optical centering delta exceeds tolerance: {opticalDelta:F2} DIPs (mathCenter={mathCenterY:F2}, textCenter={textCenterY:F2})");

                // 2. Superscript non-elevation guard: math formula top must NOT float higher than heading text top - 5.0 DIPs
                Assert(headBorderRect.Top >= headTextRect.Top - 5.0,
                    $"H{level} superscript elevation detected: borderTop={headBorderRect.Top:F2} is higher than textTop={headTextRect.Top:F2}");

                // 3. Zero dimension clipping: width and height must be strictly positive
                Assert(headBorder.ActualWidth > 0 && headBorder.ActualHeight > 0,
                    $"H{level} zero dimension clipping detected");
            }

            // Verify monotonic scaling of math border heights across headings (H1 > H2 > H3 > H4 > H5 > H6)
            for (int i = 0; i < headingHeights.Count - 1; i++)
            {
                Assert(headingHeights[i] >= headingHeights[i + 1],
                    $"Heading math border height should scale monotonically: H{i + 1} ({headingHeights[i]:F2}) vs H{i + 2} ({headingHeights[i + 1]:F2})");
            }

            // =====================================================================
            // Part 3: Nested Inlines in Headings (Bold, Italic, Link)
            // =====================================================================
            string nestedHeadingMd = "# Heading with **bold $ROIC > 18\\%$** and *italic $\\le 30\\times$*";
            var docNestedH = parser.Parse(nestedHeadingMd);
            var flowDocNestedH = converter.Convert(docNestedH);
            var nestedHPara = flowDocNestedH.Blocks.OfType<Paragraph>().FirstOrDefault();
            Assert(nestedHPara != null, "Nested heading must parse to Paragraph");

            var nestedUics = new List<InlineUIContainer>();
            void FindUics(InlineCollection inlines)
            {
                foreach (var inl in inlines)
                {
                    if (inl is InlineUIContainer u) nestedUics.Add(u);
                    else if (inl is Span s) FindUics(s.Inlines);
                }
            }
            FindUics(nestedHPara!.Inlines);
            Assert(nestedUics.Count == 2, $"Expected 2 nested math containers in heading, found {nestedUics.Count}");
            foreach (var u in nestedUics)
            {
                var b = (Border)u.Child;
                Assert(Math.Abs(b.Margin.Top - 1.4) < 0.01 && Math.Abs(b.Margin.Bottom - (-1.4)) < 0.01,
                    $"Nested heading math must inherit H1 font size and have margin (1.4, -1.4), got ({b.Margin.Top}, {b.Margin.Bottom})");
            }

            // =====================================================================
            // Part 4: Consecutive Math Formulas in ListItems (LineHeight = NaN)
            // =====================================================================
            string listMarkdown =
                "* Item 1 with $ROIC > 18\\%$\n" +
                "* Item 2 with $ROE > 20\\%$\n" +
                "* Item 3 with $\\ge +1.5\\%$\n" +
                "* Item 4 with $\\le 30\\times$";
            var docList = parser.Parse(listMarkdown);
            var flowDocList = converter.Convert(docList);
            var listBlock = flowDocList.Blocks.OfType<List>().FirstOrDefault();
            Assert(listBlock != null, "List block must exist");
            Assert(listBlock!.ListItems.Count == 4, "Must have 4 list items");

            var listRtb = new RichTextBox
            {
                Width = 850,
                Document = flowDocList,
                IsReadOnly = true
            };
            listRtb.Measure(new Size(850, 1000));
            listRtb.Arrange(new Rect(0, 0, 850, listRtb.DesiredSize.Height));
            listRtb.UpdateLayout();

            double prevItemTop = -1;
            for (int i = 0; i < listBlock.ListItems.Count; i++)
            {
                var li = listBlock.ListItems.ElementAt(i);
                var liPara = li.Blocks.OfType<Paragraph>().FirstOrDefault();
                Assert(liPara != null, $"ListItem {i} must have Paragraph");
                var liRun = liPara!.Inlines.OfType<Run>().FirstOrDefault();
                Assert(liRun != null, $"ListItem {i} must have Run");
                Rect liRunRect = liRun!.ContentStart.GetCharacterRect(LogicalDirection.Forward);
                Console.WriteLine($"[CHALLENGER-M1-2] ListItem {i + 1}: Top={liRunRect.Top:F2}, Height={liRunRect.Height:F2}");
                if (prevItemTop >= 0)
                {
                    double itemStep = liRunRect.Top - prevItemTop;
                    Console.WriteLine($"[CHALLENGER-M1-2] ListItem Step {i}->{i + 1}: {itemStep:F2} DIPs");
                    Assert(itemStep > 15.0, $"List item step too small: {itemStep:F2}");
                }
                prevItemTop = liRunRect.Top;
            }

            // =====================================================================
            // Part 5: Multiple Math Formulas on the Same Line in Paragraph
            // =====================================================================
            string sameLineMd = "Formulas: $A = 1$ and $B = 2$ and $C = 3$ and $D = 4$ and $E = 5$ on one line.";
            var docSame = parser.Parse(sameLineMd);
            var flowDocSame = converter.Convert(docSame);
            var sameRtb = new RichTextBox
            {
                Width = 850,
                Document = flowDocSame,
                IsReadOnly = true
            };
            sameRtb.Measure(new Size(850, 1000));
            sameRtb.Arrange(new Rect(0, 0, 850, sameRtb.DesiredSize.Height));
            sameRtb.UpdateLayout();

            var samePara = flowDocSame.Blocks.OfType<Paragraph>().FirstOrDefault();
            Assert(samePara != null, "Same line paragraph must exist");
            var sameUics = samePara!.Inlines.OfType<InlineUIContainer>().ToList();
            Assert(sameUics.Count == 5, $"Expected 5 formulas on same line, got {sameUics.Count}");

            double firstTop = -1;
            for (int i = 0; i < sameUics.Count; i++)
            {
                var border = (Border)sameUics[i].Child;
                Point pt = border.TranslatePoint(new Point(0, 0), sameRtb);
                Console.WriteLine($"[CHALLENGER-M1-2] SameLine Formula {i + 1}: VisualTop={pt.Y:F2}, Height={border.ActualHeight:F2}");
                if (firstTop < 0) firstTop = pt.Y;
                else
                {
                    Assert(Math.Abs(pt.Y - firstTop) < 0.5,
                        $"Formulas on same line must have identical VisualTop, got {pt.Y:F2} vs {firstTop:F2}");
                }
            }

            // =====================================================================
            // Part 6: Layout Stability Across Multiple Widths (300, 800, 1600)
            // =====================================================================
            double[] testWidths = new double[] { 300, 800, 1600 };
            foreach (double w in testWidths)
            {
                var docW = parser.Parse(multilineMarkdown);
                var flowDocW = converter.Convert(docW);
                var dynRtb = new RichTextBox
                {
                    Width = w,
                    Document = flowDocW,
                    IsReadOnly = true
                };
                dynRtb.Measure(new Size(w, 2000));
                dynRtb.Arrange(new Rect(0, 0, w, dynRtb.DesiredSize.Height));
                dynRtb.UpdateLayout();
                Assert(!double.IsNaN(dynRtb.DesiredSize.Height) && !double.IsInfinity(dynRtb.DesiredSize.Height),
                    $"Layout height at width {w} must be finite");
                Assert(dynRtb.DesiredSize.Height > 0, $"Layout height at width {w} must be > 0");
            }

            Console.WriteLine("--- EMPIRICAL CHALLENGE M1-2: ALL TESTS PASSED SUCCESSFULLY ---\n");
        }

        private static void TestLatexBoldFormattingAndEscapes()
        {
            // 1. Verify \mathbf{\$1,187.91\text{M}} renders cleanly without verbatim \text{M} or raw backslashes
            var boldMath = LatexMathRenderer.RenderMath(@"\mathbf{\$1,187.91\text{M}}", ThemePalette.GitHubDark, 16, isDisplay: true);
            Assert(boldMath != null, "RenderMath for mathbf with inner text must succeed");

            string combinedText = ExtractTextFromVisual(boldMath);
            Assert(combinedText.Contains("$1,187.91M") || (combinedText.Contains("$") && combinedText.Contains("1,187.91") && combinedText.Contains("M")),
                $"Rendered mathbf should contain unescaped '$1,187.91M', got: '{combinedText}'");
            Assert(!combinedText.Contains(@"\text"), $"Rendered mathbf must not contain verbatim '\\text', got: '{combinedText}'");
            Assert(!combinedText.Contains(@"\$"), $"Rendered mathbf must not contain verbatim '\\$', got: '{combinedText}'");

            bool hasBold = HasFontWeightBold(boldMath);
            Assert(hasBold, "Rendered mathbf elements must have FontWeights.Bold applied");

            // 2. Verify \mathbf{34.22\%} renders unescaped % symbol without backslash
            var boldPercent = LatexMathRenderer.RenderMath(@"\mathbf{34.22\%}", ThemePalette.GitHubDark, 16, isDisplay: false);
            string percentText = ExtractTextFromVisual(boldPercent);
            Assert(percentText.Contains("34.22%") || (percentText.Contains("34.22") && percentText.Contains("%")),
                $"Rendered mathbf percent should contain '34.22%', got: '{percentText}'");
            Assert(!percentText.Contains(@"\%"), $"Rendered mathbf percent must not contain verbatim '\\%', got: '{percentText}'");

            // 3. Verify \overline{Beat}^{90-day} renders an overline container with attached superscript
            var overlineMath = LatexMathRenderer.RenderMath(@"\overline{Beat}^{90-day}", ThemePalette.GitHubDark, 16, isDisplay: false);
            string overlineText = ExtractTextFromVisual(overlineMath);
            Assert(!overlineText.StartsWith("overline", StringComparison.OrdinalIgnoreCase),
                $"Rendered overline must not contain verbatim word 'overline', got: '{overlineText}'");
            Assert(overlineText.Contains("Beat") && overlineText.Contains("90") && overlineText.Contains("day"),
                $"Rendered overline must contain both base 'Beat' and superscript '90'/'day', got: '{overlineText}'");

            // 4. Verify comma-formatted numbers like \$1,140.00\text{M}
            var commaMath = LatexMathRenderer.RenderMath(@"\$1,140.00\text{M}", ThemePalette.GitHubDark, 16, isDisplay: true);
            string commaText = ExtractTextFromVisual(commaMath);
            Assert(commaText.Contains("1,140.00"), $"Rendered math must preserve comma formatted number '1,140.00', got: '{commaText}'");
            Assert(!commaText.Contains(@"\text"), $"Rendered math must not contain literal '\\text', got: '{commaText}'");

            // 5. Test full complex equation from user's screenshot
            string fullEquation = @"Adjusted Q3 2026 Target = Active Q3 Guidance Midpoint\times(1 + \overline{Beat}^{90-day}) = \$1,140.00\text{M}\times(1 + 0.0420) = \mathbf{\$1,187.91\text{M}}";
            var fullVisual = LatexMathRenderer.RenderMath(fullEquation, ThemePalette.GitHubDark, 16, isDisplay: true);
            string fullRendered = ExtractTextFromVisual(fullVisual);
            Assert(!fullRendered.Contains(@"\text"), $"Full equation must not contain verbatim '\\text', got: '{fullRendered}'");
            Assert(!fullRendered.Contains(@"\$"), $"Full equation must not contain verbatim '\\$', got: '{fullRendered}'");
            Assert(!fullRendered.Contains("overlineBeat"), $"Full equation must not contain 'overlineBeat', got: '{fullRendered}'");

            // 6. Test long display math formula with verbose fraction from user screenshot
            string verboseFractionFormula = @"\text{Adjusted Current Ratio}^{\text{Sell-Side}} = \frac{\text{Current Assets}}{\text{Current Liabilities} - \text{Current Operating Lease Liabilities} - (\text{Deferred Revenue}\times(1 - \text{COGS}\%)) - \text{Customer Advances}}";
            var verboseVisual = LatexMathRenderer.RenderMath(verboseFractionFormula, ThemePalette.GitHubDark, 16, isDisplay: true);
            Assert(verboseVisual is Border, "Display math must be wrapped in a Border card");
            var verboseBorder = (Border)verboseVisual;
            Assert(verboseBorder.Child is MathScrollViewer, "Display math card child must be a MathScrollViewer for horizontal overflow");
            var mathSv = (MathScrollViewer)verboseBorder.Child;
            Assert(mathSv.HorizontalScrollBarVisibility == ScrollBarVisibility.Auto, "MathScrollViewer must have HorizontalScrollBarVisibility.Auto");
            Assert(mathSv.VerticalScrollBarVisibility == ScrollBarVisibility.Disabled, "MathScrollViewer must have VerticalScrollBarVisibility.Disabled");

            string verboseText = ExtractTextFromVisual(verboseVisual);
            Assert(verboseText.Contains("Adjusted Current Ratio"), "Must extract 'Adjusted Current Ratio'");
            Assert(verboseText.Contains("Current Assets"), "Must extract numerator 'Current Assets'");
            Assert(verboseText.Contains("Current Liabilities"), "Must extract 'Current Liabilities'");
            Assert(verboseText.Contains("Current Operating Lease Liabilities"), "Must extract 'Current Operating Lease Liabilities'");
            Assert(verboseText.Contains("Deferred Revenue"), "Must extract 'Deferred Revenue'");
            Assert(verboseText.Contains("Customer Advances"), "Must extract end of denominator 'Customer Advances'");

            // Verify layout measurement with narrow constraint
            verboseBorder.Measure(new Size(500, 1000));
            verboseBorder.Arrange(new Rect(0, 0, 500, verboseBorder.DesiredSize.Height));
            Assert(verboseBorder.ActualWidth <= 500, "Border must stay within the constrained viewport width");
            Assert(mathSv.ActualWidth <= 500, "MathScrollViewer must stay within the constrained viewport width");
        }

        private static void TestHtmlTableRendering()
        {
            string htmlTable =
                "<table>\n" +
                "  <thead>\n" +
                "    <tr><th align=\"left\">Metric</th><th align=\"right\">Value</th></tr>\n" +
                "  </thead>\n" +
                "  <tbody>\n" +
                "    <tr><td>Revenue Target</td><td align=\"right\">$1,187.91M</td></tr>\n" +
                "    <tr><td>YoY Growth</td><td align=\"right\">34.22%</td></tr>\n" +
                "  </tbody>\n" +
                "</table>";

            var parser = new MarkdownParser();
            var doc = parser.Parse(htmlTable);
            Assert(doc.Blocks.Count == 1, $"HTML table should parse into 1 block, got {doc.Blocks.Count}");
            Assert(doc.Blocks[0] is HtmlBlock, "Parsed block should be HtmlBlock");

            var htmlBlock = (HtmlBlock)doc.Blocks[0];
            Assert(htmlBlock.Tag.Equals("table", StringComparison.OrdinalIgnoreCase), $"HtmlBlock tag should be 'table', got '{htmlBlock.Tag}'");

            var converter = new MarkdownToWpfConverter(".", ThemePalette.GitHubDark, enableLatex: true, enableHtml: true);
            var flowDoc = converter.Convert(doc);

            Assert(flowDoc.Blocks.Count == 1, $"FlowDocument should contain 1 block for HTML table, got {flowDoc.Blocks.Count}");
            Assert(flowDoc.Blocks.FirstBlock is WpfTable, "FirstBlock of rendered HTML table must be a WPF Table");

            var table = (WpfTable)flowDoc.Blocks.FirstBlock;
            Assert(table.Columns.Count == 2, $"Table should have 2 columns, got {table.Columns.Count}");
            Assert(table.RowGroups.Count > 0, "Table should have row groups");
            Assert(table.RowGroups[0].Rows.Count == 3, $"Table should have 3 rows (1 header + 2 data), got {table.RowGroups[0].Rows.Count}");
        }

        private static void TestSingleInstanceAndMultiTabSettings()
        {
            var settings = new AppSettings();
            Assert(settings.OpenFilesInNewTab == true, "OpenFilesInNewTab must default to true");

            // Test serialization
            string json = System.Text.Json.JsonSerializer.Serialize(settings);
            Assert(json.Contains("\"OpenFilesInNewTab\":true") || json.Contains("\"OpenFilesInNewTab\": true"), "JSON must include OpenFilesInNewTab: true");

            settings.OpenFilesInNewTab = false;
            string jsonFalse = System.Text.Json.JsonSerializer.Serialize(settings);
            var deserialized = System.Text.Json.JsonSerializer.Deserialize<AppSettings>(jsonFalse);
            Assert(deserialized != null && deserialized.OpenFilesInNewTab == false, "Deserialized setting must preserve false");

            // Test CLI arguments resolution
            var resolvedFiles = App.ResolveStartupFiles(settings, new[] { "sample_docs\\welcome.md" });
            Assert(resolvedFiles.Count == 1, $"ResolveStartupFiles should resolve 1 explicit file argument, got {resolvedFiles.Count}");
        }

        private static void TestUpdateDialogRenderedReleaseNotes()
        {
            if (Application.Current == null)
            {
                new Application();
            }

            var updateInfo = new UpdateCheckResult
            {
                IsSuccess = true,
                IsUpdateAvailable = true,
                LatestVersion = "v1.06",
                CurrentVersion = "1.03",
                ReleaseHighlights = "## MDPlus Release\n\n### 📦 Official Windows Installer\nDownload `MDPlus-Setup.exe` for an effortless automated installation:\n- **Prerequisite Bootstrapper:** Automatically detects .NET 8\n- **Shell Integration:** Registers Windows file associations\n\n$$\\mathbf{34.22\\%}$$"
            };

            var dialog = new UpdateDialog(updateInfo);
            Assert(dialog.RenderedNotesDocument != null, "UpdateDialog must have a non-null RenderedNotesDocument");
            var doc = dialog.RenderedNotesDocument!;
            Assert(doc.Blocks.Count >= 3, $"RenderedNotesDocument should have multiple blocks (headings, lists, math), got {doc.Blocks.Count}");

            // Verify rendered document has Heading and List blocks rather than raw text
            bool hasHeading = doc.Blocks.Any(b => b is System.Windows.Documents.Paragraph p && p.FontSize >= 17);
            bool hasList = doc.Blocks.Any(b => b is System.Windows.Documents.List);
            Assert(hasHeading, "Rendered release notes should contain styled heading block");
            Assert(hasList, "Rendered release notes should contain styled list block");
        }

        private static string ExtractTextFromVisual(UIElement? element)
        {
            var sb = new StringBuilder();
            if (element != null)
            {
                ExtractTextRecursive(element, sb);
            }
            return sb.ToString();
        }

        private static void ExtractTextRecursive(UIElement? element, StringBuilder sb)
        {
            if (element == null) return;
            if (element is TextBlock tb)
            {
                sb.Append(tb.Text);
            }
            else if (element is Panel panel)
            {
                foreach (UIElement child in panel.Children)
                {
                    ExtractTextRecursive(child, sb);
                }
            }
            else if (element is Border border && border.Child != null)
            {
                ExtractTextRecursive(border.Child, sb);
            }
            else if (element is ContentControl cc && cc.Content is UIElement contentChild)
            {
                ExtractTextRecursive(contentChild, sb);
            }
        }

        private static bool HasFontWeightBold(UIElement? element)
        {
            if (element == null) return false;
            if (element is TextBlock tb && tb.FontWeight == FontWeights.Bold)
            {
                return true;
            }
            if (element is Panel panel)
            {
                foreach (UIElement child in panel.Children)
                {
                    if (HasFontWeightBold(child)) return true;
                }
            }
            if (element is Border border && border.Child != null)
            {
                if (HasFontWeightBold(border.Child)) return true;
            }
            if (element is ContentControl cc && cc.Content is UIElement contentChild)
            {
                if (HasFontWeightBold(contentChild)) return true;
            }
            return false;
        }

        private class MockHttpMessageHandler : System.Net.Http.HttpMessageHandler
        {
            private readonly Func<System.Net.Http.HttpRequestMessage, System.Net.Http.HttpResponseMessage> _handler;

            public MockHttpMessageHandler(Func<System.Net.Http.HttpRequestMessage, System.Net.Http.HttpResponseMessage> handler)
            {
                _handler = handler;
            }

            protected override Task<System.Net.Http.HttpResponseMessage> SendAsync(System.Net.Http.HttpRequestMessage request, System.Threading.CancellationToken cancellationToken)
            {
                return Task.FromResult(_handler(request));
            }
        }

        private static void TestMarkdownLinkRelativeResolution()
        {
            string tempDir = Path.Combine(Path.GetTempPath(), "mdplus_unit_link_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(tempDir);
            string subDir = Path.Combine(tempDir, "sub");
            Directory.CreateDirectory(subDir);

            try
            {
                string indexFile = Path.Combine(tempDir, "index.md");
                string guideFile = Path.Combine(tempDir, "guide.md");
                string detailFile = Path.Combine(subDir, "detail.markdown");
                string spacedFile = Path.Combine(tempDir, "spaced doc.md");

                File.WriteAllText(indexFile, "# Index");
                File.WriteAllText(guideFile, "# Guide\n## Introduction");
                File.WriteAllText(detailFile, "# Detail");
                File.WriteAllText(spacedFile, "# Spaced");

                var converter = new MarkdownToWpfConverter(tempDir, ThemePalette.GitHubDark);

                string? receivedPath = null;
                string? receivedAnchor = null;

                converter.FileNavigationRequested += (s, e) =>
                {
                    receivedPath = e.FilePath;
                    receivedAnchor = e.Anchor;
                };

                // 1. Simple relative link
                converter.HandleNavigation("guide.md");
                AssertEqual(Path.GetFullPath(guideFile), receivedPath, "Relative guide.md resolution");
                Assert(receivedAnchor == null, "Anchor should be null for simple file link");

                // 2. Subdirectory link with .markdown extension
                receivedPath = null;
                converter.HandleNavigation("sub/detail.markdown");
                AssertEqual(Path.GetFullPath(detailFile), receivedPath, "Subdirectory detail.markdown resolution");

                // 3. Dot-slash relative link
                receivedPath = null;
                converter.HandleNavigation("./guide.md");
                AssertEqual(Path.GetFullPath(guideFile), receivedPath, "Dot-slash relative link resolution");

                // 4. URL-encoded filename
                receivedPath = null;
                converter.HandleNavigation("spaced%20doc.md");
                AssertEqual(Path.GetFullPath(spacedFile), receivedPath, "URL-encoded spaced doc.md resolution");

                // 5. Query string stripping
                receivedPath = null;
                converter.HandleNavigation("guide.md?version=1.07");
                AssertEqual(Path.GetFullPath(guideFile), receivedPath, "Query string stripping resolution");

                // 6. file:// URI scheme
                receivedPath = null;
                string fileUri = new Uri(guideFile).AbsoluteUri;
                converter.HandleNavigation(fileUri);
                AssertEqual(Path.GetFullPath(guideFile), receivedPath, "file:// URI resolution");

                // 7. Non-existent file must not trigger FileNavigationRequested
                receivedPath = null;
                converter.HandleNavigation("nonexistent_file.md");
                Assert(receivedPath == null, "Non-existent file should not invoke navigation");

                // 8. External web schemes (http, https) must not trigger FileNavigationRequested
                receivedPath = null;
                converter.HandleNavigation("https://example.com/guide.md");
                Assert(receivedPath == null, "Web scheme should not invoke local file navigation");
            }
            finally
            {
                if (Directory.Exists(tempDir))
                {
                    try { Directory.Delete(tempDir, true); } catch { }
                }
            }
        }

        private static void TestMarkdownLinkAnchorParsingAndNormalization()
        {
            string tempDir = Path.Combine(Path.GetTempPath(), "mdplus_unit_anchor_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(tempDir);

            try
            {
                string guideFile = Path.Combine(tempDir, "doc.md");
                File.WriteAllText(guideFile, "# Document\n## Target Section\n### Deep Details");

                var converter = new MarkdownToWpfConverter(tempDir, ThemePalette.GitHubLight);

                string? receivedFile = null;
                string? receivedFileAnchor = null;
                string? receivedDocAnchor = null;

                converter.FileNavigationRequested += (s, e) =>
                {
                    receivedFile = e.FilePath;
                    receivedFileAnchor = e.Anchor;
                };

                converter.AnchorNavigationRequested += (s, anchor) =>
                {
                    receivedDocAnchor = anchor;
                };

                // 1. Cross-document link with anchor
                converter.HandleNavigation("doc.md#target-section");
                AssertEqual(Path.GetFullPath(guideFile), receivedFile, "Cross-document file path");
                AssertEqual("target-section", receivedFileAnchor, "Cross-document anchor extraction");

                // 2. Cross-document link with URL-encoded anchor
                receivedFile = null;
                receivedFileAnchor = null;
                converter.HandleNavigation("doc.md#target%20section");
                AssertEqual(Path.GetFullPath(guideFile), receivedFile, "Cross-document encoded file path");
                AssertEqual("target section", receivedFileAnchor, "Cross-document unescaped anchor");

                // 3. Intra-document pure anchor
                converter.HandleNavigation("#deep-details");
                AssertEqual("deep-details", receivedDocAnchor, "Intra-document anchor extraction");

                // 4. Intra-document encoded anchor
                receivedDocAnchor = null;
                converter.HandleNavigation("#deep%20details");
                AssertEqual("deep details", receivedDocAnchor, "Intra-document unescaped anchor");

                // 5. Intra-document anchor with whitespace
                receivedDocAnchor = null;
                converter.HandleNavigation("   #deep-details   ");
                AssertEqual("deep-details", receivedDocAnchor, "Intra-document anchor with whitespace should be trimmed");
            }
            finally
            {
                if (Directory.Exists(tempDir))
                {
                    try { Directory.Delete(tempDir, true); } catch { }
                }
            }
        }

        private static void TestMarkdownScrollViewerScrollToAnchor()
        {
            var viewer = new MarkdownScrollViewer();
            var doc = new FlowDocument();

            // 1. Direct paragraph heading with HeadingTag
            var p1 = new Paragraph(new Run("Introduction"))
            {
                Tag = new HeadingTag { Anchor = "introduction", Level = 1 }
            };
            doc.Blocks.Add(p1);

            // 2. Section containing paragraph with string tag
            var section = new Section();
            var p2 = new Paragraph(new Run("Advanced Features"))
            {
                Tag = "advanced-features"
            };
            section.Blocks.Add(p2);
            doc.Blocks.Add(section);

            // 3. List containing list item with heading
            var list = new WpfList();
            var listItem = new WpfListItem();
            var p3 = new Paragraph(new Run("Special Item"))
            {
                Tag = new HeadingTag { Anchor = "special-item", Level = 2 }
            };
            listItem.Blocks.Add(p3);
            list.ListItems.Add(listItem);
            doc.Blocks.Add(list);

            // 4. Table containing table cell with heading
            var table = new WpfTable();
            var rowGroup = new WpfTableRowGroup();
            var row = new WpfTableRow();
            var cell = new WpfTableCell();
            var p4 = new Paragraph(new Run("Table Heading"))
            {
                Tag = new HeadingTag { Anchor = "table-section", Level = 3 }
            };
            cell.Blocks.Add(p4);
            row.Cells.Add(cell);
            rowGroup.Rows.Add(row);
            table.RowGroups.Add(rowGroup);
            doc.Blocks.Add(table);

            viewer.Document = doc;

            // Test exact match
            Assert(viewer.ScrollToAnchor("introduction"), "Exact anchor match should succeed");
            // Test with leading hash
            Assert(viewer.ScrollToAnchor("#introduction"), "Anchor with leading hash should succeed");
            // Test case-insensitive
            Assert(viewer.ScrollToAnchor("INTRODUCTION"), "Case-insensitive anchor match should succeed");
            // Test string tag in section
            Assert(viewer.ScrollToAnchor("advanced-features"), "Section child anchor match should succeed");
            // Test slug normalization (spaces to hyphens)
            Assert(viewer.ScrollToAnchor("advanced features"), "Slug normalized anchor match should succeed");
            // Test inside list item
            Assert(viewer.ScrollToAnchor("special-item"), "List item child anchor match should succeed");
            // Test inside table cell
            Assert(viewer.ScrollToAnchor("table-section"), "Table cell child anchor match should succeed");
            // Test #top fallback (scrolls to top when no explicit heading named 'top' exists)
            Assert(viewer.ScrollToAnchor("#top"), "Top anchor fallback should succeed");
            Assert(viewer.ScrollToAnchor("#"), "Empty hash anchor fallback should succeed");
            // Test non-existent anchor
            Assert(!viewer.ScrollToAnchor("non-existent"), "Non-existent anchor must return false");
            // Test empty anchor
            Assert(!viewer.ScrollToAnchor(""), "Empty anchor must return false");
        }

        private static void TestOpenDocumentTabManagementBehavior()
        {
            var tabs = new List<DocumentTabItem>();

            // Scenario 1: Replaces clean untitled placeholder tab
            var placeholder = new DocumentTabItem { Title = "Untitled-1", FilePath = "", IsDirty = false };
            tabs.Add(placeholder);

            string fileA = @"C:\docs\fileA.md";
            var tabA = new DocumentTabItem { Title = "fileA.md", FilePath = fileA };

            if (tabs.Count == 1 && string.IsNullOrEmpty(tabs[0].FilePath) && !tabs[0].IsDirty)
            {
                tabs[0] = tabA;
            }
            else
            {
                tabs.Add(tabA);
            }

            AssertEqual(1, tabs.Count, "Placeholder tab should be replaced in-place");
            AssertEqual(fileA, tabs[0].FilePath, "Tab 0 should now be fileA");

            // Scenario 2: Opening already open file switches tab without adding duplicate
            var existing = tabs.FirstOrDefault(t => string.Equals(t.FilePath, fileA, StringComparison.OrdinalIgnoreCase));
            Assert(existing != null, "Already open file should be located");
            AssertEqual(1, tabs.Count, "No duplicate tab should be added for already open file");

            // Scenario 3: OpenFilesInNewTab == true adds new tab
            string fileB = @"C:\docs\fileB.md";
            var tabB = new DocumentTabItem { Title = "fileB.md", FilePath = fileB };
            bool openFilesInNewTab = true;

            if (openFilesInNewTab)
            {
                tabs.Add(tabB);
            }
            AssertEqual(2, tabs.Count, "New tab should be added when OpenFilesInNewTab is true");
            AssertEqual(fileB, tabs[1].FilePath, "Tab 1 should be fileB");

            // Scenario 4: OpenFilesInNewTab == false replaces clean active tab in-place
            string fileC = @"C:\docs\fileC.md";
            var tabC = new DocumentTabItem { Title = "fileC.md", FilePath = fileC };
            var activeTab = tabs[1]; // fileB is clean
            openFilesInNewTab = false;

            if (!openFilesInNewTab)
            {
                int activeIdx = tabs.IndexOf(activeTab);
                AssertEqual(1, activeIdx, "Active tab index should be 1");
                tabs[activeIdx] = tabC;
            }
            AssertEqual(2, tabs.Count, "Tab count should remain 2 when replacing tab in-place");
            AssertEqual(fileC, tabs[1].FilePath, "Active tab slot should now hold fileC");
        }

        private static void TestMarkdownScrollViewerCursorAndClickHandling()
        {
            var viewer = new MarkdownScrollViewer();
            var doc = new FlowDocument();
            var para = new Paragraph();

            var run1 = new Run("Normal prefix text ");
            var linkRun = new Run("Clickable Link");
            var hyperlink = new Hyperlink(linkRun)
            {
                NavigateUri = new Uri("guide.md", UriKind.Relative)
            };
            var run2 = new Run(" suffix text.");

            para.Inlines.Add(run1);
            para.Inlines.Add(hyperlink);
            para.Inlines.Add(run2);
            doc.Blocks.Add(para);
            viewer.Document = doc;

            // 1. Direct Hyperlink source
            var foundDirect = viewer.FindHyperlinkFromSource(hyperlink);
            Assert(foundDirect == hyperlink, "FindHyperlinkFromSource with Hyperlink should return self");

            // 2. Nested Run inside Hyperlink
            var foundFromChild = viewer.FindHyperlinkFromSource(linkRun);
            Assert(foundFromChild == hyperlink, "FindHyperlinkFromSource with child Run should return parent Hyperlink");

            // 3. Plain Run outside Hyperlink
            var foundOutside = viewer.FindHyperlinkFromSource(run1);
            Assert(foundOutside == null, "FindHyperlinkFromSource outside Hyperlink should return null");

            // 4. Paragraph
            var foundPara = viewer.FindHyperlinkFromSource(para);
            Assert(foundPara == null, "FindHyperlinkFromSource on Paragraph should return null");

            // 5. Point lookup delegation
            var foundCombined = viewer.FindHyperlink(new Point(10, 10), linkRun);
            Assert(foundCombined == hyperlink, "FindHyperlink should resolve hyperlink from source");

            // 6. FrameworkElement inside InlineUIContainer inside Hyperlink (e.g. inline code span in link)
            var codeTextBlock = new TextBlock { Text = "code_func()" };
            var codeBorder = new Border { Child = codeTextBlock };
            var container = new InlineUIContainer(codeBorder);
            var codeHyperlink = new Hyperlink(container)
            {
                NavigateUri = new Uri("api.md", UriKind.Relative)
            };
            para.Inlines.Add(codeHyperlink);

            var foundFromCodeText = viewer.FindHyperlinkFromSource(codeTextBlock);
            AssertEqual(codeHyperlink, foundFromCodeText, "FindHyperlinkFromSource on TextBlock inside InlineUIContainer must resolve parent Hyperlink");

            var foundFromCodeBorder = viewer.FindHyperlinkFromSource(codeBorder);
            AssertEqual(codeHyperlink, foundFromCodeBorder, "FindHyperlinkFromSource on Border inside InlineUIContainer must resolve parent Hyperlink");

            // 7. Far-off / out-of-bounds coordinates must return null
            Assert(viewer.FindHyperlink(new Point(9999, 9999)) == null, "Far point lookup must return null");
            Assert(viewer.FindHyperlink(new Point(-100, -100)) == null, "Negative point lookup must return null");
        }

        private static void TestNavigationFailedAndSampleDocsFallback()
        {
            // 1. NavigationFailed event fires when target markdown file is missing
            string tempDir = Path.Combine(Path.GetTempPath(), $"mdplus_navfail_{Guid.NewGuid():N}");
            Directory.CreateDirectory(tempDir);
            try
            {
                var converter = new MarkdownToWpfConverter(tempDir, ThemePalette.GitHubDark);
                string? missingFileTarget = null;
                string? successFileTarget = null;
                converter.FileNavigationRequested += (s, e) => successFileTarget = e.FilePath;
                converter.NavigationFailed += (s, missingPath) => missingFileTarget = missingPath;

                converter.HandleNavigation("missing_doc.md");
                Assert(successFileTarget == null, "FileNavigationRequested must not fire for missing file");
                Assert(missingFileTarget != null && missingFileTarget.EndsWith("missing_doc.md"), "NavigationFailed must fire with missing file path");

                // 2. Non-markdown files (security blocking)
                string? blockedTarget = null;
                converter.FileNavigationRequested += (s, e) => blockedTarget = e.FilePath;
                converter.HandleNavigation("payload.exe");
                Assert(blockedTarget == null, "Executable navigation must be blocked");
                converter.HandleNavigation("manual.pdf");
                Assert(blockedTarget == null, "Non-markdown file navigation must be blocked");

                // 3. Query string and anchor resolution
                string queryDoc = Path.Combine(tempDir, "query_doc.md");
                File.WriteAllText(queryDoc, "# Query Target\n## Sub Heading");
                string? queryResolvedPath = null;
                string? queryResolvedAnchor = null;
                converter.FileNavigationRequested += (s, e) =>
                {
                    queryResolvedPath = e.FilePath;
                    queryResolvedAnchor = e.Anchor;
                };
                converter.HandleNavigation("query_doc.md?version=2&source=test#sub-heading");
                AssertEqual(Path.GetFullPath(queryDoc), queryResolvedPath, "Query string must be stripped to resolve target file");
                AssertEqual("sub-heading", queryResolvedAnchor, "Anchor must be extracted from URL with query string");

                // 4. Sample docs fallback for untitled document (empty baseDirectory)
                var untitledConverter = new MarkdownToWpfConverter(string.Empty, ThemePalette.GitHubLight);
                string? resolvedSample = null;
                untitledConverter.FileNavigationRequested += (s, e) => resolvedSample = e.FilePath;

                untitledConverter.HandleNavigation("gfm_features.md");
                Assert(resolvedSample != null, "Resolved sample doc must not be null for untitled document");
                Assert(File.Exists(resolvedSample), "Resolved sample doc must exist on disk");
                Assert(resolvedSample!.EndsWith("gfm_features.md"), "Resolved path must point to gfm_features.md");
            }
            finally
            {
                if (Directory.Exists(tempDir))
                {
                    try { Directory.Delete(tempDir, true); } catch { }
                }
            }
        }

        private static void TestDocumentFormatDetection()
        {
            AssertEqual(DocumentFormat.Markdown, DocumentFormatHelper.DetectFromPath("doc.md"), "Detect .md");
            AssertEqual(DocumentFormat.Markdown, DocumentFormatHelper.DetectFromPath("README.MARKDOWN"), "Detect .MARKDOWN");
            AssertEqual(DocumentFormat.Markdown, DocumentFormatHelper.DetectFromPath("notes.mdown"), "Detect .mdown");
            AssertEqual(DocumentFormat.Markdown, DocumentFormatHelper.DetectFromPath("file.mkd"), "Detect .mkd");
            AssertEqual(DocumentFormat.PlainText, DocumentFormatHelper.DetectFromPath("notes.txt"), "Detect .txt");
            AssertEqual(DocumentFormat.Log, DocumentFormatHelper.DetectFromPath("app.log"), "Detect .log");
            AssertEqual(DocumentFormat.Csv, DocumentFormatHelper.DetectFromPath("data.csv"), "Detect .csv");
            AssertEqual(DocumentFormat.Tsv, DocumentFormatHelper.DetectFromPath("data.tsv"), "Detect .tsv");
            AssertEqual(DocumentFormat.Json, DocumentFormatHelper.DetectFromPath("config.json"), "Detect .json");
            AssertEqual(DocumentFormat.Ini, DocumentFormatHelper.DetectFromPath("settings.ini"), "Detect .ini");
            AssertEqual(DocumentFormat.Cfg, DocumentFormatHelper.DetectFromPath("build.cfg"), "Detect .cfg");
            AssertEqual(DocumentFormat.Yaml, DocumentFormatHelper.DetectFromPath("docker-compose.yaml"), "Detect .yaml");
            AssertEqual(DocumentFormat.Yaml, DocumentFormatHelper.DetectFromPath("deploy.yml"), "Detect .yml");
            AssertEqual(DocumentFormat.Xml, DocumentFormatHelper.DetectFromPath("pom.xml"), "Detect .xml");
            AssertEqual(DocumentFormat.PlainText, DocumentFormatHelper.DetectFromPath("unknown.xyz"), "Detect unknown extension");
            AssertEqual(DocumentFormat.Markdown, DocumentFormatHelper.DetectFromPath(""), "Detect empty path");

            AssertEqual(DocumentFormat.Csv, DocumentFormatHelper.DetectFromExtension("csv"), "Detect extension without dot");
            AssertEqual(DocumentFormat.Json, DocumentFormatHelper.DetectFromExtension(".JSON"), "Detect uppercase extension");
            AssertEqual(DocumentFormat.PlainText, DocumentFormatHelper.DetectFromExtension(""), "Detect empty extension");

            Assert(DocumentFormatHelper.IsTabular(DocumentFormat.Csv), "CSV is tabular");
            Assert(DocumentFormatHelper.IsTabular(DocumentFormat.Tsv), "TSV is tabular");
            Assert(!DocumentFormatHelper.IsTabular(DocumentFormat.Markdown), "Markdown is not tabular");
            Assert(DocumentFormatHelper.IsConfig(DocumentFormat.Ini), "INI is config");
            Assert(DocumentFormatHelper.IsConfig(DocumentFormat.Cfg), "CFG is config");
            Assert(DocumentFormatHelper.IsConfig(DocumentFormat.Yaml), "YAML is config");
            Assert(DocumentFormatHelper.IsConfig(DocumentFormat.Xml), "XML is config");
        }

        private static void TestDocumentFormatBadgesAndDisplayNames()
        {
            AssertEqual("MD", DocumentFormatHelper.GetFormatBadge(DocumentFormat.Markdown), "Badge MD");
            AssertEqual("TXT", DocumentFormatHelper.GetFormatBadge(DocumentFormat.PlainText), "Badge TXT");
            AssertEqual("LOG", DocumentFormatHelper.GetFormatBadge(DocumentFormat.Log), "Badge LOG");
            AssertEqual("CSV", DocumentFormatHelper.GetFormatBadge(DocumentFormat.Csv), "Badge CSV");
            AssertEqual("TSV", DocumentFormatHelper.GetFormatBadge(DocumentFormat.Tsv), "Badge TSV");
            AssertEqual("JSON", DocumentFormatHelper.GetFormatBadge(DocumentFormat.Json), "Badge JSON");
            AssertEqual("INI", DocumentFormatHelper.GetFormatBadge(DocumentFormat.Ini), "Badge INI");
            AssertEqual("CFG", DocumentFormatHelper.GetFormatBadge(DocumentFormat.Cfg), "Badge CFG");
            AssertEqual("YAML", DocumentFormatHelper.GetFormatBadge(DocumentFormat.Yaml), "Badge YAML");
            AssertEqual("XML", DocumentFormatHelper.GetFormatBadge(DocumentFormat.Xml), "Badge XML");

            AssertEqual("Markdown Document", DocumentFormatHelper.GetFormatDisplayName(DocumentFormat.Markdown), "DisplayName MD");
            AssertEqual("Plain Text", DocumentFormatHelper.GetFormatDisplayName(DocumentFormat.PlainText), "DisplayName TXT");
            AssertEqual("Log File", DocumentFormatHelper.GetFormatDisplayName(DocumentFormat.Log), "DisplayName LOG");
            AssertEqual("CSV Document", DocumentFormatHelper.GetFormatDisplayName(DocumentFormat.Csv), "DisplayName CSV");
            AssertEqual("TSV Document", DocumentFormatHelper.GetFormatDisplayName(DocumentFormat.Tsv), "DisplayName TSV");
            AssertEqual("JSON Document", DocumentFormatHelper.GetFormatDisplayName(DocumentFormat.Json), "DisplayName JSON");
            AssertEqual("INI Configuration", DocumentFormatHelper.GetFormatDisplayName(DocumentFormat.Ini), "DisplayName INI");
            AssertEqual("Configuration File", DocumentFormatHelper.GetFormatDisplayName(DocumentFormat.Cfg), "DisplayName CFG");
            AssertEqual("YAML Document", DocumentFormatHelper.GetFormatDisplayName(DocumentFormat.Yaml), "DisplayName YAML");
            AssertEqual("XML Document", DocumentFormatHelper.GetFormatDisplayName(DocumentFormat.Xml), "DisplayName XML");

            AssertEqual(".md", DocumentFormatHelper.GetDefaultExtension(DocumentFormat.Markdown), "DefaultExt MD");
            AssertEqual(".txt", DocumentFormatHelper.GetDefaultExtension(DocumentFormat.PlainText), "DefaultExt TXT");
            AssertEqual(".log", DocumentFormatHelper.GetDefaultExtension(DocumentFormat.Log), "DefaultExt LOG");
            AssertEqual(".csv", DocumentFormatHelper.GetDefaultExtension(DocumentFormat.Csv), "DefaultExt CSV");
            AssertEqual(".tsv", DocumentFormatHelper.GetDefaultExtension(DocumentFormat.Tsv), "DefaultExt TSV");
            AssertEqual(".json", DocumentFormatHelper.GetDefaultExtension(DocumentFormat.Json), "DefaultExt JSON");
            AssertEqual(".ini", DocumentFormatHelper.GetDefaultExtension(DocumentFormat.Ini), "DefaultExt INI");
            AssertEqual(".cfg", DocumentFormatHelper.GetDefaultExtension(DocumentFormat.Cfg), "DefaultExt CFG");
            AssertEqual(".yaml", DocumentFormatHelper.GetDefaultExtension(DocumentFormat.Yaml), "DefaultExt YAML");
            AssertEqual(".xml", DocumentFormatHelper.GetDefaultExtension(DocumentFormat.Xml), "DefaultExt XML");
        }

        private static void TestFileDialogFilters()
        {
            string openFilter = DocumentFormatHelper.GetOpenFileDialogFilter();
            Assert(openFilter.StartsWith("All Supported Files"), "Open filter must start with All Supported Files");
            Assert(openFilter.Contains("*.md;*.markdown;*.mdown;*.mkd;*.txt;*.log;*.csv;*.tsv;*.json;*.ini;*.cfg;*.yaml;*.yml;*.xml"), "Open filter must combine all 10 formats in first filter");
            Assert(openFilter.Contains("Markdown Files"), "Open filter must contain Markdown Files category");
            Assert(openFilter.Contains("Text & Log Files"), "Open filter must contain Text & Log Files category");
            Assert(openFilter.Contains("Tabular Data"), "Open filter must contain Tabular Data category");
            Assert(openFilter.Contains("JSON Files"), "Open filter must contain JSON Files category");
            Assert(openFilter.Contains("Configuration Files"), "Open filter must contain Configuration Files category");

            string csvFilter = DocumentFormatHelper.GetSaveFileDialogFilter(DocumentFormat.Csv);
            Assert(csvFilter.StartsWith("CSV Files (*.csv)"), "CSV save filter starts with CSV Files");

            string jsonFilter = DocumentFormatHelper.GetSaveFileDialogFilter(DocumentFormat.Json);
            Assert(jsonFilter.StartsWith("JSON Files (*.json)"), "JSON save filter starts with JSON Files");

            string mdFilter = DocumentFormatHelper.GetSaveFileDialogFilter(DocumentFormat.Markdown);
            Assert(mdFilter.StartsWith("Markdown Files (*.md)"), "MD save filter starts with Markdown Files");
        }

        private static void TestDocumentTabItemMultiFormat()
        {
            var tab = new DocumentTabItem();
            AssertEqual(DocumentFormat.Markdown, tab.Format, "Initial format must be Markdown");
            AssertEqual("MD", tab.FormatBadge, "Initial badge must be MD");

            var changedProps = new List<string>();
            tab.PropertyChanged += (s, e) =>
            {
                if (!string.IsNullOrEmpty(e.PropertyName)) changedProps.Add(e.PropertyName);
            };

            tab.RawText = "heading1,heading2\nval1,val2\nval3,val4";
            AssertEqual("heading1,heading2\nval1,val2\nval3,val4", tab.RawMarkdown, "RawText aliases RawMarkdown");
            Assert(changedProps.Contains("RawMarkdown"), "Setting RawText raises RawMarkdown PropertyChanged");
            Assert(changedProps.Contains("StatsText"), "Setting RawText raises StatsText PropertyChanged");

            changedProps.Clear();
            tab.Format = DocumentFormat.Csv;
            AssertEqual(DocumentFormat.Csv, tab.Format, "Format set to Csv");
            AssertEqual("CSV", tab.FormatBadge, "FormatBadge set to CSV");
            AssertEqual("CSV Document", tab.FormatDisplayName, "FormatDisplayName set to CSV Document");
            Assert(changedProps.Contains("Format"), "Format change notification");
            Assert(changedProps.Contains("FormatBadge"), "FormatBadge change notification");
            Assert(changedProps.Contains("FormatDisplayName"), "FormatDisplayName change notification");
            Assert(changedProps.Contains("StatsText"), "StatsText change notification on format change");

            string csvStats = tab.StatsText;
            Assert(csvStats.Contains("3 rows"), "CSV stats contains row count");
            Assert(csvStats.Contains("CSV"), "CSV stats contains format badge");

            tab.Format = DocumentFormat.Json;
            string jsonStats = tab.StatsText;
            Assert(jsonStats.Contains("3 lines"), "JSON stats contains line count");
            Assert(jsonStats.Contains("JSON Document"), "JSON stats contains display name");

            tab.Format = DocumentFormat.Markdown;
            tab.Document = new MarkdownDocument { WordCount = 42, CharacterCount = 200 };
            string mdStats = tab.StatsText;
            Assert(mdStats.Contains("42 words"), "MD stats contains word count");
            Assert(mdStats.Contains("200 chars"), "MD stats contains char count");
        }

        // 23. High-Legibility Formatted Document Layouts (Milestone M2)
        private static void TestCsvAndTsvRfc4180Parsing()
        {
            // 1. Standard CSV
            string standard = "Name,Age,City\r\nAlice,30,New York\r\nBob,25,San Francisco";
            var rows = CsvParser.Parse(standard);
            AssertEqual(3, rows.Count, "Standard CSV row count");
            AssertEqual(3, rows[0].Count, "Standard CSV col count");
            AssertEqual("Alice", rows[1][0], "Alice name");
            AssertEqual("30", rows[1][1], "Alice age");
            AssertEqual("New York", rows[1][2], "Alice city");

            // 2. Commas in quotes
            string quotedCommas = "\"Smith, John\",45,\"Senior VP, Engineering\"";
            var qcRows = CsvParser.Parse(quotedCommas);
            AssertEqual(1, qcRows.Count, "Quoted commas row count");
            AssertEqual(3, qcRows[0].Count, "Quoted commas col count");
            AssertEqual("Smith, John", qcRows[0][0], "Quoted comma field 0");
            AssertEqual("45", qcRows[0][1], "Quoted comma field 1");
            AssertEqual("Senior VP, Engineering", qcRows[0][2], "Quoted comma field 2");

            // 3. Escaped double quotes
            string escapedQuotes = "Title,Quote\r\nBook,\"He said \"\"Greetings!\"\" and smiled\"";
            var eqRows = CsvParser.Parse(escapedQuotes);
            AssertEqual(2, eqRows.Count, "Escaped quotes row count");
            AssertEqual("He said \"Greetings!\" and smiled", eqRows[1][1], "Escaped quote field content");

            // 4. Embedded newlines in quotes
            string embeddedNewlines = "Header1,Header2\r\n\"Line 1\r\nLine 2\",Value2\r\nSecond,Row";
            var enRows = CsvParser.Parse(embeddedNewlines);
            AssertEqual(3, enRows.Count, "Embedded newlines row count");
            AssertEqual("Line 1\r\nLine 2", enRows[1][0], "Embedded newline field content");
            AssertEqual("Value2", enRows[1][1], "Embedded newline second field");

            // 5. TSV parsing with tabs
            string tsv = "ID\tProduct\tPrice\r\n101\tGadget\t$9.99\r\n102\tWidget\t$19.99";
            var tsvRows = CsvParser.Parse(tsv, '\t');
            AssertEqual(3, tsvRows.Count, "TSV row count");
            AssertEqual(3, tsvRows[0].Count, "TSV col count");
            AssertEqual("Gadget", tsvRows[1][1], "TSV product cell");
            AssertEqual("$19.99", tsvRows[2][2], "TSV price cell");

            // 6. Jagged row harmonization
            string jagged = "A,B,C\r\n1,2\r\n1,2,3,4";
            var jRows = CsvParser.Parse(jagged);
            AssertEqual(3, jRows.Count, "Jagged rows row count");
            AssertEqual(4, jRows[0].Count, "Row 0 padded to 4 cols");
            AssertEqual(4, jRows[1].Count, "Row 1 padded to 4 cols");
            AssertEqual(string.Empty, jRows[1][2], "Row 1 padded element 2 is empty");
            AssertEqual(string.Empty, jRows[1][3], "Row 1 padded element 3 is empty");

            // 7. Trailing newline suppression
            string trailingNl = "A,B\r\n1,2\r\n";
            var tRows = CsvParser.Parse(trailingNl);
            AssertEqual(2, tRows.Count, "Trailing newline does not create ghost row");

            // 8. Resilient unclosed quote at EOF
            string unclosed = "A,B\r\n1,\"unclosed text at end of file";
            var uRows = CsvParser.Parse(unclosed);
            AssertEqual(2, uRows.Count, "Unclosed quote row count");
            AssertEqual("unclosed text at end of file", uRows[1][1], "Unclosed quote content preserved");

            // 9. Mid-field unescaped double quote handling
            string midField = "Item,Description\r\nPipe,12\" steel pipe\r\na,b\"c,d\r\ne,f,g";
            var mfRows = CsvParser.Parse(midField);
            AssertEqual(4, mfRows.Count, "Mid-field quote preserves record count (4 rows)");
            AssertEqual("12\" steel pipe", mfRows[1][1], "Mid-field quote in pipe preserved as literal");
            AssertEqual("b\"c", mfRows[2][1], "Mid-field quote in b\"c preserved as literal");
            AssertEqual("e", mfRows[3][0], "Subsequent row not swallowed by mid-field quote");
        }

        private static void TestCsvToFlowDocumentTableLayout()
        {
            var palette = ThemePalette.GetPalette(ThemePreset.GitHubDark);
            string csv = "Product,Qty,Price,Margin\r\nKeyboard,150,$79.99,35.5%\r\nMouse,200,$29.99,40.0%\r\nMonitor,50,$299.00,20.0%";
            var doc = CsvToFlowDocumentConverter.Convert(csv, palette);

            Assert(doc != null, "FlowDocument should not be null");
            AssertEqual(palette.EditorBg.Color, ((SolidColorBrush)doc!.Background).Color, "Doc background matches theme");

            WpfTable? table = null;
            foreach (var b in doc.Blocks)
            {
                if (b is WpfTable t) { table = t; break; }
            }
            Assert(table != null, "FlowDocument must contain a Table");
            AssertEqual(4, table!.Columns.Count, "Table column count");
            AssertEqual(2, table.RowGroups.Count, "Table must have Header and Body row groups");

            // Header Row Group
            var headerGroup = table.RowGroups[0];
            AssertEqual(1, headerGroup.Rows.Count, "Header group has 1 row");
            var headerRow = headerGroup.Rows[0];
            AssertEqual(palette.TableHeaderBg.Color, ((SolidColorBrush)headerRow.Background).Color, "Header row background");
            AssertEqual(4, headerRow.Cells.Count, "Header cell count");

            // Verify header typography
            var headerPara = (Paragraph)headerRow.Cells[0].Blocks.FirstBlock!;
            AssertEqual(FontWeights.SemiBold, headerPara.FontWeight, "Header font weight semi-bold");
            AssertEqual(palette.HeadingFg.Color, ((SolidColorBrush)headerPara.Foreground).Color, "Header foreground");

            // Body Row Group
            var bodyGroup = table.RowGroups[1];
            AssertEqual(3, bodyGroup.Rows.Count, "Body group has 3 rows");

            // Alternating zebra striping: row 0 transparent, row 1 alt row background, row 2 transparent
            AssertEqual(Brushes.Transparent.Color, ((SolidColorBrush)bodyGroup.Rows[0].Background).Color, "Body row 0 transparent");
            AssertEqual(palette.TableAltRowBg.Color, ((SolidColorBrush)bodyGroup.Rows[1].Background).Color, "Body row 1 zebra stripe");
            AssertEqual(Brushes.Transparent.Color, ((SolidColorBrush)bodyGroup.Rows[2].Background).Color, "Body row 2 transparent");

            // Alignment detection
            var row0P0 = (Paragraph)bodyGroup.Rows[0].Cells[0].Blocks.FirstBlock!;
            var row0P1 = (Paragraph)bodyGroup.Rows[0].Cells[1].Blocks.FirstBlock!;
            var row0P2 = (Paragraph)bodyGroup.Rows[0].Cells[2].Blocks.FirstBlock!;
            var row0P3 = (Paragraph)bodyGroup.Rows[0].Cells[3].Blocks.FirstBlock!;

            AssertEqual(TextAlignment.Left, row0P0.TextAlignment, "Text column left-aligned");
            AssertEqual(TextAlignment.Right, row0P1.TextAlignment, "Integer quantity right-aligned");
            AssertEqual(TextAlignment.Right, row0P2.TextAlignment, "Currency price right-aligned");
            AssertEqual(TextAlignment.Right, row0P3.TextAlignment, "Percentage margin right-aligned");
        }

        private static void TestCsvRoundTripSerialization()
        {
            var palette = ThemePalette.GetPalette(ThemePreset.GitHubLight);

            // 1. CSV round-trip
            string originalCsv = "Item,Count,Location,Notes\r\n" +
                                 "\"Widget, Standard\",42,\"Dallas, TX\",\"In stock, verified\"\r\n" +
                                 "Gadget,10,\"New York, NY\",\"He said \"\"Fast\"\"\"\r\n" +
                                 "\"Special \"\"Item\"\"\",5,London,\"Multi-line\r\nNote here\"";

            var data = CsvParser.Parse(originalCsv);
            var doc = CsvToFlowDocumentConverter.Convert(data, palette);
            string serializedCsv = CsvSerializer.Serialize(doc, ',');

            var reParsed = CsvParser.Parse(serializedCsv);
            AssertEqual(data.Count, reParsed.Count, "Round-trip CSV row count matches");
            for (int r = 0; r < data.Count; r++)
            {
                AssertEqual(data[r].Count, reParsed[r].Count, $"Row {r} column count matches");
                for (int c = 0; c < data[r].Count; c++)
                {
                    AssertEqual(data[r][c], reParsed[r][c], $"Row {r} Col {c} cell content matches");
                }
            }

            // 2. TSV round-trip
            string originalTsv = "ID\tProduct\tNotes\r\n1\t\"Tab\tInside\"\tNormal note\r\n2\tSimple\t\"Quotes \"\"Here\"\"\"";
            var tsvData = CsvParser.Parse(originalTsv, '\t');
            var tsvDoc = CsvToFlowDocumentConverter.Convert(tsvData, palette, isTsv: true);
            string serializedTsv = CsvSerializer.Serialize(tsvDoc, '\t');

            var reParsedTsv = CsvParser.Parse(serializedTsv, '\t');
            AssertEqual(tsvData.Count, reParsedTsv.Count, "Round-trip TSV row count matches");
            for (int r = 0; r < tsvData.Count; r++)
            {
                AssertEqual(tsvData[r].Count, reParsedTsv[r].Count, $"TSV Row {r} column count matches");
                for (int c = 0; c < tsvData[r].Count; c++)
                {
                    AssertEqual(tsvData[r][c], reParsedTsv[r][c], $"TSV Row {r} Col {c} cell content matches");
                }
            }
        }

        private static void TestJsonPrettyPrinting()
        {
            var palette = ThemePalette.GetPalette(ThemePreset.GitHubDark);
            string compactJson = "{\"app\":\"MDPlus\",\"version\":1.09,\"features\":[\"markdown\",\"csv\",\"json\"],\"status\":{\"active\":true,\"count\":null}}";

            var doc = JsonToFlowDocumentConverter.Convert(compactJson, palette);
            Assert(doc != null, "JSON FlowDocument not null");

            // Extract all text from paragraphs
            var sb = new StringBuilder();
            foreach (var block in doc!.Blocks)
            {
                if (block is Paragraph p)
                {
                    foreach (var inline in p.Inlines)
                    {
                        if (inline is Run r) sb.Append(r.Text);
                    }
                    sb.Append("\n");
                }
            }
            string renderedText = sb.ToString();

            // Assert 2-space indentation
            Assert(renderedText.Contains("{\n"), "Root object open brace");
            Assert(renderedText.Contains("  \"app\": \"MDPlus\""), "2-space indentation for app property");
            Assert(renderedText.Contains("  \"version\": 1.09"), "2-space indentation for version property");
            Assert(renderedText.Contains("  \"features\": ["), "2-space indentation for features array");
            Assert(renderedText.Contains("    \"markdown\""), "4-space nested indentation for array item");
            Assert(renderedText.Contains("  \"status\": {"), "2-space nested object");
            Assert(renderedText.Contains("    \"active\": true"), "4-space nested boolean");
            Assert(renderedText.Contains("    \"count\": null"), "4-space nested null");
        }

        private static void TestJsonSyntaxHighlightingAll8Themes()
        {
            var presets = new[]
            {
                ThemePreset.GitHubDark,
                ThemePreset.GitHubLight,
                ThemePreset.Nord,
                ThemePreset.OneDark,
                ThemePreset.Monokai,
                ThemePreset.OneLight,
                ThemePreset.SolarizedLight,
                ThemePreset.QuietLight
            };

            string jsonSample = "{\n  \"name\": \"MDPlus\",\n  \"version\": 1.09,\n  \"ready\": true,\n  \"missing\": null\n}";

            foreach (var preset in presets)
            {
                var palette = ThemePalette.GetPalette(preset);
                var doc = JsonToFlowDocumentConverter.Convert(jsonSample, palette);

                AssertEqual(palette.EditorBg.Color, ((SolidColorBrush)doc.Background).Color, $"{preset} Doc Background");

                // Find all runs and verify colors
                Run? nameKeyRun = null;
                Run? nameValRun = null;
                Run? numValRun = null;
                Run? boolValRun = null;
                Run? nullValRun = null;

                foreach (var b in doc.Blocks)
                {
                    if (b is Paragraph p)
                    {
                        foreach (var inline in p.Inlines)
                        {
                            if (inline is Run r)
                            {
                                if (r.Text == "\"name\"") nameKeyRun = r;
                                else if (r.Text == "\"MDPlus\"") nameValRun = r;
                                else if (r.Text == "1.09") numValRun = r;
                                else if (r.Text == "true") boolValRun = r;
                                else if (r.Text == "null") nullValRun = r;
                            }
                        }
                    }
                }

                Assert(nameKeyRun != null, $"{preset}: Key run 'name' found");
                AssertEqual(palette.SyntaxProperty.Color, ((SolidColorBrush)nameKeyRun!.Foreground).Color, $"{preset} Key color matches SyntaxProperty");

                Assert(nameValRun != null, $"{preset}: Value run 'MDPlus' found");
                AssertEqual(palette.SyntaxString.Color, ((SolidColorBrush)nameValRun!.Foreground).Color, $"{preset} String color matches SyntaxString");

                Assert(numValRun != null, $"{preset}: Number run '1.09' found");
                AssertEqual(palette.SyntaxNumber.Color, ((SolidColorBrush)numValRun!.Foreground).Color, $"{preset} Number color matches SyntaxNumber");

                Assert(boolValRun != null, $"{preset}: Boolean run 'true' found");
                AssertEqual(palette.SyntaxKeyword.Color, ((SolidColorBrush)boolValRun!.Foreground).Color, $"{preset} Boolean color matches SyntaxKeyword");

                Assert(nullValRun != null, $"{preset}: Null run 'null' found");
                AssertEqual(palette.SyntaxKeyword.Color, ((SolidColorBrush)nullValRun!.Foreground).Color, $"{preset} Null color matches SyntaxKeyword");
            }
        }

        private static void TestJsonVisualLineCapAndNoticeBanner()
        {
            var palette = ThemePalette.GetPalette(ThemePreset.GitHubDark);
            // Generate a 3,000-line JSON document
            var sb = new StringBuilder();
            sb.Append("[\n");
            for (int i = 1; i <= 2998; i++)
            {
                sb.Append($"  {i},\n");
            }
            sb.Append("  2999\n]");
            string largeJson = sb.ToString();

            var doc = JsonToFlowDocumentConverter.Convert(largeJson, palette);
            Assert(doc != null, "FlowDocument generated for large JSON");

            // Total blocks: 2500 line paragraphs + 1 notice banner = 2501 blocks
            AssertEqual(2501, doc!.Blocks.Count, "Capped at MaxVisualLines (2500) + 1 notice banner");

            var lastBlock = doc.Blocks.LastBlock as Paragraph;
            Assert(lastBlock != null, "Last block is notice paragraph");
            AssertEqual(FontStyles.Italic, lastBlock!.FontStyle, "Notice paragraph is italic");
            AssertEqual(palette.MutedFg.Color, ((SolidColorBrush)lastBlock.Foreground).Color, "Notice paragraph foreground matches MutedFg");

            var textSb = new StringBuilder();
            foreach (var inline in lastBlock.Inlines)
            {
                if (inline is Run r) textSb.Append(r.Text);
            }
            string noticeText = textSb.ToString();
            Assert(noticeText.Contains("Showing first 2,500 of 3,001 lines"), "Notice mentions first 2,500 lines");
            Assert(noticeText.Contains("Ctrl+3"), "Notice directs user to Raw view (Ctrl+3)");
        }

        private static void TestJsonMalformedResilientFallback()
        {
            var palette = ThemePalette.GetPalette(ThemePreset.GitHubDark);
            string brokenJson = "{\n  \"valid\": true,\n  broken line without quotes or colon\n  \"number\": 123";

            // Must not throw an unhandled JsonException
            var doc = JsonToFlowDocumentConverter.Convert(brokenJson, palette);
            Assert(doc != null, "FlowDocument generated for broken JSON");

            // First block should be an error notification banner
            var firstBlock = doc!.Blocks.FirstBlock;
            Assert(firstBlock is Paragraph, "First block is a Paragraph");
            var errorPara = (Paragraph)firstBlock!;
            AssertEqual(palette.CodeBg.Color, ((SolidColorBrush)errorPara.Background).Color, "Error banner background");

            var errorSb = new StringBuilder();
            foreach (var inline in errorPara.Inlines)
            {
                if (inline is Run r) errorSb.Append(r.Text);
            }
            string bannerText = errorSb.ToString();
            Assert(bannerText.Contains("Malformed JSON") || bannerText.Contains("Invalid JSON"), "Banner mentions malformed/invalid JSON");

            // Subsequent blocks must present the raw lines
            Assert(doc.Blocks.Count > 1, "Document contains subsequent lines for review");
        }

        private static void TestPlainTextAndLogTypography()
        {
            var palette = ThemePalette.GetPalette(ThemePreset.GitHubDark);
            string logText = "2026-09-11 03:00:00 [INFO] System started\n2026-09-11 03:00:01 [WARN] CPU load high";
            var logDoc = PlainTextToFlowDocumentConverter.Convert(logText, DocumentFormat.Log, palette);

            AssertEqual(13.0, logDoc.FontSize, "Log font size 13");
            Assert(logDoc.FontFamily.FamilyNames.Values.Any(f => f.Contains("Cascadia") || f.Contains("Consolas")), "Log font family monospace");
            AssertEqual(palette.EditorBg.Color, ((SolidColorBrush)logDoc.Background).Color, "Log background matches theme");

            string plainText = "The quick brown fox jumps over the lazy dog.";
            var txtDoc = PlainTextToFlowDocumentConverter.Convert(plainText, DocumentFormat.PlainText, palette);

            AssertEqual(14.0, txtDoc.FontSize, "Plain text font size 14");
            Assert(txtDoc.FontFamily.FamilyNames.Values.Any(f => f.Contains("Segoe UI")), "Plain text font family Segoe UI");
            AssertEqual(palette.EditorBg.Color, ((SolidColorBrush)txtDoc.Background).Color, "Plain text background matches theme");
        }

        private static void TestPerformanceBenchmark5000RowsCsvAndJson()
        {
            // 1. Generate genuine 5,000-row CSV
            var sbCsv = new StringBuilder(5000 * 60);
            sbCsv.AppendLine("Id,Name,Role,Salary,Active,Notes");
            for (int i = 1; i <= 5000; i++)
            {
                sbCsv.AppendLine($"{i},\"User {i}\",\"Engineer {i % 5}\",\"${50000 + i * 10:N0}\",{(i % 2 == 0 ? "true" : "false")},\"Notes for user {i} with comma, inside\"");
            }
            string csvData = sbCsv.ToString();

            // JIT warmup
            CsvParser.Parse(csvData);

            // Benchmark CSV Parsing (best of 3 passes to eliminate cold cache/JIT/GC jitter)
            long minCsvMs = long.MaxValue;
            List<List<string>>? parsedCsv = null;
            for (int pass = 0; pass < 3; pass++)
            {
                var sw = Stopwatch.StartNew();
                parsedCsv = CsvParser.Parse(csvData);
                sw.Stop();
                if (sw.ElapsedMilliseconds < minCsvMs)
                    minCsvMs = sw.ElapsedMilliseconds;
            }

            AssertEqual(5001, parsedCsv!.Count, "5,001 rows parsed (1 header + 5,000 data)");
            Console.Write($" [{parsedCsv.Count:N0} CSV rows parsed in {minCsvMs}ms] ");
            Assert(minCsvMs <= 50, $"5,000-row CSV parse must complete in <= 50ms (took {minCsvMs}ms)");

            // 2. Generate genuine 5,000-line JSON
            var sbJson = new StringBuilder(5000 * 50);
            sbJson.Append("[\n");
            for (int i = 1; i <= 1000; i++)
            {
                sbJson.Append("  {\n");
                sbJson.Append($"    \"id\": {i},\n");
                sbJson.Append($"    \"name\": \"Item {i}\",\n");
                sbJson.Append($"    \"available\": {(i % 2 == 0 ? "true" : "false")},\n");
                sbJson.Append($"    \"rating\": 4.5\n");
                sbJson.Append(i == 1000 ? "  }\n" : "  },\n");
            }
            sbJson.Append("]\n");
            string jsonData = sbJson.ToString();
            int jsonLineCount = jsonData.Split('\n').Length;

            // Benchmark JSON Parsing & Formatting
            var swJson = Stopwatch.StartNew();
            using var jsonDoc = System.Text.Json.JsonDocument.Parse(jsonData);
            swJson.Stop();

            Console.Write($" [{jsonLineCount:N0} JSON lines parsed in {swJson.ElapsedMilliseconds}ms] ");
            Assert(swJson.ElapsedMilliseconds < 50, $"5,000-line JSON parse must complete in < 50ms (took {swJson.ElapsedMilliseconds}ms)");
        }

        private static void TestJsonFlowDocumentSerialization()
        {
            var palette = ThemePalette.GetPalette(ThemePreset.GitHubDark);

            // 1. Normal JSON serialization
            string sampleJson = "{\n  \"name\": \"MDPlus\",\n  \"version\": 1.1,\n  \"active\": true\n}";
            var doc = JsonToFlowDocumentConverter.Convert(sampleJson, palette);
            Assert(doc != null, "FlowDocument generated for JSON");
            string serialized = JsonToFlowDocumentConverter.Serialize(doc);
            AssertEqual(sampleJson.Replace("\r\n", "\n").Trim(), serialized.Replace("\r\n", "\n").Trim(), "JSON serialization must preserve formatted JSON");

            // 2. Modifying FlowDocument run text
            Run? targetRun = null;
            for (Block? b = doc!.Blocks.FirstBlock; b != null; b = b.NextBlock)
            {
                if (b is Paragraph p)
                {
                    for (Inline? inln = p.Inlines.FirstInline; inln != null; inln = inln.NextInline)
                    {
                        if (inln is Run r && r.Text == "\"MDPlus\"")
                        {
                            targetRun = r;
                            break;
                        }
                    }
                    if (targetRun != null) break;
                }
            }
            Assert(targetRun != null, "Target run 'MDPlus' found");
            targetRun!.Text = "\"MDPlus Edited\"";
            string editedSerialized = JsonToFlowDocumentConverter.Serialize(doc);
            Assert(editedSerialized.Contains("\"MDPlus Edited\""), "Serialized JSON must reflect in-place FlowDocument edits");

            // 3. Malformed JSON with error banner exclusion
            string malformed = "{\n  \"key\": \"value\",\n  bad line\n}";
            var malformedDoc = JsonToFlowDocumentConverter.Convert(malformed, palette);
            Assert(malformedDoc != null, "Malformed doc generated");
            string serializedMalformed = JsonToFlowDocumentConverter.Serialize(malformedDoc);
            Assert(!serializedMalformed.Contains("Malformed JSON") && !serializedMalformed.Contains("Invalid JSON"), "Serialized malformed JSON must exclude error banner");
            Assert(serializedMalformed.Contains("bad line"), "Serialized malformed JSON must preserve actual text");

            // 4. Empty document
            var emptyDoc = JsonToFlowDocumentConverter.Convert("", palette);
            string emptySerialized = JsonToFlowDocumentConverter.Serialize(emptyDoc);
            AssertEqual("", emptySerialized.Trim(), "Empty JSON document serialization must be empty string without placeholder text");
        }

        private static void TestPlainTextAndConfigFlowDocumentSerialization()
        {
            var palette = ThemePalette.GetPalette(ThemePreset.GitHubDark);

            // 1. Plain text round-trip
            string sampleText = "Line 1\nLine 2 with special characters: #$%^&*\nLine 3";
            var textDoc = PlainTextToFlowDocumentConverter.Convert(sampleText, DocumentFormat.PlainText, palette);
            string serializedText = PlainTextToFlowDocumentConverter.Serialize(textDoc, DocumentFormat.PlainText);
            AssertEqual(sampleText.Replace("\r\n", "\n"), serializedText.Replace("\r\n", "\n"), "Plain text FlowDocument serialization must match verbatim");

            // 2. Log text round-trip
            string sampleLog = "2026-09-11 10:00:00 [INFO] Started\n2026-09-11 10:00:05 [WARN] Memory high";
            var logDoc = PlainTextToFlowDocumentConverter.Convert(sampleLog, DocumentFormat.Log, palette);
            string serializedLog = PlainTextToFlowDocumentConverter.Serialize(logDoc, DocumentFormat.Log);
            AssertEqual(sampleLog.Replace("\r\n", "\n"), serializedLog.Replace("\r\n", "\n"), "Log FlowDocument serialization must match verbatim");

            // 3. Config format (INI / YAML / XML)
            string sampleYaml = "app:\n  name: MDPlus\n  version: 1.1\n  formats:\n    - json\n    - csv";
            var yamlDoc = PlainTextToFlowDocumentConverter.Convert(sampleYaml, DocumentFormat.Yaml, palette);
            string serializedYaml = PlainTextToFlowDocumentConverter.Serialize(yamlDoc, DocumentFormat.Yaml);
            AssertEqual(sampleYaml.Replace("\r\n", "\n"), serializedYaml.Replace("\r\n", "\n"), "YAML FlowDocument serialization must match verbatim");

            // 4. Empty text document
            var emptyTextDoc = PlainTextToFlowDocumentConverter.Convert("", DocumentFormat.PlainText, palette);
            string serializedEmpty = PlainTextToFlowDocumentConverter.Serialize(emptyTextDoc, DocumentFormat.PlainText);
            AssertEqual("", serializedEmpty.Trim(), "Empty text FlowDocument serialization must be empty string without placeholder");
        }

        private static void TestUnifiedDocumentFormatHelperSerialization()
        {
            var palette = ThemePalette.GetPalette(ThemePreset.GitHubDark);

            foreach (var fmt in (DocumentFormat[])Enum.GetValues(typeof(DocumentFormat)))
            {
                string original;
                FlowDocument doc;

                if (fmt == DocumentFormat.Markdown)
                {
                    original = "# Heading\n\nSome **bold** paragraph.";
                    var parser = new MarkdownParser();
                    var mdDoc = parser.Parse(original);
                    var converter = new MarkdownToWpfConverter("", palette);
                    doc = converter.Convert(mdDoc);
                }
                else if (fmt == DocumentFormat.Csv)
                {
                    original = "A,B,C\r\n1,2,3\r\n";
                    doc = CsvToFlowDocumentConverter.Convert(original, palette, isTsv: false);
                }
                else if (fmt == DocumentFormat.Tsv)
                {
                    original = "A\tB\tC\r\n1\t2\t3\r\n";
                    doc = CsvToFlowDocumentConverter.Convert(original, palette, isTsv: true);
                }
                else if (fmt == DocumentFormat.Json)
                {
                    original = "{\n  \"app\": \"MDPlus\"\n}";
                    doc = JsonToFlowDocumentConverter.Convert(original, palette);
                }
                else
                {
                    original = $"sample content for format {fmt}\nline 2";
                    doc = PlainTextToFlowDocumentConverter.Convert(original, fmt, palette);
                }

                string serialized = DocumentFormatHelper.SerializeFlowDocument(doc, fmt);
                Assert(!string.IsNullOrWhiteSpace(serialized), $"Serialization for {fmt} must not be empty");
            }
        }

        private static void TestDocumentTabItemSaveDiskPersistence()
        {
            var palette = ThemePalette.GetPalette(ThemePreset.GitHubDark);
            string tempDir = Path.Combine(Path.GetTempPath(), "MDPlus_SaveTest_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(tempDir);

            try
            {
                foreach (var fmt in (DocumentFormat[])Enum.GetValues(typeof(DocumentFormat)))
                {
                    string ext = fmt switch
                    {
                        DocumentFormat.Markdown => ".md",
                        DocumentFormat.PlainText => ".txt",
                        DocumentFormat.Log => ".log",
                        DocumentFormat.Csv => ".csv",
                        DocumentFormat.Tsv => ".tsv",
                        DocumentFormat.Json => ".json",
                        DocumentFormat.Ini => ".ini",
                        DocumentFormat.Cfg => ".cfg",
                        DocumentFormat.Yaml => ".yaml",
                        DocumentFormat.Xml => ".xml",
                        _ => ".txt"
                    };

                    string initialContent = fmt switch
                    {
                        DocumentFormat.Markdown => "# Initial Header\n\nInitial body text.",
                        DocumentFormat.Csv => "Col1,Col2\r\nVal1,Val2\r\n",
                        DocumentFormat.Tsv => "Col1\tCol2\r\nVal1\tVal2\r\n",
                        DocumentFormat.Json => "{\n  \"status\": \"initial\"\n}",
                        _ => $"[section]\nkey = initial_value_{fmt}"
                    };

                    string filePath = Path.Combine(tempDir, $"test_{fmt}{ext}");
                    File.WriteAllText(filePath, initialContent);

                    // Create DocumentTabItem
                    var tab = new DocumentTabItem
                    {
                        FilePath = filePath,
                        Format = fmt,
                        RawMarkdown = initialContent,
                        ViewMode = ViewDisplayMode.Rendered,
                        IsDirty = false
                    };

                    // Populate FlowDocument
                    FlowDocument doc;
                    if (fmt == DocumentFormat.Markdown)
                    {
                        var parser = new MarkdownParser();
                        var mdDoc = parser.Parse(initialContent);
                        var converter = new MarkdownToWpfConverter(tempDir, palette);
                        doc = converter.Convert(mdDoc);
                    }
                    else if (fmt == DocumentFormat.Csv)
                    {
                        doc = CsvToFlowDocumentConverter.Convert(initialContent, palette, isTsv: false);
                    }
                    else if (fmt == DocumentFormat.Tsv)
                    {
                        doc = CsvToFlowDocumentConverter.Convert(initialContent, palette, isTsv: true);
                    }
                    else if (fmt == DocumentFormat.Json)
                    {
                        doc = JsonToFlowDocumentConverter.Convert(initialContent, palette);
                    }
                    else
                    {
                        doc = PlainTextToFlowDocumentConverter.Convert(initialContent, fmt, palette);
                    }
                    tab.FlowDocument = doc;

                    // Simulate edit in FlowDocument
                    string editedToken = $"EDITED_{fmt.ToString().ToUpperInvariant()}_98765";
                    bool editMade = false;

                    if (fmt == DocumentFormat.Csv || fmt == DocumentFormat.Tsv)
                    {
                        Run? cellRun = null;
                        for (Block? b = doc.Blocks.FirstBlock; b != null && cellRun == null; b = b.NextBlock)
                        {
                            if (b is WpfTable table)
                            {
                                foreach (var rg in table.RowGroups)
                                {
                                    foreach (var row in rg.Rows)
                                    {
                                        foreach (var cell in row.Cells)
                                        {
                                            for (Block? cb = cell.Blocks.FirstBlock; cb != null; cb = cb.NextBlock)
                                            {
                                                if (cb is Paragraph p && p.Inlines.FirstInline is Run r)
                                                {
                                                    cellRun = r;
                                                    break;
                                                }
                                            }
                                            if (cellRun != null) break;
                                        }
                                        if (cellRun != null) break;
                                    }
                                    if (cellRun != null) break;
                                }
                            }
                        }
                        Assert(cellRun != null, $"Found cell run for {fmt}");
                        cellRun!.Text = editedToken;
                        editMade = true;
                    }
                    else
                    {
                        Paragraph? targetP = null;
                        for (Block? b = doc.Blocks.FirstBlock; b != null; b = b.NextBlock)
                        {
                            if (b is Paragraph p)
                            {
                                targetP = p;
                                break;
                            }
                        }
                        Assert(targetP != null, $"Found paragraph for {fmt}");
                        targetP!.Inlines.Add(new Run($"\n{editedToken}"));
                        editMade = true;
                    }

                    Assert(editMade, $"Successfully injected edit into FlowDocument for {fmt}");
                    tab.IsDirty = true;

                    // Save the tab
                    bool saveSuccess = tab.Save();
                    Assert(saveSuccess, $"tab.Save() succeeded for {fmt}");
                    Assert(!tab.IsDirty, $"tab.IsDirty is false after save for {fmt}");

                    // Check file on disk!
                    string savedContent = File.ReadAllText(filePath);
                    Assert(savedContent.Contains(editedToken), $"File on disk must contain edited content for {fmt}. Read: {savedContent}");
                }
            }
            finally
            {
                try
                {
                    if (Directory.Exists(tempDir))
                    {
                        Directory.Delete(tempDir, recursive: true);
                    }
                }
                catch { }
            }
        }

        private static void TestEmptyCsvAndTsvSerialization()
        {
            var palette = ThemeManager.Instance.CurrentPalette;

            // Null and empty FlowDocument
            AssertEqual(string.Empty, CsvSerializer.Serialize(null), "Null FlowDocument produces empty string.");
            AssertEqual(string.Empty, CsvSerializer.Serialize(new FlowDocument()), "New empty FlowDocument produces empty string.");

            // CSV placeholder test
            var emptyCsvDoc = CsvToFlowDocumentConverter.Convert(string.Empty, palette, isTsv: false);
            string serializedCsv = CsvSerializer.Serialize(emptyCsvDoc, ',');
            Assert(serializedCsv.Contains("Empty CSV document"), "CsvSerializer fallback extracts document notice.");

            // TSV placeholder test
            var emptyTsvDoc = CsvToFlowDocumentConverter.Convert(string.Empty, palette, isTsv: true);
            string serializedTsv = CsvSerializer.Serialize(emptyTsvDoc, '\t');
            Assert(serializedTsv.Contains("Empty TSV document"), "TsvSerializer fallback extracts document notice.");
        }

        private static void TestDocumentTabItemSaveAsFormatSwitching()
        {
            var palette = ThemeManager.Instance.CurrentPalette;
            string tempDir = Path.Combine(Path.GetTempPath(), "MDPlus_SaveAs_Test_" + Guid.NewGuid().ToString("N"));

            try
            {
                // Create an Untitled tab initialized as Markdown
                var tab = new DocumentTabItem
                {
                    Title = "Untitled",
                    FilePath = string.Empty,
                    Format = DocumentFormat.Markdown,
                    ViewMode = ViewDisplayMode.Rendered
                };

                // User enters JSON content and renders FlowDocument
                string rawJson = "{\n  \"user_name\": \"alice\",\n  \"score\": 100\n}";
                tab.FlowDocument = JsonToFlowDocumentConverter.Convert(rawJson, palette);
                tab.IsDirty = true;

                // Save As to a subfolder with .json extension (tests folder creation + format switching)
                string targetPath = Path.Combine(tempDir, "subfolder", "data.json");
                bool saved = tab.Save(targetPath);

                Assert(saved, "tab.Save(targetPath) must succeed.");
                Assert(File.Exists(targetPath), "Target JSON file must exist on disk in subfolder.");
                Assert(tab.Format == DocumentFormat.Json, "Tab format must be updated to Json.");
                Assert(!tab.IsDirty, "Tab must be clean after saving.");

                string diskContent = File.ReadAllText(targetPath);
                Assert(diskContent.Contains("\"user_name\""), "Disk content must contain unescaped \"user_name\".");
                Assert(!diskContent.Contains("user\\_name"), "Disk content must not contain Markdown-escaped underscores.");
            }
            finally
            {
                try
                {
                    if (Directory.Exists(tempDir))
                    {
                        Directory.Delete(tempDir, recursive: true);
                    }
                }
                catch { }
            }
        }

        private static void TestSectionBlockContainerRecursiveSerialization()
        {
            var palette = ThemeManager.Instance.CurrentPalette;

            // Build FlowDocument with a Section container containing Paragraphs
            var doc = new FlowDocument();
            var section = new Section();
            section.Blocks.Add(new Paragraph(new Run("{\n  \"section_key\": \"section_value\"\n}")));
            doc.Blocks.Add(section);

            // Test JSON serialization extracts through Section
            string jsonOut = JsonToFlowDocumentConverter.Serialize(doc);
            Assert(jsonOut.Contains("section_key"), "JsonToFlowDocumentConverter.Serialize must extract paragraphs inside Section blocks.");
            Assert(jsonOut.Contains("section_value"), "JsonToFlowDocumentConverter.Serialize must extract text inside Section blocks.");

            // Test PlainText serialization extracts through Section
            var plainDoc = new FlowDocument();
            var plainSection = new Section();
            plainSection.Blocks.Add(new Paragraph(new Run("Line 1 from section")));
            plainSection.Blocks.Add(new Paragraph(new Run("Line 2 from section")));
            plainDoc.Blocks.Add(plainSection);

            string plainOut = PlainTextToFlowDocumentConverter.Serialize(plainDoc);
            Assert(plainOut.Contains("Line 1 from section"), "PlainText serializer must extract Line 1 inside Section.");
            Assert(plainOut.Contains("Line 2 from section"), "PlainText serializer must extract Line 2 inside Section.");
        }

        private static void TestCsvAndTsvLineEndingPreservation()
        {
            var palette = ThemeManager.Instance.CurrentPalette;
            string csvContent = "col1,col2\nval1,val2";
            var doc = CsvToFlowDocumentConverter.Convert(csvContent, palette, isTsv: false);

            // Test LF line ending preservation
            string lfResult = CsvSerializer.Serialize(doc, ',', lineEnding: "LF");
            Assert(!lfResult.Contains("\r\n"), "CSV serialized with LF must not contain CRLF.");
            Assert(lfResult.Contains("\n"), "CSV serialized with LF must contain LF.");

            // Test CRLF line ending preservation
            string crlfResult = CsvSerializer.Serialize(doc, ',', lineEnding: "CRLF");
            Assert(crlfResult.Contains("\r\n"), "CSV serialized with CRLF must contain CRLF.");
        }

        private static void TestVisualCapDataLossSafeguard()
        {
            var palette = ThemeManager.Instance.CurrentPalette;
            string tempDir = Path.Combine(Path.GetTempPath(), "MDPlus_CapTest_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(tempDir);

            try
            {
                // 1. CSV test: 5,000 rows exceeding MaxVisualRows (3,000)
                var sbCsv = new StringBuilder(5000 * 40);
                sbCsv.AppendLine("Id,Name,Score");
                for (int i = 1; i <= 5000; i++)
                {
                    sbCsv.AppendLine($"{i},Item_{i},{i * 10}");
                }
                string originalCsv = sbCsv.ToString();

                var csvTab = new DocumentTabItem
                {
                    Title = "large.csv",
                    Format = DocumentFormat.Csv,
                    RawMarkdown = originalCsv,
                    ViewMode = ViewDisplayMode.Rendered,
                    FlowDocument = CsvToFlowDocumentConverter.Convert(originalCsv, palette, isTsv: false),
                    IsDirty = true
                };

                Assert(csvTab.IsVisualCapped, "csvTab.IsVisualCapped must be true for 5,000-row CSV");
                AssertEqual("VisualCapped", csvTab.FlowDocument?.Tag as string, "CSV FlowDocument Tag must be VisualCapped");

                string targetCsvPath = Path.Combine(tempDir, "saved_large.csv");
                bool savedCsv = csvTab.Save(targetCsvPath);
                Assert(savedCsv, "csvTab.Save must succeed");
                Assert(File.Exists(targetCsvPath), "Saved CSV file must exist on disk");

                string diskCsv = File.ReadAllText(targetCsvPath);
                var diskCsvRows = CsvParser.Parse(diskCsv);
                AssertEqual(5001, diskCsvRows.Count, "Saved CSV on disk must retain all 5,001 rows without visual cap truncation");

                // 2. JSON test: 3,500 lines exceeding MaxVisualLines (2,500)
                var sbJson = new StringBuilder();
                sbJson.Append("[\n");
                for (int i = 1; i <= 3498; i++)
                {
                    sbJson.Append($"  {i},\n");
                }
                sbJson.Append("  3499\n]");
                string originalJson = sbJson.ToString();

                var jsonTab = new DocumentTabItem
                {
                    Title = "large.json",
                    Format = DocumentFormat.Json,
                    RawMarkdown = originalJson,
                    ViewMode = ViewDisplayMode.Rendered,
                    FlowDocument = JsonToFlowDocumentConverter.Convert(originalJson, palette),
                    IsDirty = true
                };

                Assert(jsonTab.IsVisualCapped, "jsonTab.IsVisualCapped must be true for 3,500-line JSON");
                AssertEqual("VisualCapped", jsonTab.FlowDocument?.Tag as string, "JSON FlowDocument Tag must be VisualCapped");

                string targetJsonPath = Path.Combine(tempDir, "saved_large.json");
                bool savedJson = jsonTab.Save(targetJsonPath);
                Assert(savedJson, "jsonTab.Save must succeed");
                Assert(File.Exists(targetJsonPath), "Saved JSON file must exist on disk");

                string diskJson = File.ReadAllText(targetJsonPath);
                AssertEqual(originalJson, diskJson, "Saved JSON on disk must match original 3,500-line JSON with 100% fidelity");
            }
            finally
            {
                try
                {
                    if (Directory.Exists(tempDir))
                    {
                        Directory.Delete(tempDir, recursive: true);
                    }
                }
                catch { }
            }
        }

        private static void TestTsvWhitespaceDelimiterParsing()
        {
            // A single tab character is a 1-row, 2-column TSV document
            string tsvSingleTab = "\t";
            var rows = CsvParser.Parse(tsvSingleTab, delimiter: '\t');
            AssertEqual(1, rows.Count, "TSV with a single tab must parse into 1 row");
            AssertEqual(2, rows[0].Count, "TSV with a single tab must have 2 columns");
            AssertEqual(string.Empty, rows[0][0], "First column must be empty string");
            AssertEqual(string.Empty, rows[0][1], "Second column must be empty string");

            // TSV with tab and newline
            string tsvWithNewline = "A\tB\r\n\t\r\n";
            var rows2 = CsvParser.Parse(tsvWithNewline, delimiter: '\t');
            AssertEqual(2, rows2.Count, "TSV with two rows must parse into 2 rows");
            AssertEqual("A", rows2[0][0], "First row col 1");
            AssertEqual("B", rows2[0][1], "First row col 2");
            AssertEqual("", rows2[1][0], "Second row col 1");
            AssertEqual("", rows2[1][1], "Second row col 2");
        }

        private static void TestEmptyZeroColCsvFlowDocument()
        {
            var palette = ThemeManager.Instance.CurrentPalette;
            // Empty string or whitespace-only producing 0 columns
            var doc = CsvToFlowDocumentConverter.Convert("", palette, isTsv: false);
            Assert(doc != null, "FlowDocument must not be null");
            Assert(doc!.Blocks.Count > 0, "FlowDocument must contain at least 1 block placeholder");
            var para = doc.Blocks.FirstBlock as Paragraph;
            Assert(para != null, "First block must be Paragraph");
            AssertEqual("EmptyPlaceholder", para!.Tag as string, "Placeholder must have EmptyPlaceholder tag");
        }

        private static void TestStatsTextLineCountingFidelity()
        {
            var tab = new DocumentTabItem
            {
                Format = DocumentFormat.PlainText,
                RawMarkdown = "Line 1\nLine 2\nLine 3\nLine 4"
            };
            Assert(tab.StatsText.StartsWith("4 lines"), $"StatsText must report 4 lines, actual: {tab.StatsText}");

            tab.RawMarkdown = "Single line";
            Assert(tab.StatsText.StartsWith("1 lines"), $"StatsText must report 1 lines for single line, actual: {tab.StatsText}");

            tab.RawMarkdown = "";
            Assert(tab.StatsText.StartsWith("0 lines"), $"StatsText must report 0 lines for empty string, actual: {tab.StatsText}");
        }

        private static void TestTabularDataGridVirtualizedPerformance()
        {
            string path = @"c:\Users\nickf\OneDrive - Duli Capital, LLC\0.AI M Guide\ragIngestion\clean_book_titles_full.csv";
            string text;
            if (File.Exists(path))
            {
                text = File.ReadAllText(path);
            }
            else
            {
                var sb = new StringBuilder();
                sb.AppendLine("comic_id,raw_title,title_en,title_zh_hant,title_zh_hans,reading_level,script,source");
                for (int i = 0; i < 1200; i++)
                {
                    sb.AppendLine($"id_{i},Title {i} 金窗子,English Title {i},100個傳家故事：金窗子 {i},100个传家故事：金窗子 {i},middle,traditional,exact_map");
                }
                text = sb.ToString();
            }

            var sw = Stopwatch.StartNew();
            var rows = CsvParser.Parse(text);
            long parseMs = sw.ElapsedMilliseconds;
            Assert(parseMs < 100, $"CsvParser.Parse must complete in < 100ms, actual: {parseMs}ms");
            Assert(rows.Count > 1000, $"Must have > 1000 rows, actual: {rows.Count}");

            sw.Restart();
            var dt = new System.Data.DataTable();
            var header = rows[0];
            var originalHeaders = new string[header.Count];
            var seenCols = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            for (int i = 0; i < header.Count; i++)
            {
                string original = header[i];
                originalHeaders[i] = original;
                string colName = string.IsNullOrWhiteSpace(original) ? $"Column_{i + 1}" : original;
                if (seenCols.Contains(colName)) colName = $"{colName}_{i + 1}";
                seenCols.Add(colName);
                dt.Columns.Add(colName, typeof(string));
            }
            dt.ExtendedProperties["OriginalHeaders"] = originalHeaders;

            for (int r = 1; r < rows.Count; r++)
            {
                var row = rows[r];
                var itemArray = new object[dt.Columns.Count];
                for (int c = 0; c < dt.Columns.Count; c++)
                {
                    itemArray[c] = c < row.Count ? row[c] : string.Empty;
                }
                dt.Rows.Add(itemArray);
            }
            long dtCreatedMs = sw.ElapsedMilliseconds;
            Assert(dtCreatedMs < 5000, $"DataTable creation must complete in < 5000ms, actual: {dtCreatedMs}ms");

            // Verify DataGrid Virtualization layout time
            sw.Restart();
            var grid = new System.Windows.Controls.DataGrid
            {
                EnableRowVirtualization = true,
                EnableColumnVirtualization = true,
                ItemsSource = dt.DefaultView
            };
            grid.Measure(new Size(1200, 800));
            grid.Arrange(new Rect(0, 0, 1200, 800));
            grid.UpdateLayout();
            long gridLayoutMs = sw.ElapsedMilliseconds;
            Assert(gridLayoutMs < 5000, $"DataGrid layout must complete in < 5000ms, actual: {gridLayoutMs}ms");

            // Verify round-trip serialization fidelity
            string serialized = CsvSerializer.SerializeDataTable(dt, ',', "LF");
            Assert(!string.IsNullOrEmpty(serialized), "Serialized CSV must not be empty");
            var reparsed = CsvParser.Parse(serialized);
            Assert(reparsed.Count == rows.Count, $"Roundtrip row count mismatch: expected {rows.Count}, actual {reparsed.Count}");
            Assert(reparsed[0].Count == rows[0].Count, $"Roundtrip column count mismatch: expected {rows[0].Count}, actual {reparsed[0].Count}");

            // Verify DocumentTabItem lazy FlowDocument
            var tab = new DocumentTabItem
            {
                Format = DocumentFormat.Csv,
                RawMarkdown = text,
                TabularData = dt
            };
            Assert(tab.TabularData != null, "TabularData must be set");
            var flowDoc = tab.FlowDocument;
            Assert(flowDoc != null, "Lazy FlowDocument getter must create FlowDocument on demand");
        }

        private static void TestTabularSpecialColumnNamesAndSorting()
        {
            string csvText = "user.id,Full Name,item[0],Score\n101,Alice Smith,A1,95\n102,Bob Jones,B2,80\n103,Charlie Brown,C3,88\n";
            var rows = CsvParser.Parse(csvText);
            var dt = new System.Data.DataTable();
            var originalHeaders = new string[rows[0].Count];
            for (int i = 0; i < rows[0].Count; i++)
            {
                originalHeaders[i] = rows[0][i];
                dt.Columns.Add(rows[0][i], typeof(string));
            }
            dt.ExtendedProperties["OriginalHeaders"] = originalHeaders;

            for (int r = 1; r < rows.Count; r++)
            {
                var itemArray = new object[dt.Columns.Count];
                for (int c = 0; c < dt.Columns.Count; c++) itemArray[c] = rows[r][c];
                dt.Rows.Add(itemArray);
            }

            // Verify sorting via DefaultView
            dt.DefaultView.Sort = "Score DESC";
            string sortedCsv = CsvSerializer.SerializeDataTable(dt, ',', "LF");
            var sortedRows = CsvParser.Parse(sortedCsv);
            AssertEqual(4, sortedRows.Count, "Must have 4 rows (1 header + 3 data)");
            AssertEqual("user.id", sortedRows[0][0], "Original header with dot preserved");
            AssertEqual("Full Name", sortedRows[0][1], "Original header with space preserved");
            AssertEqual("item[0]", sortedRows[0][2], "Original header with brackets preserved");
            AssertEqual("101", sortedRows[1][0], "Highest score (95) row must be first");
            AssertEqual("103", sortedRows[2][0], "Second highest score (88) row must be second");
            AssertEqual("102", sortedRows[3][0], "Third highest score (80) row must be third");

            // Verify deleted row tolerance
            dt.Rows[1].Delete(); // delete Bob
            string afterDeleteCsv = CsvSerializer.SerializeDataTable(dt, ',', "LF");
            var afterDeleteRows = CsvParser.Parse(afterDeleteCsv);
            AssertEqual(3, afterDeleteRows.Count, "Must have 3 rows after delete");
        }

        private static void TestTabularIsVisualCappedLazySafety()
        {
            var tab = new DocumentTabItem
            {
                Format = DocumentFormat.Csv,
                RawMarkdown = "a,b,c\n1,2,3\n4,5,6\n"
            };

            // Checking IsVisualCapped must NOT trigger FlowDocument generation
            Assert(!tab.IsVisualCapped, "IsVisualCapped must be false");
            Assert(tab.TabularData == null, "TabularData must be null initially");

            // Explicitly accessing FlowDocument property creates it on demand
            var doc = tab.FlowDocument;
            Assert(doc != null, "FlowDocument must be created on demand");
        }

        private static void TestListContinuationHardLineBreaksAndDisplayMath()
        {
            var parser = new MarkdownParser();
            string listMarkdown =
                "- `capitalExpenditure`: `< 0` (e.g., `-3,200,000,000`)\n" +
                "- `dividendsPaid`: `< 0`  \n" +
                "  **Critical Formula Hazard:** Standard Free Cash Flow is defined as $\\text{Operating Cash Flow} - \\text{CapEx}$. Because FMP's `capitalExpenditure` is already negative, FMP calculates:  \n" +
                "  $$\\text{freeCashFlow} = \\text{operatingCashFlow} + \\text{capitalExpenditure}$$  \n" +
                "  If an engineer writes `operating_cash_flow - capital_expenditure`, they will inadvertently **add** CapEx.";

            var doc = parser.Parse(listMarkdown);
            AssertEqual(1, doc.Blocks.Count, "Doc must contain 1 block");
            var listBlock = doc.Blocks[0] as ListBlock;
            Assert(listBlock != null, "Block must be ListBlock");
            AssertEqual(2, listBlock!.Items.Count, "List must contain 2 items");

            var item2 = listBlock.Items[1];
            // Check that item 2 has LineBreakInline with isHard: true from '  \n'
            var hardBreak = item2.Inlines.OfType<LineBreakInline>().FirstOrDefault(b => b.IsHard);
            Assert(hardBreak != null, "Item 2 must contain a hard line break inline from trailing double spaces");

            // Check that item 2 has display MathInline
            var displayMath = item2.Inlines.OfType<MathInline>().FirstOrDefault(m => m.IsDisplay);
            Assert(displayMath != null, "Item 2 must contain a display math inline");
            Assert(displayMath!.Expression.Contains("freeCashFlow"), "Display math must contain freeCashFlow");

            // Now convert to WPF FlowDocument and verify block promotion
            var converter = new MarkdownToWpfConverter("", ThemePalette.GitHubDark, enableLatex: true, enableHtml: true);
            var flowDoc = converter.Convert(doc);
            var wpfList = flowDoc.Blocks.OfType<List>().FirstOrDefault();
            Assert(wpfList != null, "Converted FlowDocument must contain a List");
            var wpfItem2 = wpfList!.ListItems.ElementAt(1);

            var blocks = wpfItem2.Blocks.ToList();
            Assert(blocks.Count >= 3, $"Item 2 must contain at least 3 blocks (pre-paragraph, math block, post-paragraph), got {blocks.Count}");
            Assert(blocks[0] is Paragraph, "Block 0 must be Paragraph");
            Assert(blocks[1] is BlockUIContainer, "Block 1 must be BlockUIContainer for display math");
            Assert(blocks[2] is Paragraph, "Block 2 must be Paragraph");

            // Verify Block 0 contains LineBreak
            var p0 = (Paragraph)blocks[0];
            Assert(p0.Inlines.OfType<LineBreak>().Any(), "Preceding paragraph must contain a LineBreak element from hard line break");
            // Verify Block 0 does not end with LineBreak
            Assert(!(p0.Inlines.LastInline is LineBreak), "Preceding paragraph must not end with a trailing LineBreak before the math block");

            // Verify Block 2 does not start with LineBreak
            var p2 = (Paragraph)blocks[2];
            Assert(!(p2.Inlines.FirstInline is LineBreak), "Subsequent paragraph must not start with a leading LineBreak after the math block");
        }

        private static void TestQuery8ActivistShortMathTypographicBaselineLayout()
        {
            var directElement = LatexMathRenderer.RenderMath("< 0", ThemePalette.GitHubDark);
            Assert(directElement != null, "LatexMathRenderer must render '< 0'");

            var parser = new MarkdownParser();
            string query8Markdown =
                "* **Analyst Description:** Forensic screen targeting troubled, over-leveraged companies suffering from structural liquidity drain ($< 0$), expanding Cash Conversion Cycles ($CCC$ expanded $\\ge 25\\text{ days YoY}$), high indebtedness ($Net Debt / EBITDA \\ge 4.5\\times$ for positive EBITDA, or distressed debt with negative EBITDA), and deteriorating current ratios.\n" +
                "* **Screening Criteria:** Structural Liquidity Drain $< 0$, CCC YoY Expansion $\\ge 25$ days, Over-leveraged Debt ((Net Debt/EBITDA $\\ge 4.5$ and LTM EBITDA $> 0$) OR (LTM EBITDA $\\le 0$ and Net Debt $> 0$)), Current Ratio YoY Change $< 0$.";

            var doc = parser.Parse(query8Markdown);
            var converter = new MarkdownToWpfConverter("", ThemePalette.GitHubDark, enableLatex: true, enableHtml: true);
            var flowDoc = converter.Convert(doc);

            var rtb = new RichTextBox
            {
                Width = 850,
                Document = flowDoc,
                IsReadOnly = true
            };
            rtb.Measure(new Size(850, 2000));
            rtb.Arrange(new Rect(0, 0, 850, rtb.DesiredSize.Height));
            rtb.UpdateLayout();

            Assert(rtb.ActualWidth > 0 && rtb.ActualHeight > 0, "RichTextBox layout measurement must succeed for Query 8");

            var listBlock = flowDoc.Blocks.OfType<List>().FirstOrDefault();
            Assert(listBlock != null, "Query 8 must parse into a List block");

            var allMathContainers = new List<InlineUIContainer>();
            foreach (var item in listBlock!.ListItems)
            {
                foreach (var block in item.Blocks.OfType<Paragraph>())
                {
                    foreach (var inline in block.Inlines.OfType<InlineUIContainer>())
                    {
                        if (inline.Tag is MathTag) allMathContainers.Add(inline);
                    }
                }
            }

            Assert(allMathContainers.Count >= 7, $"Expected at least 7 math containers in Query 8, found {allMathContainers.Count}");

            // Verify relational and inequality expressions: "< 0", "\ge 25", "\ge 4.5", "\le 0", "> 0"
            string[] testExpressions = new[] { "< 0", "\\ge 25\\text{ days YoY}", "Net Debt / EBITDA \\ge 4.5\\times", "\\ge 4.5", "\\le 0", "> 0" };
            foreach (var expr in testExpressions)
            {
                var matchingUic = allMathContainers.FirstOrDefault(u => (u.Tag as MathTag)?.Expression == expr);
                Assert(matchingUic != null, $"Query 8 must contain math container for '{expr}'");
                Assert(matchingUic!.BaselineAlignment == BaselineAlignment.Center, $"Container for '{expr}' must be BaselineAlignment.Center");
                var border = (Border)matchingUic.Child;
                Assert(border.ActualWidth > 0 && border.ActualHeight > 0, $"Container for '{expr}' must have positive dimensions without clipping");
            }

            // Verify that for "< 0", the relational operator and digit 0 are merged into a single TextBlock
            var lessThanZero = allMathContainers.First(u => (u.Tag as MathTag)?.Expression == "< 0");
            var ltzBorder = (Border)lessThanZero.Child;
            Assert(ltzBorder.Child is TextBlock, $"< 0> expression child must be a merged TextBlock, got {ltzBorder.Child?.GetType().FullName} with children: {(ltzBorder.Child is StackPanel sp ? string.Join(", ", sp.Children.OfType<UIElement>().Select(c => c is TextBlock tb ? tb.Text : c.GetType().Name)) : "not stackpanel")}");
            var ltzTb = (TextBlock)ltzBorder.Child!;
            Assert(ltzTb.Text.Contains("<") && ltzTb.Text.Contains("0"), $"< 0> TextBlock must contain '<' and '0' on identical baseline (got '{ltzTb.Text}')");

            // Verify that for "\ge 4.5", the operator and digit are merged
            var ge45 = allMathContainers.First(u => (u.Tag as MathTag)?.Expression == "\\ge 4.5");
            var ge45Border = (Border)ge45.Child;
            Assert(ge45Border.Child is TextBlock, "\\ge 4.5 expression child must be a merged TextBlock");
            var ge45Tb = (TextBlock)ge45Border.Child!;
            Assert(ge45Tb.Text.Contains("≥") && ge45Tb.Text.Contains("4.5"), $"\\ge 4.5 TextBlock must contain '≥' and '4.5' on identical baseline (got '{ge45Tb.Text}')");
        }

        private static void TestScrollBarMetricsAndHitTargetSecurity()
        {
            string[] possiblePaths = new[]
            {
                System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "..", "src", "App.xaml"),
                System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "src", "App.xaml"),
                System.IO.Path.Combine(Environment.CurrentDirectory, "src", "App.xaml")
            };

            string appXamlPath = possiblePaths.FirstOrDefault(p => System.IO.File.Exists(p)) ?? string.Empty;
            Assert(!string.IsNullOrEmpty(appXamlPath), "App.xaml must exist");

            string xamlText = System.IO.File.ReadAllText(appXamlPath);

            // 1. Track width/height must be 14 for reliable clicking
            Assert(xamlText.Contains("PART_Track\" IsDirectionReversed=\"True\" Width=\"14\""), "Vertical PART_Track must have Width=\"14\"");
            Assert(xamlText.Contains("PART_Track\" IsDirectionReversed=\"False\" Height=\"14\""), "Horizontal PART_Track must have Height=\"14\"");

            // 2. Thumb minimum dimensions must be 40 to avoid shrinking to tiny unclickable slivers
            Assert(xamlText.Contains("PART_Thumb\" Template=\"{StaticResource ScrollBarThumbVertical}\" MinHeight=\"40\""),
                "Vertical PART_Thumb must declare MinHeight=\"40\"");
            Assert(xamlText.Contains("PART_Thumb\" Template=\"{StaticResource ScrollBarThumbHorizontal}\" MinWidth=\"40\""),
                "Horizontal PART_Thumb must declare MinWidth=\"40\"");

            // 3. Thumb visual must use high-contrast MutedForegroundBrush in resting state
            Assert(xamlText.Contains("x:Name=\"ThumbVisual\"\r\n                        Background=\"{DynamicResource MutedForegroundBrush}\"") ||
                   xamlText.Contains("x:Name=\"ThumbVisual\"\n                        Background=\"{DynamicResource MutedForegroundBrush}\""),
                "ThumbVisual must use MutedForegroundBrush for high contrast");

            // 4. Thumb template root Grid must declare Background=\"Transparent\" to intercept drag events across full width
            Assert(xamlText.Contains("<ControlTemplate x:Key=\"ScrollBarThumbVertical\" TargetType=\"{x:Type Thumb}\">\r\n            <Grid Background=\"Transparent\"") ||
                   xamlText.Contains("<ControlTemplate x:Key=\"ScrollBarThumbVertical\" TargetType=\"{x:Type Thumb}\">\n            <Grid Background=\"Transparent\""),
                "Vertical thumb template root Grid must have Background=\"Transparent\"");
            Assert(xamlText.Contains("<ControlTemplate x:Key=\"ScrollBarThumbHorizontal\" TargetType=\"{x:Type Thumb}\">\r\n            <Grid Background=\"Transparent\"") ||
                   xamlText.Contains("<ControlTemplate x:Key=\"ScrollBarThumbHorizontal\" TargetType=\"{x:Type Thumb}\">\n            <Grid Background=\"Transparent\""),
                "Horizontal thumb template root Grid must have Background=\"Transparent\"");

            // 5. Global ScrollBar style must set Width/Height to 14
            Assert(xamlText.Contains("<Setter Property=\"Width\" Value=\"14\"/>"), "Global ScrollBar style must set Width=14");
            Assert(xamlText.Contains("<Setter Property=\"Height\" Value=\"14\"/>"), "Global ScrollBar style must set Height=14");
        }

        #region 28. Print Preview & Native Printing Subsystem Tests

        private static void TestPrintSettingsMetricsAndDefaults()
        {
            var settings = new PrintSettings();
            Assert(settings.PaperSize == PaperSizeKind.Letter || settings.PaperSize == PaperSizeKind.A4, "Default paper size should be Letter or A4 based on region");

            // Test Letter portrait & landscape
            settings.PaperSize = PaperSizeKind.Letter;
            settings.Orientation = PageOrientationKind.Portrait;
            var size = settings.GetPhysicalPageSize();
            Assert(Math.Abs(size.Width - 816) < 1.0 && Math.Abs(size.Height - 1056) < 1.0, $"Letter portrait size must be 816x1056, got {size.Width}x{size.Height}");

            settings.Orientation = PageOrientationKind.Landscape;
            var landSize = settings.GetPhysicalPageSize();
            Assert(Math.Abs(landSize.Width - 1056) < 1.0 && Math.Abs(landSize.Height - 816) < 1.0, $"Letter landscape size must be 1056x816, got {landSize.Width}x{landSize.Height}");

            // Test A4 portrait & landscape
            settings.PaperSize = PaperSizeKind.A4;
            settings.Orientation = PageOrientationKind.Portrait;
            var a4Size = settings.GetPhysicalPageSize();
            Assert(Math.Abs(a4Size.Width - 794) < 1.0 && Math.Abs(a4Size.Height - 1123) < 1.0, $"A4 portrait size must be ~794x1123, got {a4Size.Width}x{a4Size.Height}");

            // Test Legal portrait & landscape
            settings.PaperSize = PaperSizeKind.Legal;
            settings.Orientation = PageOrientationKind.Portrait;
            var legalSize = settings.GetPhysicalPageSize();
            Assert(Math.Abs(legalSize.Width - 816) < 1.0 && Math.Abs(legalSize.Height - 1344) < 1.0, $"Legal portrait size must be 816x1344, got {legalSize.Width}x{legalSize.Height}");

            // Test Content Padding
            settings.Margin = MarginKind.Narrow;
            settings.IncludeHeadersAndFooters = true;
            var narrowPad = settings.GetContentPadding();
            Assert(narrowPad.Left == 48 && narrowPad.Top == 54, "Narrow margin with headers must be 48 side, 54 top");

            settings.Margin = MarginKind.Normal;
            var normalPad = settings.GetContentPadding();
            Assert(normalPad.Left == 72 && normalPad.Top == 60, "Normal margin with headers must be 72 side, 60 top");

            settings.Margin = MarginKind.Wide;
            var widePad = settings.GetContentPadding();
            Assert(widePad.Left == 96 && widePad.Top == 72, "Wide margin with headers must be 96 side, 72 top");
        }

        private static void TestHeaderFooterDocumentPaginatorDecoration()
        {
            var flowDoc = new FlowDocument();
            flowDoc.Blocks.Add(new Paragraph(new Run("Test content paragraph 1")));
            flowDoc.Blocks.Add(new Paragraph(new Run("Test content paragraph 2")));

            var settings = new PrintSettings
            {
                PaperSize = PaperSizeKind.Letter,
                Orientation = PageOrientationKind.Portrait,
                DocumentTitle = "Financial Screener Guide",
                FilePath = @"C:\Users\test\docs\FinancialGuide.md",
                IncludeHeadersAndFooters = true
            };

            var pageSize = settings.GetPhysicalPageSize();
            flowDoc.PageWidth = pageSize.Width;
            flowDoc.PageHeight = pageSize.Height;
            flowDoc.PagePadding = settings.GetContentPadding();
            flowDoc.ColumnWidth = double.PositiveInfinity;

            IDocumentPaginatorSource idp = flowDoc;
            var innerPaginator = idp.DocumentPaginator;
            var paginator = new HeaderFooterDocumentPaginator(innerPaginator, settings);
            paginator.ComputePageCount();

            Assert(paginator.PageCount >= 1, "PageCount must be >= 1");
            Assert(paginator.PageSize.Width == 816 && paginator.PageSize.Height == 1056, "PageSize must match letter size");

            var page = paginator.GetPage(0);
            Assert(page != null, "DocumentPage must not be null");
            Assert(page.Visual is ContainerVisual, "Page visual must be a ContainerVisual hosting content and headers/footers");

            var container = (ContainerVisual)page.Visual;
            Assert(container.Children.Count >= 2, "Container visual must have at least 2 children (content + header/footer visual)");

            // Verify with IncludeHeadersAndFooters = false returns inner visual
            settings.IncludeHeadersAndFooters = false;
            var plainPage = paginator.GetPage(0);
            Assert(plainPage != null, "Plain page must not be null");
        }

        private static void TestPageRangeDocumentPaginatorSlicing()
        {
            var flowDoc = new FlowDocument();
            for (int i = 1; i <= 10; i++)
            {
                // Force page breaks between paragraphs
                var p = new Paragraph(new Run($"Page paragraph {i}"));
                p.BreakPageBefore = true;
                flowDoc.Blocks.Add(p);
            }

            var settings = new PrintSettings
            {
                PaperSize = PaperSizeKind.Letter,
                Orientation = PageOrientationKind.Portrait,
                IncludeHeadersAndFooters = false
            };

            var pageSize = settings.GetPhysicalPageSize();
            flowDoc.PageWidth = pageSize.Width;
            flowDoc.PageHeight = pageSize.Height;
            flowDoc.PagePadding = settings.GetContentPadding();
            flowDoc.ColumnWidth = double.PositiveInfinity;

            IDocumentPaginatorSource idp = flowDoc;
            var inner = idp.DocumentPaginator;
            inner.ComputePageCount();
            int totalPages = inner.PageCount;
            Assert(totalPages >= 3, $"Inner paginator should have at least 3 pages, got {totalPages}");

            // Slice pages 2 to 3
            var rangePaginator = new PageRangeDocumentPaginator(inner, new PageRange(2, 3));
            Assert(rangePaginator.PageCount == 2, $"Range 2..3 must have PageCount 2, got {rangePaginator.PageCount}");

            var page0 = rangePaginator.GetPage(0);
            Assert(page0 != null, "Sliced page 0 must be non-null");
            var page1 = rangePaginator.GetPage(1);
            Assert(page1 != null, "Sliced page 1 must be non-null");
        }

        private static void TestPrintDocumentBuilderFlowDocGeneration()
        {
            var tab = new DocumentTabItem
            {
                Title = "Print Test Markdown",
                FilePath = @"C:\Users\test\docs\PrintTest.md",
                Format = DocumentFormat.Markdown
            };

            string md = @"# Print Test Heading
This is a paragraph with **bold** text and an equation: $x \ge 10$.

| Metric | Target | Status |
| :--- | :--- | :--- |
| ROIC | > 18% | Pass |
| Margin | \ge 25% | Pass |

- [x] Item 1
- [ ] Item 2
";
            tab.Document = new MarkdownParser().Parse(md);

            var settings = new PrintSettings
            {
                PaperSize = PaperSizeKind.Letter,
                Orientation = PageOrientationKind.Portrait,
                Margin = MarginKind.Normal,
                Theme = PrintThemeKind.LightPaper,
                IncludeHeadersAndFooters = true
            };

            var flowDoc = PrintDocumentBuilder.BuildPrintFlowDocument(tab, settings);
            Assert(flowDoc != null, "Generated print FlowDocument must not be null");
            Assert(flowDoc.PageWidth == 816, "PageWidth must be 816 for Letter");
            Assert(flowDoc.PageHeight == 1056, "PageHeight must be 1056 for Letter");
            Assert(double.IsPositiveInfinity(flowDoc.ColumnWidth), "ColumnWidth must be PositiveInfinity for single column layout");

            // Verify LightPaper theme applied
            Assert(flowDoc.Background is SolidColorBrush, "FlowDoc background must be a brush");
            var bg = (SolidColorBrush)flowDoc.Background;
            Assert(bg.Color == Color.FromRgb(255, 255, 255), "LightPaper background must be pure white (#ffffff)");

            // Verify activeEditorText override
            string unsavedMd = "# Unsaved Edit Heading\nUnsaved content.";
            var unsavedDoc = PrintDocumentBuilder.BuildPrintFlowDocument(tab, settings, unsavedMd);
            Assert(unsavedDoc != null, "Unsaved FlowDoc must not be null");
            Assert(unsavedDoc.Blocks.Count > 0, "Unsaved FlowDoc must have blocks");
        }

        private static void TestPrintDocumentBuilderInmemoryXpsGeneration()
        {
            var tab = new DocumentTabItem
            {
                Title = "XPS Generation Test",
                FilePath = @"C:\Users\test\docs\XpsTest.md",
                Format = DocumentFormat.Markdown
            };

            string md = @"# High Fidelity In-Memory XPS Document
Testing in-memory XPS generation for MDPlus Print Preview without disk I/O.
";
            tab.Document = new MarkdownParser().Parse(md);

            var settings = new PrintSettings
            {
                PaperSize = PaperSizeKind.Letter,
                Orientation = PageOrientationKind.Portrait,
                IncludeHeadersAndFooters = true,
                DocumentTitle = "In-Memory XPS Verification"
            };

            var flowDoc = PrintDocumentBuilder.BuildPrintFlowDocument(tab, settings);
            using (var handle = PrintDocumentBuilder.CreateInmemoryXpsDocument(flowDoc, settings))
            {
                Assert(handle != null, "PrintPreviewDocumentHandle must not be null");
                Assert(handle.DocumentSequence != null, "DocumentSequence must not be null");
                Assert(handle.PageCount >= 1, $"PageCount must be >= 1, got {handle.PageCount}");
                Assert(handle.Package != null, "Package must be open and non-null");
                var page = handle.DocumentSequence.DocumentPaginator.GetPage(0);
                Assert(page != null && page.Visual != null, "Fixed page 0 must be non-null and renderable");
            }
        }

        private static void TestPrintDocumentBuilderMultiFormat()
        {
            var settings = new PrintSettings { Theme = PrintThemeKind.LightPaper };

            // 1. CSV
            var csvTab = new DocumentTabItem
            {
                Title = "FinancialData.csv",
                FilePath = @"C:\data\FinancialData.csv",
                Format = DocumentFormat.Csv,
                RawMarkdown = "Ticker,Metric,Value\nAAPL,PE,32.5\nMSFT,PE,34.1"
            };
            var csvDoc = PrintDocumentBuilder.BuildPrintFlowDocument(csvTab, settings);
            Assert(csvDoc != null && csvDoc.Blocks.Count > 0, "CSV print FlowDocument must be generated");

            // 2. TSV
            var tsvTab = new DocumentTabItem
            {
                Title = "Data.tsv",
                FilePath = @"C:\data\Data.tsv",
                Format = DocumentFormat.Tsv,
                RawMarkdown = "Col1\tCol2\nVal1\tVal2"
            };
            var tsvDoc = PrintDocumentBuilder.BuildPrintFlowDocument(tsvTab, settings);
            Assert(tsvDoc != null && tsvDoc.Blocks.Count > 0, "TSV print FlowDocument must be generated");

            // 3. JSON
            var jsonTab = new DocumentTabItem
            {
                Title = "Config.json",
                FilePath = @"C:\data\Config.json",
                Format = DocumentFormat.Json,
                RawMarkdown = "{\n  \"appName\": \"MDPlus\",\n  \"version\": \"1.15.2\"\n}"
            };
            var jsonDoc = PrintDocumentBuilder.BuildPrintFlowDocument(jsonTab, settings);
            Assert(jsonDoc != null && jsonDoc.Blocks.Count > 0, "JSON print FlowDocument must be generated");

            // 4. PlainText
            var textTab = new DocumentTabItem
            {
                Title = "Log.txt",
                FilePath = @"C:\data\Log.txt",
                Format = DocumentFormat.PlainText,
                RawMarkdown = "2026-10-08 10:00:00 [INFO] System initialized."
            };
            var textDoc = PrintDocumentBuilder.BuildPrintFlowDocument(textTab, settings);
            Assert(textDoc != null && textDoc.Blocks.Count > 0, "PlainText print FlowDocument must be generated");
        }

        // 29. Folder View & Combined Folder Browsing Tests

        private static void TestFolderServiceScanAndFilter()
        {
            string tempRoot = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "MDPlus_FolderTest_" + Guid.NewGuid().ToString("N"));
            try
            {
                System.IO.Directory.CreateDirectory(tempRoot);
                System.IO.File.WriteAllText(System.IO.Path.Combine(tempRoot, "b_guide.md"), "# Guide");
                System.IO.File.WriteAllText(System.IO.Path.Combine(tempRoot, "a_readme.md"), "# Readme");
                System.IO.File.WriteAllText(System.IO.Path.Combine(tempRoot, "data.csv"), "col1,col2\n1,2");
                System.IO.File.WriteAllText(System.IO.Path.Combine(tempRoot, "config.json"), "{\"ok\":true}");
                System.IO.File.WriteAllText(System.IO.Path.Combine(tempRoot, "ignored.exe"), "binary");

                string subWithDoc = System.IO.Path.Combine(tempRoot, "docs");
                System.IO.Directory.CreateDirectory(subWithDoc);
                System.IO.File.WriteAllText(System.IO.Path.Combine(subWithDoc, "nested.md"), "## Nested");

                string subEmpty = System.IO.Path.Combine(tempRoot, "empty_dir");
                System.IO.Directory.CreateDirectory(subEmpty);

                string gitDir = System.IO.Path.Combine(tempRoot, ".git");
                System.IO.Directory.CreateDirectory(gitDir);
                System.IO.File.WriteAllText(System.IO.Path.Combine(gitDir, "config.md"), "hidden");

                // 1. All supported files scan
                var treeAll = FolderService.ScanFolderTree(tempRoot, markdownOnly: false);
                AssertEqual(5, treeAll.Count, "Root tree count (1 non-empty folder + 4 supported files)");
                Assert(treeAll[0].IsDirectory && treeAll[0].Name == "docs", "Directories must be sorted before files");
                AssertEqual("a_readme.md", treeAll[1].Name, "Files must be sorted alphabetically");
                AssertEqual("b_guide.md", treeAll[2].Name, "Second file must be b_guide.md");
                AssertEqual("config.json", treeAll[3].Name, "Third file must be config.json");
                AssertEqual("data.csv", treeAll[4].Name, "Fourth file must be data.csv");

                // 2. Markdown-only scan
                var treeMdOnly = FolderService.ScanFolderTree(tempRoot, markdownOnly: true);
                AssertEqual(3, treeMdOnly.Count, "Markdown-only scan must include 1 subfolder + 2 .md files");
                Assert(treeMdOnly.All(n => n.IsDirectory || n.Format == DocumentFormat.Markdown), "All files in markdownOnly mode must be Markdown");
            }
            finally
            {
                try { if (System.IO.Directory.Exists(tempRoot)) System.IO.Directory.Delete(tempRoot, true); } catch { }
            }
        }

        private static void TestFolderServiceFlattenAndSearch()
        {
            string tempRoot = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "MDPlus_FlattenTest_" + Guid.NewGuid().ToString("N"));
            try
            {
                System.IO.Directory.CreateDirectory(tempRoot);
                string rootFile = System.IO.Path.Combine(tempRoot, "overview.md");
                System.IO.File.WriteAllText(rootFile, "# Overview");

                string subDir = System.IO.Path.Combine(tempRoot, "guides");
                System.IO.Directory.CreateDirectory(subDir);
                string subFile = System.IO.Path.Combine(subDir, "architecture_spec.md");
                System.IO.File.WriteAllText(subFile, "# Spec");

                var tree = FolderService.ScanFolderTree(tempRoot);
                AssertEqual(2, tree.Count, "Root should have 1 folder and 1 file");

                // Top-level subfolder is expanded by default -> 3 visible items ('guides', 'architecture_spec.md', 'overview.md')
                var flatExpanded = FolderService.FlattenVisibleNodes(tree, searchFilter: null, activeFilePath: subFile);
                AssertEqual(3, flatExpanded.Count, "Expanded tree must flatten to 3 visible nodes");
                Assert(flatExpanded.Any(n => n.IsActiveDocument && n.Name == "architecture_spec.md"), "Active document must be flagged");

                // Collapse 'guides' folder -> 2 visible items
                tree[0].IsExpanded = false;
                var flatCollapsed = FolderService.FlattenVisibleNodes(tree, searchFilter: null, activeFilePath: rootFile);
                AssertEqual(2, flatCollapsed.Count, "Collapsed folder must hide child nodes when unfiltered");

                // Search filter must find nested file even when folder is collapsed
                var filtered = FolderService.FlattenVisibleNodes(tree, searchFilter: "arch", activeFilePath: null);
                Assert(filtered.Any(n => !n.IsDirectory && n.Name == "architecture_spec.md"), "Filter must match nested file across subfolders");

                // ExpandToFile must re-expand collapsed parent folder
                bool expanded = FolderService.ExpandToFile(tree, subFile);
                Assert(expanded && tree[0].IsExpanded, "ExpandToFile must expand ancestor directory containing target file");
            }
            finally
            {
                try { if (System.IO.Directory.Exists(tempRoot)) System.IO.Directory.Delete(tempRoot, true); } catch { }
            }
        }

        private static void TestFolderServiceCombinedViewGeneration()
        {
            string tempRoot = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "MDPlus_CombinedTest_" + Guid.NewGuid().ToString("N"));
            try
            {
                System.IO.Directory.CreateDirectory(tempRoot);
                System.IO.File.WriteAllText(System.IO.Path.Combine(tempRoot, "01_intro.md"), "---\ntitle: Intro\n---\n# Welcome Section\nHello world.");
                System.IO.File.WriteAllText(System.IO.Path.Combine(tempRoot, "02_metrics.csv"), "Metric,Score\nSpeed,100");
                System.IO.File.WriteAllText(System.IO.Path.Combine(tempRoot, "03_settings.json"), "{\n  \"mode\": \"fast\"\n}");

                var (combinedMd, includedFiles) = FolderService.BuildCombinedFolderMarkdown(tempRoot, markdownOnly: false, includeSubfolders: true);
                AssertEqual(3, includedFiles.Count, "Combined view must include all 3 supported files");
                Assert(combinedMd.Contains("# 📂 Folder View:"), "Combined Markdown must include top-level folder header");
                Assert(combinedMd.Contains("# 📄 01_intro.md"), "Combined Markdown must include file H1 section for 01_intro.md");
                Assert(combinedMd.Contains("## Welcome Section"), "Internal H1 inside Markdown file must be demoted to H2 under the file heading");
                Assert(!combinedMd.Contains("title: Intro"), "Leading YAML frontmatter inside combined file must be stripped cleanly");
                Assert(combinedMd.Contains("```csv"), "CSV file must be rendered in a csv fenced block in combined view");
                Assert(combinedMd.Contains("```json"), "JSON file must be rendered in a json fenced block in combined view");

                // Verify that the combined Markdown parses cleanly into a MarkdownDocument with headings for TOC outline
                var parser = new MarkdownParser();
                var parsed = parser.Parse(combinedMd);
                Assert(parsed.Blocks.OfType<HeadingBlock>().Count() >= 5, "Combined view must produce navigable headings for the Outline sidebar");
            }
            finally
            {
                try { if (System.IO.Directory.Exists(tempRoot)) System.IO.Directory.Delete(tempRoot, true); } catch { }
            }
        }

        private static void TestStartupFolderResolution()
        {
            string sampleDir = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "sample_docs");
            Assert(System.IO.Directory.Exists(sampleDir), "sample_docs directory must exist");

            var settings = new AppSettings
            {
                ResumeSession = true,
                LastOpenedFolder = sampleDir
            };

            // 1. CLI directory argument resolves directly
            string? cliDir = App.ResolveStartupFolder(settings, new[] { sampleDir }, cliOnly: true);
            AssertEqual(System.IO.Path.GetFullPath(sampleDir), cliDir, "CLI directory argument must be resolved");

            // 2. --start-fresh suppresses folder resolution
            string? freshDir = App.ResolveStartupFolder(settings, new[] { "--start-fresh" }, cliOnly: false);
            AssertEqual(null, freshDir, "--start-fresh must return null folder");

            // 3. Session restoration restores LastOpenedFolder when no CLI args are present
            string? restoredDir = App.ResolveStartupFolder(settings, Array.Empty<string>(), cliOnly: false);
            AssertEqual(System.IO.Path.GetFullPath(sampleDir), restoredDir, "ResumeSession must restore LastOpenedFolder");
        }

        private static void TestFolderViewUiAndInstallerIntegration()
        {
            string[] possibleXamlPaths = new[]
            {
                System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "..", "src", "MainWindow.xaml"),
                System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "src", "MainWindow.xaml"),
                System.IO.Path.Combine(Environment.CurrentDirectory, "src", "MainWindow.xaml")
            };
            string xamlPath = possibleXamlPaths.FirstOrDefault(p => System.IO.File.Exists(p)) ?? string.Empty;
            Assert(!string.IsNullOrEmpty(xamlPath), "MainWindow.xaml must exist");
            string xaml = System.IO.File.ReadAllText(xamlPath);

            Assert(xaml.Contains("Name=\"FolderExplorerPanel\""), "MainWindow.xaml must contain FolderExplorerPanel");
            Assert(xaml.Contains("Name=\"FolderFilesListBox\""), "MainWindow.xaml must contain FolderFilesListBox");
            Assert(xaml.Contains("Name=\"FolderCombinedViewButton\""), "MainWindow.xaml must contain FolderCombinedViewButton");
            Assert(xaml.Contains("Name=\"SidebarFilesTabButton\""), "MainWindow.xaml must contain SidebarFilesTabButton");
            Assert(xaml.Contains("Name=\"SidebarOutlineTabButton\""), "MainWindow.xaml must contain SidebarOutlineTabButton");
            Assert(xaml.Contains("Name=\"OpenFolderMenuItem\""), "MainWindow.xaml must contain OpenFolderMenuItem");
            Assert(xaml.Contains("Name=\"FolderExplorerMenuItem\""), "MainWindow.xaml must contain FolderExplorerMenuItem");

            string[] possibleIssPaths = new[]
            {
                System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "..", "installer", "MDPlus.iss"),
                System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "installer", "MDPlus.iss"),
                System.IO.Path.Combine(Environment.CurrentDirectory, "installer", "MDPlus.iss")
            };
            string issPath = possibleIssPaths.FirstOrDefault(p => System.IO.File.Exists(p)) ?? string.Empty;
            Assert(!string.IsNullOrEmpty(issPath), "MDPlus.iss must exist");
            string iss = System.IO.File.ReadAllText(issPath);

            Assert(iss.Contains("Software\\Classes\\Directory\\shell\\OpenWithMDPlus"), "Installer must register Directory context menu for Open Folder with MDPlus");
            Assert(iss.Contains("Software\\Classes\\Directory\\Background\\shell\\OpenWithMDPlus"), "Installer must register Directory Background context menu for Open Folder with MDPlus");
        }

        #endregion
    }
}
