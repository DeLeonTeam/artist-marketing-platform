#!/usr/bin/env bash
# Guardrails pre-tool hook script
set -euo pipefail

INPUT="$(cat)"

python3 - "$INPUT" <<'PY'
import json, re, sys

raw = sys.argv[1] if len(sys.argv) > 1 else ""
try:
    payload = json.loads(raw) if raw.strip() else {}
except json.JSONDecodeError:
    payload = {}

tool_name = str(payload.get("toolName", "")).lower()
tool_args = payload.get("toolArgs", "")
if isinstance(tool_args, dict):
    args_text = json.dumps(tool_args)
else:
    args_text = str(tool_args)

blocked_patterns = [
    (r"\bgit\s+push\b.*(--force|-f\b|\bmain\b)", "Direct or force pushes to main are blocked; open a PR from a feature branch."),
    (r"\bsudo\b", "Privilege escalation (sudo) is blocked."),
    (r"\brm\s+-rf\s+(/|~|\*)", "Destructive recursive deletion is blocked."),
    (r"\bcurl\b.*\|\s*(ba)?sh\b", "Piping remote scripts directly into a shell is blocked."),
    (r"\b(cat|type|printenv|env)\b.*\.env(\b|$)", "Reading local .env secret files via shell is blocked."),
]

if tool_name in ("bash", "shell", "powershell", "terminal", "run_in_terminal"):
    for pattern, reason in blocked_patterns:
        if re.search(pattern, args_text, re.IGNORECASE):
            print(json.dumps({
                "permissionDecision": "deny",
                "permissionDecisionReason": reason
            }))
            sys.exit(0)

print(json.dumps({"permissionDecision": "allow"}))
PY
