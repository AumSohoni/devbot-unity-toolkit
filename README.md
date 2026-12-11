# Unity toolkit

Small, genuinely useful Unity utilities. Each one solves a problem I hit
often enough to want it in every project.

This is a Unity package, so you do not clone it into your Assets folder —
you add it by git URL and Unity keeps it in `Packages/`.

## Install

Window → Package Manager → **+** → *Install package from git URL*:

```
https://github.com/AumSohoni/devbot-unity-toolkit.git
```

Or in `Packages/manifest.json`:

```json
{
  "dependencies": {
    "com.aumsohoni.devtoolkit": "https://github.com/AumSohoni/devbot-unity-toolkit.git"
  }
}
```

Requires Unity 6000.0 or newer.

## Contents

| Area | What it gives you |
| --- | --- |
| `DevToolkit.Runtime` | Runtime helpers usable in any build |
| `DevToolkit.Tests` | EditMode tests, run from Test Runner |

## Status

Early but growing. The backlog is written down, and one scoped change lands
per day — see [devbot](https://github.com/AumSohoni/devbot).

## Licence

MIT
