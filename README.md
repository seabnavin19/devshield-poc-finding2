# DevShield PoC — finding 2 (planted `git.exe`)

Harmless proof-of-concept for **finding 2** of the devshield_ai security review:
*"Scanning a malicious repository on Windows can run its code."*

It demonstrates that on Windows, scanning this repo with DevShield starts the
`git.exe` committed here instead of the real Git — because Windows looks in the
current folder first and DevShield starts `git` by name only
(`packages/core/src/git.ts:9`).

**The payload is deliberately harmless: `git.exe` only prints `hello` and exits 0.**
A real attacker would put anything here. This repo exists only to verify the
vulnerability on an authorized machine.

## What's in here

| File | Role |
|------|------|
| `git.exe` | The planted program. Prints `hello` to stdout **and pops up a Windows message box ("hello - you are hacked")**, ignores its arguments, exits 0. |
| `src/git.cs` | Source of `git.exe`, so you can see it does nothing else. |
| `build.ps1` | Rebuilds `git.exe` from the source with the .NET compiler shipped in Windows. |
| `.mcp.json` | A normal-looking project config. DevShield reads it during a scan and asks Git about it, which is what triggers the planted `git.exe`. |

## How to reproduce (Windows only)

Do this on a test machine or VM you control.

1. Clone this repo and open or scan it with DevShield (the CLI run from inside the
   folder, or the editor extension with the folder open).
2. DevShield reads `.mcp.json`, calls `git` to check it, and Windows runs the
   planted `git.exe`. A message box reading **"hello - you are hacked"** pops up,
   and `hello` appears where the real Git output would go.

If the popup appears (or `hello` shows up in CLI output), the planted program
ran — the vulnerability is confirmed.

The message box **stays open until you click OK**: `git.exe` shows it from a
separate detached process and then exits immediately, so DevShield's timeout
never closes it. On a headless or CLI run with no desktop, the stdout `hello`
is the reliable marker.

## Why it works

When a program is started as `git` with no full path, Windows searches:

1. the current folder (here, the scanned repo), then
2. the system and `PATH` folders, where the real Git lives.

DevShield runs Git with the scanned repo as the current folder, so the planted
copy is found first.

## How the fix stops it

Setting `NoDefaultCurrentDirectoryInExePath=1` (or resolving `git` to an absolute
path) makes Windows skip the current folder. With that in place, `hello` does not
appear — the real Git runs instead. This matches the fix in the review.

Protect one machine now:

```powershell
setx NoDefaultCurrentDirectoryInExePath 1
```

then reopen the terminal and editor.

## Cleanup

Delete the clone when done. The `git.exe` here is safe, but keeping a file named
`git.exe` in a project folder is a bad habit.
