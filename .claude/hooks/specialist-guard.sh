#!/bin/bash
# Runs before every Bash command of a specialist (see .claude/agents). It stops the steps that belong to the
# lead agent: controlling Unity, sharing work and joining branches. It is a safety net, not a security wall.
# It reads the whole hook input as text, because not every laptop has jq. If a harmless command is stopped
# because it only mentions one of these words, use the Read or Grep tool instead.
input=$(cat)

stop() {
  echo "Stopped: $1 is done by the lead agent only. Put what you need in your report." >&2
  exit 2
}

# The start of a command: after the opening quote, a separator, a bracket, a line break or a path.
start='("|;|&|\||\(|`|/|\\n|\\t|[[:space:]])'
git="${start}git([[:space:]]+-[^[:space:]]+([[:space:]]+[^-[:space:]][^[:space:]]*)?)*[[:space:]]+"

has() { printf '%s' "$input" | grep -qE -e "$1"; }

has "${start}unity[[:space:]]+(command|cmd|pipeline|status|job|auth|open|run|build|install)" && stop "controlling Unity"
has "Unity\.app/|Unity\.exe" && stop "starting Unity"
has "${git}(push|merge|rebase|pull|cherry-pick|reset|clean|stash|worktree|filter-branch)([[:space:]\"\\;&|]|$)" && stop "this Git step"
has "${git}branch[[:space:]]+(-[a-zA-Z]*[dDfM]|--delete|--force)" && stop "removing or moving a branch"
has "${start}gh[[:space:]]+(pr|issue|repo|release|workflow|api)" && stop "using GitHub"
exit 0
