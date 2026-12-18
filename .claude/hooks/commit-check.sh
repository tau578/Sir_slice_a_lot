#!/usr/bin/env bash
# Keeps sessions committing their work (see "Commits" in CLAUDE.md).
#   start  (UserPromptSubmit): remember which files were already uncommitted.
#   stop   (Stop): if files changed since then and are still uncommitted,
#          send the session back once to commit its own ones.
# Several sessions share this checkout, so the script never commits by itself.

mode=$1
input=$(cat)
export GIT_OPTIONAL_LOCKS=0   # never compete with another session for index.lock

cd "${CLAUDE_PROJECT_DIR:-.}" || exit 0
git_dir=$(git rev-parse --absolute-git-dir 2>/dev/null) || exit 0
session=$(printf '%s' "$input" | sed -n 's/.*"session_id"[[:space:]]*:[[:space:]]*"\([A-Za-z0-9_-]*\)".*/\1/p' | head -n 1)
[ -n "$session" ] || exit 0

state="$git_dir/commit-check"
before="$state/$session"
mkdir -p "$state" || exit 0

# One "<content hash> <path>" line per uncommitted file.
snapshot() {
  {
    git -c core.quotepath=false diff --name-only --no-renames HEAD
    git -c core.quotepath=false ls-files --others --exclude-standard
  } 2>/dev/null | sort -u | while IFS= read -r path; do
    if [ -f "$path" ]; then printf '%s\n' "$path"; else printf 'deleted %s\n' "$path" >&3; fi
  done 3>"$1.deleted" >"$1.paths"
  {
    git hash-object --no-filters --stdin-paths <"$1.paths" 2>/dev/null | paste -d ' ' - "$1.paths"
    cat "$1.deleted"
  } | sed '/^ *$/d' | LC_ALL=C sort >"$1"
  rm -f "$1.paths" "$1.deleted"
}

case $mode in
  start)
    # A message sent mid-turn must not reset the starting point.
    [ -f "$before" ] || snapshot "$before"
    find "$state" -type f -mtime +7 -delete 2>/dev/null
    ;;
  stop)
    [ -f "$before" ] || exit 0
    if printf '%s' "$input" | grep -q '"stop_hook_active"[[:space:]]*:[[:space:]]*true'; then
      rm -f "$before"   # already reminded this turn
      exit 0
    fi
    snapshot "$before.now"
    changed=$(LC_ALL=C comm -13 "$before" "$before.now" | cut -d ' ' -f 2-)
    rm -f "$before.now"
    if [ -z "$changed" ]; then
      rm -f "$before"
      exit 0
    fi
    {
      echo "Uncommitted files that changed during this turn:"
      printf '%s\n' "$changed" | head -n 40 | sed 's/^/  /'
      count=$(printf '%s\n' "$changed" | wc -l)
      [ "$count" -le 40 ] || echo "  ... and $((count - 40)) more"
      echo "Commit the ones this session changed, by explicit path, as CLAUDE.md (Commits) says. Do not push."
      echo "Other sessions share this checkout: leave files you did not change alone. If none are yours, just finish."
    } >&2
    exit 2
    ;;
esac
exit 0
