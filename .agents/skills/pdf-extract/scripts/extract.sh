#!/usr/bin/env bash
# extract.sh - Extract text from clean (text-based) PDF files to Markdown using pdftotext
set -euo pipefail

if [[ $# -lt 1 ]]; then
  echo "Usage: $0 <input_pdf> [output_md]" >&2
  exit 1
fi

INPUT_PDF="$1"

# 1. Validate Input
if [[ ! -f "$INPUT_PDF" ]]; then
  echo "Error: File not found: $INPUT_PDF" >&2
  exit 1
fi

EXT="${INPUT_PDF##*.}"
shopt -s nocasematch
if [[ "$EXT" != "pdf" ]]; then
  shopt -u nocasematch
  echo "Error: Not a PDF file: $INPUT_PDF" >&2
  exit 1
fi
shopt -u nocasematch

if ! command -v pdftotext &>/dev/null; then
  echo "Error: pdftotext not found. Install poppler-utils." >&2
  exit 1
fi

# 2. Determine Output Path
if [[ $# -ge 2 && -n "$2" ]]; then
  OUTPUT_MD="$2"
else
  DIRNAME=$(dirname "$INPUT_PDF")
  BASENAME=$(basename "$INPUT_PDF")
  FILENAME="${BASENAME%.*}"
  OUTPUT_MD="$DIRNAME/$FILENAME.md"
fi

mkdir -p "$(dirname "$OUTPUT_MD")"

TMP_FILE=$(mktemp)
trap 'rm -f "$TMP_FILE"' EXIT

# 3. Extract Text
if ! pdftotext -layout "$INPUT_PDF" "$TMP_FILE" 2>/dev/null; then
  echo "Error: Failed to extract text from $INPUT_PDF" >&2
  exit 1
fi

# 4. Check Result
CHAR_COUNT=$(tr -d '[:space:]' < "$TMP_FILE" | wc -c)

if [[ "$CHAR_COUNT" -lt 50 ]]; then
  echo "Warning: PDF appears to be scanned/image-only. OCR needed. This skill only supports text-based PDFs." >&2
  exit 2
fi

# Format page breaks cleanly with markdown dividers
sed -i 's/\x0c/\n\n---\n\n/g' "$TMP_FILE"

cp "$TMP_FILE" "$OUTPUT_MD"

echo "Success: Extracted to $OUTPUT_MD"
echo "--- Preview (first 200 chars) ---"
head -c 200 "$OUTPUT_MD"
echo ""
echo "---------------------------------"
