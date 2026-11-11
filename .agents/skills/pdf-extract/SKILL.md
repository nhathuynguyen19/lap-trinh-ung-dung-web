---
name: pdf-extract
description: Extract text from clean (text-based) PDF files to Markdown. Use when user says "chuyển pdf sang markdown", "extract pdf", "đọc file pdf", "convert pdf to md", or similar. Only works for text-based PDFs — will report if PDF appears to be scanned/OCR-only.
---

# PDF Extract Skill

Convert clean (text-based) PDF files to Markdown using `pdftotext`.

## When to Use

- User asks to "chuyển pdf sang markdown", "extract pdf", "đọc file pdf", "convert pdf to md"
- User provides a PDF file path and wants Markdown output
- Need to quickly read PDF content in text form

## What This Skill Does

1. Takes a PDF file path (required)
2. Optionally takes an output path (defaults to same name with `.md` extension)
3. Runs `pdftotext -layout` to preserve layout and tabular structures
4. Detects likely OCR-only PDFs (empty or < 50 characters) and warns user
5. Outputs clean Markdown with formatted page dividers

## What This Skill Does NOT Do

- OCR for scanned/image-only PDFs
- Extract embedded images or binary attachments
- Handle password-protected PDFs
- Multi-file batch processing

## Helper Script

A ready-to-run helper script is provided at [extract.sh](./scripts/extract.sh):

```bash
bash scripts/extract.sh "$INPUT_PDF" ["$OUTPUT_MD"]
```

## Workflow

### 1. Validate Input

```bash
if [[ ! -f "$INPUT_PDF" ]]; then
  echo "Error: File not found: $INPUT_PDF"
  exit 1
fi
if [[ "${INPUT_PDF##*.}" != "pdf" && "${INPUT_PDF##*.}" != "PDF" ]]; then
  echo "Error: Not a PDF file: $INPUT_PDF"
  exit 1
fi
```

### 2. Determine Output Path

- If user provides output path -> use it
- Else -> same directory, same basename, `.md` extension

### 3. Extract Text

```bash
pdftotext -layout "$INPUT_PDF" "$OUTPUT_MD"
```

### 4. Check Result

- Read output file
- If empty or < 50 chars -> likely scanned PDF -> report:
  `Warning: PDF appears to be scanned/image-only. OCR needed. This skill only supports text-based PDFs.`
- Else -> success, show preview (first 200 chars)

## Example Usage

```
User: "chuyển pdf /path/to/file.pdf sang markdown"
-> Extracts to /path/to/file.md

User: "đọc pdf /path/to/file.pdf"
-> Extracts and shows preview

User: "extract pdf /path/to/a.pdf to /path/to/b.md"
-> Custom output path
```

## Error Handling

| Error | Message |
|-------|---------|
| File not found | `Error: File not found: <path>` |
| Not a PDF | `Error: Not a PDF file: <path>` |
| pdftotext not installed | `Error: pdftotext not found. Install poppler-utils.` |
| Empty output (likely scanned) | `Warning: PDF appears to be scanned/image-only. OCR needed. This skill only supports text-based PDFs.` |
| Permission denied | `Error: Permission denied reading/writing file` |

## Test Case

- **Input**: `/home/huy/mygit/lap-trinh-ung-dung-web/projects/QuanLyNhanSu/Triển khai ứng dụng ASP.NET Core theo 3-Layer và Clean Architecture.pdf`
- **Expected**: Markdown file with extracted text content
