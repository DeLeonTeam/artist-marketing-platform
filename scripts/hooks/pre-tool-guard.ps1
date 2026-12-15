$raw = [Console]::In.ReadToEnd()
$payload = $null
if (-not [string]::IsNullOrWhiteSpace($raw)) {
    try { $payload = $raw | ConvertFrom-Json } catch { $payload = $null }
}

$toolName = if ($payload -and $payload.toolName) { "$($payload.toolName)".ToLowerInvariant() } else { "" }
$argsText = if ($payload -and $payload.toolArgs) {
    if ($payload.toolArgs -is [string]) { $payload.toolArgs } else { $payload.toolArgs | ConvertTo-Json -Compress }
} else { "" }

$blocked = @(
    @{ Pattern = '\bgit\s+push\b.*(--force|-f\b|\bmain\b)'; Reason = 'Direct or force pushes to main are blocked; open a PR from a feature branch.' },
    @{ Pattern = '\bsudo\b'; Reason = 'Privilege escalation (sudo) is blocked.' },
    @{ Pattern = '\brm\s+-rf\s+(/|~|\*)'; Reason = 'Destructive recursive deletion is blocked.' },
    @{ Pattern = '\bcurl\b.*\|\s*(ba)?sh\b'; Reason = 'Piping remote scripts directly into a shell is blocked.' },
    @{ Pattern = '\b(cat|get-content|type)\b.*\.env(\b|$)'; Reason = 'Reading local .env secret files via shell is blocked.' }
)

if ($toolName -in @('bash', 'shell', 'powershell', 'terminal', 'run_in_terminal')) {
    foreach ($rule in $blocked) {
        if ($argsText -match $rule.Pattern) {
            @{ permissionDecision = 'deny'; permissionDecisionReason = $rule.Reason } | ConvertTo-Json -Compress
            exit 0
        }
    }
}

@{ permissionDecision = 'allow' } | ConvertTo-Json -Compress
