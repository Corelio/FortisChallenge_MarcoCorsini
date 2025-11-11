# scripts/unity_test_ai.py
import os, json, pathlib, sys
from openai import OpenAI, RateLimitError

PROJECT_ROOT = pathlib.Path(__file__).resolve().parents[1]
ART = PROJECT_ROOT / "Artifacts"
LOG = ART / "Logs" / "editmode.log"
TR  = ART / "TestResults"

FILES = [
    LOG,                                # Unity run log
    TR / "editmode-tests.ndjson",       # per-test lines (with stacks)
    TR / "editmode-results.xml",        # NUnit XML (optional)
    TR / "editmode-results.json",       # quick totals (optional)
]

OUT_PATH = TR / "ai_insights.json"

PROMPT = (
    "You are a senior Unity QA engineer. Analyze the provided Unity EditMode test artifacts "
    "(Unity log tail, NDJSON per-test lines tail, and NUnit XML tail if present). "
    "Return **valid JSON only** with this shape:\n"
    "{\n"
    '  "summary": { "total": <int>, "passed": <int>, "failed": <int>, "skipped": <int> },\n'
    '  "failures": [\n'
    '    {"name": "...", "message": "...", "top_stack_frame": "...", "likely_cause": "...", "quick_fix": "..."}\n'
    "  ],\n"
    '  "hygiene": ["mute/noise suggestions, up to 3"],\n'
    '  "next_steps": ["two concrete CI stabilization steps"]\n'
    "}\n"
    "Keep it concise."
)

def say(msg): print(f"[AI] {msg}", flush=True)

def ensure_key():
    if not os.getenv("OPENAI_API_KEY"):
        print("ERROR: OPENAI_API_KEY is not set.", file=sys.stderr, flush=True)
        sys.exit(1)

def check_artifacts():
    existing = [p for p in FILES if p.exists()]
    if not existing:
        print("ERROR: No artifacts found. Run the headless EditMode tests first.", file=sys.stderr, flush=True)
        sys.exit(2)
    return existing

def tail_text(path: pathlib.Path, max_chars=12000) -> str:
    try:
        s = path.read_text(encoding="utf-8", errors="ignore")
        if len(s) > max_chars:
            return s[-max_chars:]
        return s
    except Exception:
        return ""

def make_content(existing_files):
    # Build input_text items with small labeled tails for each file
    items = [{"type": "input_text", "text": PROMPT}]
    for p in existing_files:
        label = p.name
        tail = tail_text(p)
        if tail.strip():
            items.append({"type": "input_text", "text": f"=== {label} (tail) ===\n{tail}"})
    return items

def write_json(obj, path: pathlib.Path, code=0):
    path.parent.mkdir(parents=True, exist_ok=True)
    with open(path, "w", encoding="utf-8") as f:
        json.dump(obj, f, indent=2)
    say(f"Wrote insights → {path.relative_to(PROJECT_ROOT)}")
    sys.exit(code)

def main():
    ensure_key()
    existing = check_artifacts()
    client = OpenAI()

    content_items = make_content(existing)

    say("Requesting insights from the model (inline text)…")
    try:
        resp = client.responses.create(
            model="o3-mini",
            input=[
                {"role":"system","content":[{"type":"input_text","text":"Return valid JSON only. No prose."}]},
                {"role":"user","content":content_items},
            ],
        )
        text = resp.output_text or ""
        try:
            data = json.loads(text)
        except Exception:
            data = {"raw": text}  # still write something useful
        write_json(data, OUT_PATH, code=0)

    except RateLimitError:
        write_json({
            "error": "insufficient_quota",
            "note": "Your API quota is exhausted/disabled. Add billing or set a small monthly limit in usage settings.",
        }, OUT_PATH, code=3)

if __name__ == "__main__":
    main()
